using System.Net.NetworkInformation;
using AetherControl.Core.Interfaces;
using AetherControl.Core.Models;
using AetherControl.Services.Hardware;
using Microsoft.Extensions.Logging;

namespace AetherControl.Services.Network;

/// <summary>
/// Tracks upload/download throughput via interface byte counters, latency via
/// ICMP ping to a well-known host, and the public-facing IP via an occasional
/// outbound lookup (throttled independently of the polling interval since it
/// is the only sensor here that leaves the machine).
/// </summary>
public sealed class NetworkMonitorService : INetworkMonitorService
{
    private static readonly TimeSpan ExternalIpRefreshInterval = TimeSpan.FromMinutes(5);
    // The ICMP send below is synchronous with a 1s timeout — at a 1s sampling cadence that is a
    // permanent ping-per-second background cost for a card that can't visually change faster than
    // a person reads it. Coalescing to ≥2s halves it outright; at the eased idle cadence the
    // sample itself is already further apart than this, so the coalescing never binds there.
    private static readonly TimeSpan PingInterval = TimeSpan.FromSeconds(2);
    private const string LatencyProbeHost = "1.1.1.1";

    private readonly ILogger<NetworkMonitorService> _logger;
    private readonly HttpClient _httpClient;
    private readonly ISettingsService _settings;
    private readonly Ping _ping = new();
    // Raw byte-delta throughput is genuinely bursty (background sync, telemetry, prefetch) —
    // a real "1 Mbps then 40 then 2" pattern reads as flickering on a fixed dashboard card even
    // though every individual reading is correct. Same EMA technique already applied to CPU clock
    // for the same reason: smooth the *display*, don't chase a bug that isn't there.
    private readonly EmaSmoother _uploadSmoother = new();
    private readonly EmaSmoother _downloadSmoother = new();

    private Timer? _timer;
    private NetworkInterface? _activeInterface;
    private long _lastBytesSent;
    private long _lastBytesReceived;
    private DateTimeOffset _lastSampleAt;
    private DateTimeOffset _lastRunAt = DateTimeOffset.MinValue;
    private DateTimeOffset _lastPingAt = DateTimeOffset.MinValue;
    private double _lastLatencyMs;
    private DateTimeOffset _lastExternalIpFetch = DateTimeOffset.MinValue;
    private string _externalIp = string.Empty;
    private TimeSpan _minimumInterval = TimeSpan.Zero;
    private bool _baselineSeeded;
    // 0 = idle, 1 = a sample is running. A blocking ICMP send can take its full 1 s timeout, so a
    // second timer callback could otherwise start while the first is still inside Ping.Send — the
    // shared Ping object then throws "An asynchronous call is already in progress" (live log,
    // 2026-11-15 15:15:19). One sample at a time; an overlapping tick is skipped, not queued.
    private int _sampling;

    public NetworkMonitorService(ILogger<NetworkMonitorService> logger, HttpClient httpClient, ISettingsService settings)
    {
        _logger = logger;
        _httpClient = httpClient;
        _settings = settings;
        _httpClient.Timeout = TimeSpan.FromSeconds(3);
    }

    public NetworkInfo? Latest { get; private set; }

    public event EventHandler<NetworkInfo>? Updated;

    public void Start(TimeSpan interval)
    {
        _lastRunAt = DateTimeOffset.MinValue; // first sample after a (re)start runs immediately
        _activeInterface = FindActiveInterface();
        // The byte baseline is seeded on the first Sample (the "new adapter" path there), not
        // here — so the first throughput delta never divides a just-seeded counter by ~0 elapsed.
        _baselineSeeded = false;

        _timer?.Dispose();
        _timer = new Timer(_ => SafeSample(), null, TimeSpan.Zero, interval);
    }

    public void Stop()
    {
        _timer?.Dispose();
        _timer = null;
    }

    public void SetMinimumInterval(TimeSpan interval) =>
        _minimumInterval = interval < TimeSpan.Zero ? TimeSpan.Zero : interval;

    private void SafeSample()
    {
        if (Interlocked.Exchange(ref _sampling, 1) == 1)
        {
            return;
        }

        try
        {
            Sample();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Network sampling failed");
        }
        finally
        {
            Interlocked.Exchange(ref _sampling, 0);
        }
    }

    private void Sample()
    {
        var ranAt = DateTimeOffset.UtcNow;
        if (ranAt - _lastRunAt < _minimumInterval)
        {
            return; // eased onto the hardware monitor's idle cadence — see SetMinimumInterval
        }

        _lastRunAt = ranAt;
        if (_activeInterface is not null && !IsUsable(_activeInterface))
        {
            // Adapter unplugged, disabled, or a Wi-Fi → Ethernet handover: drop it so the
            // resolver below picks the live adapter instead of reporting the dead one as
            // 0 Kbps forever — or diffing the new adapter's counters against the old baseline.
            _activeInterface = null;
        }

        var previous = _activeInterface;
        _activeInterface ??= FindActiveInterface();
        // First sample, restart, or adapter change: seed the byte baseline from the current
        // adapter and sit this tick out (throughput reads 0 once) rather than diff one
        // adapter's counters against another's — or against a baseline seeded milliseconds ago.
        var adapterChanged = _activeInterface != previous || !_baselineSeeded;
        if (adapterChanged)
        {
            SeedBaseline();
        }

        var info = new NetworkInfo { AdapterName = _activeInterface?.Description ?? "Unknown", ExternalIpAddress = _externalIp };

        if (_activeInterface is not null && !adapterChanged)
        {
            var stats = _activeInterface.GetIPv4Statistics();
            var now = DateTimeOffset.UtcNow;
            var elapsedSeconds = Math.Max((now - _lastSampleAt).TotalSeconds, 0.001);

            var sentDelta = Math.Max(stats.BytesSent - _lastBytesSent, 0);
            var receivedDelta = Math.Max(stats.BytesReceived - _lastBytesReceived, 0);

            info.UploadKbps = _uploadSmoother.Update(sentDelta * 8 / 1024.0 / elapsedSeconds);
            info.DownloadKbps = _downloadSmoother.Update(receivedDelta * 8 / 1024.0 / elapsedSeconds);

            _lastBytesSent = stats.BytesSent;
            _lastBytesReceived = stats.BytesReceived;
            _lastSampleAt = now;
        }

        if (ranAt - _lastPingAt >= PingInterval)
        {
            _lastPingAt = ranAt;
            _lastLatencyMs = MeasureLatency();
        }

        info.LatencyMs = _lastLatencyMs;

        // Opt-in only (Phase 82): this is the one reading that leaves the machine. The setting is
        // read every sample, so turning it off in Settings takes effect within one poll.
        var publicIpEnabled = _settings.Current.ShowPublicIp;
        info.ExternalIpLookupEnabled = publicIpEnabled;
        if (!publicIpEnabled)
        {
            // Drop any address already fetched. A disabled lookup must not stay visible in the
            // dashboard, the tray or the JSON API through a stale value.
            _externalIp = string.Empty;
            _lastExternalIpFetch = DateTimeOffset.MinValue;
        }
        else if (DateTimeOffset.UtcNow - _lastExternalIpFetch > ExternalIpRefreshInterval)
        {
            _ = RefreshExternalIpAsync();
        }

        info.ExternalIpAddress = publicIpEnabled ? _externalIp : string.Empty;
        Latest = info;
        Updated?.Invoke(this, info);
    }

    private double MeasureLatency()
    {
        try
        {
            var reply = _ping.Send(LatencyProbeHost, 1000);
            return reply?.Status == IPStatus.Success ? reply.RoundtripTime : 0;
        }
        catch (PingException)
        {
            return 0;
        }
    }

    private async Task RefreshExternalIpAsync()
    {
        _lastExternalIpFetch = DateTimeOffset.UtcNow;
        try
        {
            var ip = await _httpClient.GetStringAsync("https://api.ipify.org").ConfigureAwait(false);
            // The user can switch the lookup off while this request is in flight. Do not store
            // the result in that case.
            if (_settings.Current.ShowPublicIp)
            {
                _externalIp = ip.Trim();
            }
        }
        catch (Exception ex)
        {
            // Offline, DNS, proxy, rate limit, malformed response — and anything else the
            // lookup can throw. This rides a fire-and-forget task off the sampling timer,
            // so anything escaping here would otherwise go entirely unobserved.
            _logger.LogDebug(ex, "External IP lookup failed (offline or blocked)");
        }
    }

    private void SeedBaseline()
    {
        _baselineSeeded = true;
        _lastSampleAt = DateTimeOffset.UtcNow;
        if (_activeInterface is null)
        {
            return;
        }

        try
        {
            var stats = _activeInterface.GetIPv4Statistics();
            _lastBytesSent = stats.BytesSent;
            _lastBytesReceived = stats.BytesReceived;
        }
        catch (NetworkInformationException)
        {
            // Adapter vanished between resolve and read — drop it; the next tick re-resolves.
            _activeInterface = null;
            _baselineSeeded = false;
        }
    }

    private static bool IsUsable(NetworkInterface nic)
    {
        try
        {
            return nic.OperationalStatus == OperationalStatus.Up;
        }
        catch (Exception)
        {
            // Adapter removed mid-poll: its properties throw rather than report Down.
            return false;
        }
    }

    private static NetworkInterface? FindActiveInterface() => NetworkInterface.GetAllNetworkInterfaces()
        .Where(nic => nic.OperationalStatus == OperationalStatus.Up
                      && nic.NetworkInterfaceType != NetworkInterfaceType.Loopback
                      && nic.NetworkInterfaceType != NetworkInterfaceType.Tunnel)
        .OrderByDescending(nic => nic.Speed)
        .FirstOrDefault();

    public void Dispose()
    {
        _timer?.Dispose();
        _ping.Dispose();
    }
}

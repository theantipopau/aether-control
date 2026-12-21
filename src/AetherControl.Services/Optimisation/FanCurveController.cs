using AetherControl.Core.Events;
using AetherControl.Core.Fans;
using AetherControl.Core.Interfaces;
using AetherControl.Core.Models;
using AetherControl.Services.Hardware;
using Microsoft.Extensions.Logging;

namespace AetherControl.Services.Optimisation;

/// <summary>
/// Closed-loop driver for a <see cref="FanCurve"/> preset: on every hardware snapshot it evaluates
/// the active curve against the selected temperature source and writes
/// the target percent to each known fan channel — but only through
/// <see cref="FanCurveApplication.ShouldApply"/>'s anti-hunting gate, so sub-degree wobble around a
/// knot never chatters the Super I/O control registers.
/// <para>
/// Safety, layered the same way manual control is: no writes without a real temperature reading
/// (a missing sensor must never drive fans), every channel back to the BIOS once the reading has
/// been missing for <see cref="FailsafeDelay"/> (fans used to stay at their last, possibly quiet,
/// speed for as long as the sensor was gone), no writes while
/// <see cref="IFanControlService.IsSoftwareControlSafe"/> is false, and <see cref="Stop"/> (like
/// process shutdown) hands every channel back to automatic/BIOS control. Channel identities are
/// refreshed at most every 30 s rather than re-enumerated per tick — <c>GetChannels()</c> performs
/// its own Super I/O read, and doubling per-tick chip traffic for a list that changes on the scale
/// of hardware swaps would be pure cost.
/// </para>
/// <para>
/// Lock order: snapshots arrive on the poll thread with the hardware lock already held, and then
/// take <c>_stateLock</c>. So nothing here may call the fan service while holding <c>_stateLock</c>
/// on any other thread; <see cref="Start"/> did, and could deadlock the UI against a poll.
/// </para>
/// </summary>
public sealed class FanCurveController : IDisposable
{
    private static readonly TimeSpan ChannelRefreshInterval = TimeSpan.FromSeconds(30);
    internal static readonly TimeSpan FailsafeDelay = TimeSpan.FromSeconds(30);

    private readonly IFanControlService _fanControl;
    private readonly IHardwareMonitorService _hardwareMonitor;
    private readonly ILogger<FanCurveController> _logger;
    private readonly FanCurveSettingsStore _settings;
    private readonly TimeProvider _clock;
    private readonly FanLabelStore? _labels;
    private readonly object _stateLock = new();
    private FanCurve? _activeCurve;
    private FanCurveSource _activeSource = FanCurveSource.Cpu;
    // Null means "not under this curve yet": the first tick then takes the channel over whatever it
    // currently reads. Seeding with the live percent left a channel on BIOS control whenever the
    // BIOS happened to be within the 5-point gate, and the BIOS then moved it freely.
    private readonly Dictionary<string, int?> _lastApplied = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _channelNames = new(StringComparer.Ordinal);
    private DateTimeOffset? _readingLostSince;
    private bool _failsafe;
    private DateTimeOffset _lastChannelRefresh = DateTimeOffset.MinValue;
    private bool _disposed;

    public FanCurveController(
        IFanControlService fanControl,
        IHardwareMonitorService hardwareMonitor,
        ILogger<FanCurveController> logger,
        FanCurveSettingsStore settings,
        TimeProvider? clock = null,
        FanLabelStore? labels = null)
    {
        _fanControl = fanControl;
        _hardwareMonitor = hardwareMonitor;
        _logger = logger;
        _settings = settings;
        _clock = clock ?? TimeProvider.System;
        _labels = labels;
        _hardwareMonitor.SnapshotUpdated += OnSnapshotUpdated;
    }

    public FanCurve? ActiveCurve
    {
        get
        {
            lock (_stateLock)
            {
                return _activeCurve;
            }
        }
    }

    /// <summary>The sensor the active curve follows. Read by the UI so its readout names the same
    /// source the controller actually used — never inferred from which number happens to move.</summary>
    public FanCurveSource ActiveSource
    {
        get
        {
            lock (_stateLock)
            {
                return _activeSource;
            }
        }
    }

    /// <summary>True after the temperature reading has been gone long enough that the fans were
    /// handed back to the BIOS. The curve takes over again when the reading returns.</summary>
    public bool IsFailsafeActive
    {
        get
        {
            lock (_stateLock)
            {
                return _failsafe;
            }
        }
    }

    /// <summary>Starts the curve that was running when the app last closed, if there was one.</summary>
    public void Resume()
    {
        if (_settings.Active is { } curve)
        {
            Start(curve, _settings.Source);
        }
    }

    /// <summary>Starts driving <paramref name="curve"/> from <paramref name="source"/> on the next
    /// snapshot, and remembers it for the next launch. Touches no hardware itself. A source with no
    /// reading writes nothing (see OnSnapshotUpdated).</summary>
    public void Start(FanCurve curve, FanCurveSource source = FanCurveSource.Cpu)
    {
        ArgumentNullException.ThrowIfNull(curve);
        lock (_stateLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            _activeCurve = curve;
            _activeSource = source;
            ResetTrackingLocked();
        }

        _settings.SaveActive(curve.Name, source);
        _logger.LogInformation("Fan curve started: {CurveName} from {Source}", curve.Name, source);
    }

    /// <summary>Picks up a changed per-header choice on the next snapshot. A header moved to the BIOS
    /// is handed back by the refresh that follows.</summary>
    public void ReloadChannelChoices()
    {
        lock (_stateLock)
        {
            _lastApplied.Clear();
            _lastChannelRefresh = DateTimeOffset.MinValue;
        }
    }

    /// <summary>Stops driving and hands every channel back to automatic/BIOS control. This is the
    /// user's choice, so the curve isn't resumed at the next launch; <see cref="Dispose"/> keeps it.</summary>
    public void Stop()
    {
        FanCurveSource source;
        lock (_stateLock)
        {
            _activeCurve = null;
            source = _activeSource;
            ResetTrackingLocked();
        }

        _settings.SaveActive(null, source);
        try
        {
            _fanControl.ResetAllToAutomatic();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to reset fan channels to automatic on curve stop");
        }
    }

    private void OnSnapshotUpdated(object? sender, SensorsUpdatedEventArgs e)
    {
        FanCurve? curve;
        FanCurveSource source;
        lock (_stateLock)
        {
            if (_disposed)
            {
                return;
            }

            curve = _activeCurve;
            source = _activeSource;
        }

        if (curve is null)
        {
            return;
        }

        var temperatureC = source.Read(e.Snapshot);
        if (temperatureC <= 0)
        {
            OnReadingMissing(); // never drive fans from a missing sensor
            return;
        }

        if (!_fanControl.IsSoftwareControlSafe)
        {
            return;
        }

        lock (_stateLock)
        {
            if (_disposed || !ReferenceEquals(_activeCurve, curve))
            {
                return;
            }

            _readingLostSince = null;
            if (_failsafe)
            {
                _failsafe = false;
                _logger.LogInformation("Temperature reading is back - fan curve {CurveName} resumed", curve.Name);
            }

            if (_clock.GetUtcNow() - _lastChannelRefresh >= ChannelRefreshInterval)
            {
                RefreshChannelsLocked(curve);
            }

            foreach (var channelId in _lastApplied.Keys.ToList())
            {
                if (_settings.CurveFor(channelId, _channelNames[channelId], curve) is not { } channelCurve)
                {
                    continue; // just moved to the BIOS; the next refresh hands it back
                }

                var target = channelCurve.Evaluate(temperatureC);
                if (_lastApplied[channelId] is { } last
                    && !FanCurveApplication.ShouldApply(target, last, channelCurve.Points.Min(p => p.Percent), channelCurve.Points.Max(p => p.Percent)))
                {
                    continue;
                }

                try
                {
                    _fanControl.SetPercent(channelId, target);
                    _lastApplied[channelId] = target;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Fan curve write failed for channel {ChannelId}", channelId);
                }
            }
        }
    }

    private void OnReadingMissing()
    {
        lock (_stateLock)
        {
            var now = _clock.GetUtcNow();
            _readingLostSince ??= now;
            if (_failsafe || _activeCurve is null || now - _readingLostSince < FailsafeDelay)
            {
                return;
            }

            _failsafe = true;
            _lastApplied.Clear();
            _lastChannelRefresh = DateTimeOffset.MinValue;
        }

        _logger.LogWarning("No temperature reading for {Seconds} s - fans handed back to BIOS control until it returns",
            FailsafeDelay.TotalSeconds);
        try
        {
            _fanControl.ResetAllToAutomatic();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to reset fan channels to automatic after losing the temperature reading");
        }
    }

    // Caller holds _stateLock.
    private void ResetTrackingLocked()
    {
        _lastApplied.Clear();
        _lastChannelRefresh = DateTimeOffset.MinValue; // re-read the channels on the next tick
        _readingLostSince = null;
        _failsafe = false;
    }

    // Caller holds _stateLock, on the poll thread. Adds newly-seen channels and drops disappeared
    // ones (a removed header must not keep a stale target that a future same-named channel would
    // inherit). A channel that is no longer under software control goes back to "not ours yet", so
    // it is taken again: reopening a poisoned Super I/O session recreates every control on BIOS.
    private void RefreshChannelsLocked(FanCurve curve)
    {
        try
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var channel in _fanControl.GetChannels())
            {
                // The board calls every header "Fan #n", so "pump" can only come from the user's own label.
                var name = _labels?.GetLabel(channel.Id, channel.Name) ?? channel.Name;
                if (_settings.CurveFor(channel.Id, name, curve) is null)
                {
                    if (channel.IsSoftwareControlled)
                    {
                        _fanControl.ResetToAutomatic(channel.Id);
                    }

                    continue; // not in "seen", so any old target for it is dropped below
                }

                seen.Add(channel.Id);
                _channelNames[channel.Id] = name;
                if (!channel.IsSoftwareControlled || !_lastApplied.ContainsKey(channel.Id))
                {
                    _lastApplied[channel.Id] = null;
                }
            }

            foreach (var stale in _lastApplied.Keys.Where(id => !seen.Contains(id)).ToList())
            {
                _lastApplied.Remove(stale);
            }

            _lastChannelRefresh = _clock.GetUtcNow();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Fan channel refresh failed");
        }
    }

    public void Dispose()
    {
        lock (_stateLock)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _activeCurve = null;
            _lastApplied.Clear();
        }

        _hardwareMonitor.SnapshotUpdated -= OnSnapshotUpdated;

        try
        {
            _fanControl.ResetAllToAutomatic();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to reset fan channels to automatic on curve dispose");
        }
    }
}

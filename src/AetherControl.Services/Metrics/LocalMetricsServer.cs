using System.Net;
using System.Reflection;
using System.Text;
using AetherControl.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace AetherControl.Services.Metrics;

/// <summary>
/// Optional, read-only HTTP endpoint on the loopback interface. It exposes the same published
/// snapshot every window reads — nothing new is polled, and no control action is reachable over
/// HTTP. Off by default and bound to 127.0.0.1 only, so enabling it cannot expose the machine to
/// the network.
/// <para>
/// Two routes: <c>/metrics</c> (Prometheus text) and <c>/api/v1/snapshot</c> (JSON). Both are
/// best-effort: a port already in use, a blocked prefix or a failed request lands in
/// <see cref="StatusMessage"/> and the log, never in an unhandled exception. The app is elevated,
/// which is also what lets <see cref="HttpListener"/> claim a localhost prefix without a separate
/// URL ACL.
/// </para>
/// </summary>
public sealed class LocalMetricsServer : IDisposable
{
    public const int DefaultPort = 6733;

    private readonly IHardwareMonitorService _hardwareMonitor;
    private readonly ILogger<LocalMetricsServer> _logger;
    private readonly object _gate = new();
    private ListenerState? _current;
    private bool _disposed;

    public LocalMetricsServer(IHardwareMonitorService hardwareMonitor, ILogger<LocalMetricsServer> logger)
    {
        _hardwareMonitor = hardwareMonitor;
        _logger = logger;
    }

    /// <summary>True while a listener is accepting requests.</summary>
    public bool IsRunning
    {
        get
        {
            lock (_gate)
            {
                return _current is not null;
            }
        }
    }

    /// <summary>The port actually bound, or 0 when stopped.</summary>
    public int Port
    {
        get
        {
            lock (_gate)
            {
                return _current?.Port ?? 0;
            }
        }
    }

    /// <summary>Plain-language state for the Settings page — the live URL normally, the bind
    /// failure reason when a port change could not be honoured.</summary>
    public string StatusMessage { get; private set; } = "Off.";

    /// <summary>
    /// Applies a saved configuration. Idempotent: re-applying the same port leaves the live listener
    /// untouched, so an unrelated Settings save does not drop the endpoint. A port change starts the
    /// new listener first; if it cannot bind, the old one keeps serving and the failure is reported.
    /// </summary>
    public void Apply(bool enabled, int port)
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            if (!enabled)
            {
                StopLocked();
                return;
            }

            port = Math.Clamp(port, 1024, 65535);
            if (_current is not null && _current.Port == port)
            {
                return;
            }

            var previous = _current;
            if (!TryStartLocked(port, out var error))
            {
                StatusMessage = previous is not null
                    ? $"Port {port} failed ({error}). Still listening on http://127.0.0.1:{previous.Port}/."
                    : $"Could not start on port {port}: {error}";
                return;
            }

            if (previous is not null)
            {
                StopListener(previous);
            }
        }
    }

    public void Stop()
    {
        lock (_gate)
        {
            StopLocked();
        }
    }

    private bool TryStartLocked(int port, out string error)
    {
        var listener = new HttpListener();
        listener.Prefixes.Add($"http://127.0.0.1:{port}/");
        try
        {
            listener.Start();
        }
        catch (Exception ex)
        {
            // Port in use, HTTP.sys disabled, or a prefix reserved by another user — report it and
            // stay off rather than take the app down over an optional endpoint.
            listener.Close();
            error = ex.Message;
            _logger.LogWarning(ex, "Local monitoring API could not bind port {Port}", port);
            return false;
        }

        var cancellation = new CancellationTokenSource();
        _current = new ListenerState(listener, cancellation, port);
        StatusMessage = $"Listening on http://127.0.0.1:{port}/";
        _ = Task.Run(() => AcceptLoopAsync(listener, cancellation.Token));
        _logger.LogInformation("Local monitoring API listening on http://127.0.0.1:{Port}/", port);
        error = string.Empty;
        return true;
    }

    private void StopLocked()
    {
        if (_current is null)
        {
            return;
        }

        var state = _current;
        _current = null;
        StatusMessage = "Off.";
        StopListener(state);
    }

    private void StopListener(ListenerState state)
    {
        try
        {
            state.Cancellation.Cancel();
            state.Listener.Stop();
            state.Listener.Close();
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Local monitoring API shutdown was not clean");
        }

        state.Cancellation.Dispose();
    }

    private async Task AcceptLoopAsync(HttpListener listener, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            HttpListenerContext context;
            try
            {
                context = await listener.GetContextAsync().ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is HttpListenerException or ObjectDisposedException or InvalidOperationException)
            {
                return; // listener stopped — normal shutdown
            }
            catch (Exception ex)
            {
                // Anything else must not leave a faulted, unobserved task behind.
                _logger.LogDebug(ex, "Local monitoring accept loop ended");
                return;
            }

            _ = Task.Run(() => HandleRequest(context), CancellationToken.None);
        }
    }

    private void HandleRequest(HttpListenerContext context)
    {
        try
        {
            var request = context.Request;
            var response = context.Response;

            if (!string.Equals(request.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase))
            {
                Write(response, "text/plain; charset=utf-8", "Only GET is supported.\n", 405);
                return;
            }

            var snapshot = _hardwareMonitor.LatestSnapshot;
            if (snapshot is null)
            {
                Write(response, "text/plain; charset=utf-8", "No hardware snapshot yet.\n", 503);
                return;
            }

            var version = CurrentVersion();
            var path = (request.Url?.AbsolutePath ?? "/").TrimEnd('/');
            switch (path)
            {
                case "/metrics":
                    Write(response, "text/plain; version=0.0.4; charset=utf-8",
                        MetricsFormatter.FormatPrometheus(snapshot, version), 200);
                    break;
                case "/api/v1/snapshot":
                    Write(response, "application/json; charset=utf-8",
                        MetricsFormatter.FormatJson(snapshot, version), 200);
                    break;
                default:
                    Write(response, "text/plain; charset=utf-8", "Not found.\n", 404);
                    break;
            }
        }
        catch (Exception ex)
        {
            // A browser closing mid-write, a malformed URL, a formatting failure — one bad request
            // must never reach the global handler or stop the listener.
            _logger.LogDebug(ex, "Local monitoring request failed");
            try
            {
                context.Response.Abort();
            }
            catch
            {
                // Nothing left to clean up.
            }
        }
    }

    private static void Write(HttpListenerResponse response, string contentType, string body, int statusCode)
    {
        var bytes = Encoding.UTF8.GetBytes(body);
        response.StatusCode = statusCode;
        response.ContentType = contentType;
        response.ContentEncoding = Encoding.UTF8;
        response.Headers["Cache-Control"] = "no-store";
        response.ContentLength64 = bytes.Length;
        using var stream = response.OutputStream;
        stream.Write(bytes, 0, bytes.Length);
    }

    private static string CurrentVersion() =>
        Assembly.GetEntryAssembly()?.GetName().Version?.ToString(3) ?? "unknown";

    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            StopLocked();
        }
    }

    private sealed record ListenerState(HttpListener Listener, CancellationTokenSource Cancellation, int Port);
}

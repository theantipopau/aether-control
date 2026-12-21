using AetherControl.Core.Models;

namespace AetherControl.Core.Alerts;

/// <summary>
/// Spots a fan header that was spinning and now reads 0 RPM: a dead fan or a loose cable. Headers
/// that never spun are ignored (most boards have several with nothing plugged in). The stop must
/// last <see cref="ConfirmAfter"/>, so one bad read or a wake from sleep raises nothing, and each
/// stop is reported once until that fan spins again. Pure so the rule is unit-tested.
/// </summary>
public sealed class FanStopMonitor
{
    public static readonly TimeSpan ConfirmAfter = TimeSpan.FromSeconds(15);

    // Header name -> when it first read 0 after spinning; null while it is spinning.
    private readonly Dictionary<string, DateTimeOffset?> _headers = new(StringComparer.Ordinal);

    /// <summary>Headers whose stop was confirmed by this snapshot. Call once per snapshot.</summary>
    public IReadOnlyList<string> Update(IReadOnlyList<NamedSensorValue> fans, DateTimeOffset now)
    {
        List<string>? stopped = null;
        foreach (var fan in fans)
        {
            if (fan.Value > 0)
            {
                _headers[fan.Name] = null;
            }
            else if (_headers.TryGetValue(fan.Name, out var since))
            {
                if (since is null)
                {
                    _headers[fan.Name] = now;
                }
                else if (now - since >= ConfirmAfter)
                {
                    _headers.Remove(fan.Name); // reported once; spinning again re-arms it
                    (stopped ??= []).Add(fan.Name);
                }
            }
        }

        return stopped ?? [];
    }
}

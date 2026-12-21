using AetherControl.Core.Alerts;
using AetherControl.Core.Events;
using AetherControl.Core.Interfaces;
using AetherControl.Services.Hardware;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;

namespace AetherControl.App.Services;

/// <summary>
/// Fires a Windows toast the moment CPU or GPU temperature crosses its configured threshold, or a
/// case fan that was spinning stops.
/// Edge-triggered with hysteresis, not "notify on every poll while above threshold" — without
/// that, a CPU sitting right at 85°C would spam a new toast every second. Requires
/// <see cref="AppNotificationManager.Register"/> to have been called once at app startup
/// (see <c>App.xaml.cs</c>) — unpackaged WinUI3 apps need that before <c>Show</c> will work.
/// </summary>
public sealed class TemperatureAlertService : IDisposable
{
    private readonly IHardwareMonitorService _hardwareMonitor;
    private readonly AlertSettingsStore _settingsStore;
    private readonly AlertLog _alertLog;
    // Hysteresis and the "a missing sensor is not a temperature" rule live in the pure gate,
    // where they are unit-tested.
    private readonly TemperatureAlertGate _cpuGate = new();
    private readonly TemperatureAlertGate _gpuGate = new();
    private readonly FanLabelStore _fanLabels;
    private readonly FanStopMonitor _fanStops = new();

    public TemperatureAlertService(IHardwareMonitorService hardwareMonitor, FanLabelStore fanLabels, AlertSettingsStore settingsStore, AlertLog alertLog)
    {
        _hardwareMonitor = hardwareMonitor;
        _fanLabels = fanLabels;
        _settingsStore = settingsStore;
        _alertLog = alertLog;
        _hardwareMonitor.SnapshotUpdated += OnSnapshotUpdated;
    }

    private void OnSnapshotUpdated(object? sender, SensorsUpdatedEventArgs e)
    {
        var settings = _settingsStore.Current;
        // Always fed, so switching the setting on later doesn't start from a blank memory.
        foreach (var fan in _fanStops.Update(e.Snapshot.Motherboard.FanSpeeds, e.Snapshot.TimestampUtc))
        {
            if (settings.FanStopEnabled)
            {
                Raise("Fan stopped", $"{_fanLabels.GetLabel(fan, fan)} was spinning and now reads 0 RPM. Check the fan and its cable.");
            }
        }

        if (!settings.Enabled)
        {
            return;
        }

        CheckThreshold(e.Snapshot.Cpu.TemperatureCelsius, settings.CpuTemperatureThreshold, "CPU", _cpuGate);
        CheckThreshold(e.Snapshot.Gpu.TemperatureCelsius, settings.GpuTemperatureThreshold, "GPU", _gpuGate);
    }

    private void CheckThreshold(double currentTemp, double threshold, string label, TemperatureAlertGate gate)
    {
        if (!gate.Update(currentTemp, threshold))
        {
            return;
        }

        Raise($"{label} running hot", $"{label} temperature has reached {currentTemp:F0}°C (threshold {threshold:F0}°C).");
    }

    private void Raise(string title, string message)
    {
        // Session history as well as a toast: the Overview hero surfaces the latest entry so a
        // crossing that fired while the window was hidden isn't gone the moment the toast fades.
        _alertLog.Add(DateTimeOffset.UtcNow, title, message);
        ShowAlert(title, message);
    }

    /// <summary>Shows a Windows toast. Public static so Settings' "Send test notification" can
    /// exercise the exact same pipeline a real temperature trip uses. <paramref name="page"/> is
    /// the deep-link key the App's <c>NotificationInvoked</c> handler navigates to on click
    /// ("dashboard" for real temperature trips, "settings" for the test button). A click on a
    /// toast without a recognised key just foregrounds the app.</summary>
    public static bool ShowAlert(string title, string message, string page = "dashboard")
    {
        try
        {
            var notification = new AppNotificationBuilder()
                .AddText(title)
                .AddText(message)
                .AddArgument("page", page)
                .BuildNotification();
            AppNotificationManager.Default.Show(notification);
            return notification.Id != 0; // 0 means Windows didn't accept it
        }
        catch
        {
            // A failed toast (e.g. notifications disabled in Windows Settings) must never take
            // down the hardware-monitoring loop this is riding on.
            return false;
        }
    }

    public void Dispose() => _hardwareMonitor.SnapshotUpdated -= OnSnapshotUpdated;
}

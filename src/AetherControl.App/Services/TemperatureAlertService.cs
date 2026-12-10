using AetherControl.Core.Alerts;
using AetherControl.Core.Events;
using AetherControl.Core.Interfaces;
using AetherControl.Services.Hardware;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;

namespace AetherControl.App.Services;

/// <summary>
/// Fires a Windows toast the moment CPU or GPU temperature crosses its configured threshold.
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

    public TemperatureAlertService(IHardwareMonitorService hardwareMonitor, AlertSettingsStore settingsStore, AlertLog alertLog)
    {
        _hardwareMonitor = hardwareMonitor;
        _settingsStore = settingsStore;
        _alertLog = alertLog;
        _hardwareMonitor.SnapshotUpdated += OnSnapshotUpdated;
    }

    private void OnSnapshotUpdated(object? sender, SensorsUpdatedEventArgs e)
    {
        var settings = _settingsStore.Current;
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

        var title = $"{label} running hot";
        var message = $"{label} temperature has reached {currentTemp:F0}°C (threshold {threshold:F0}°C).";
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
    public static void ShowAlert(string title, string message, string page = "dashboard")
    {
        try
        {
            var notification = new AppNotificationBuilder()
                .AddText(title)
                .AddText(message)
                .AddArgument("page", page)
                .BuildNotification();
            AppNotificationManager.Default.Show(notification);
        }
        catch
        {
            // A failed toast (e.g. notifications disabled in Windows Settings) must never take
            // down the hardware-monitoring loop this is riding on.
        }
    }

    public void Dispose() => _hardwareMonitor.SnapshotUpdated -= OnSnapshotUpdated;
}

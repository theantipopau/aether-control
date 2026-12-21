using AetherControl.Core.Alerts;
using AetherControl.Core.Enums;
using AetherControl.Core.Events;
using AetherControl.Core.Interfaces;
using AetherControl.Services.Hardware;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;

namespace AetherControl.App.Services;

/// <summary>
/// Fires a Windows toast the moment a CPU, GPU or drive temperature (or the memory load) crosses its
/// configured threshold, or a case fan that was spinning stops.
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
    private readonly TemperatureAlertGate _ramGate = new();
    private readonly Dictionary<string, TemperatureAlertGate> _driveGates = [];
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

        if (settings.DriveEnabled)
        {
            foreach (var drive in e.Snapshot.Drives)
            {
                if (drive.TemperatureQuality != MetricQuality.Good)
                {
                    continue; // a carried-over value is not a new reading
                }

                if (!_driveGates.TryGetValue(drive.DeviceId, out var gate))
                {
                    _driveGates[drive.DeviceId] = gate = new TemperatureAlertGate();
                }

                CheckThreshold(drive.TemperatureCelsius, settings.DriveTemperatureThreshold, drive.Model, gate);
            }
        }

        var memory = e.Snapshot.Memory.UtilisationPercent;
        if (settings.RamEnabled && _ramGate.Update(memory, settings.RamLoadThreshold))
        {
            Raise("Memory almost full", $"{memory:F0}% of memory is in use (threshold {settings.RamLoadThreshold:F0}%).");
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

    /// <summary>Shows a pop-up from the tray icon. Set by the main window, which owns the icon.</summary>
    public static Action<string, string>? TrayPopup { get; set; }

    /// <summary>Shows a Windows toast, or a tray pop-up when Windows won't take the toast (0.9.12 could
    /// not register for toasts at all, so alerts were only visible in the app). Public static so Settings' "Send test notification" can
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
            if (notification.Id != 0) // 0 means Windows didn't accept it
            {
                return true;
            }
        }
        catch
        {
            // A failed toast (e.g. notifications disabled in Windows Settings) must never take
            // down the hardware-monitoring loop this is riding on.
        }

        TrayPopup?.Invoke(title, message);
        return TrayPopup is not null;
    }

    public void Dispose() => _hardwareMonitor.SnapshotUpdated -= OnSnapshotUpdated;
}

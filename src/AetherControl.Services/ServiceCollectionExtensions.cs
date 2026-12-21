using AetherControl.Core.Interfaces;
using AetherControl.Core.Timing;
using AetherControl.Data;
using AetherControl.Data.Repositories;
using AetherControl.Plugins.Abstractions;
using AetherControl.Services.Devices;
using AetherControl.Services.Firmware;
using AetherControl.Services.Hardware;
using AetherControl.Services.History;
using AetherControl.Services.Metrics;
using AetherControl.Services.Network;
using AetherControl.Services.Optimisation;
using AetherControl.Services.Plugins;
using AetherControl.Services.Processes;
using AetherControl.Services.Rgb;
using AetherControl.Services.Settings;
using Microsoft.Extensions.DependencyInjection;

namespace AetherControl.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAetherControlServices(this IServiceCollection services, string? databasePath = null)
    {
        services.AddSingleton(new SqliteConnectionFactory(databasePath ?? SqliteConnectionFactory.GetDefaultDatabasePath()));
        services.AddSingleton<SettingsRepository>();
        services.AddSingleton<HistoryRepository>();
        services.AddSingleton<LayoutRepository>();
        services.AddSingleton<OptimisationLogRepository>();

        services.AddSingleton<ISettingsService, SettingsService>();
        services.AddSingleton<IHistoryService, HistoryService>();

        // Shared cross-window focus flag for the adaptive poll cadence — written by each window's
        // Activated handler, read by HardwareMonitorService's background timer.
        services.AddSingleton<UiActivityTracker>();

        services.AddHttpClient<INetworkMonitorService, NetworkMonitorService>();
        services.AddHttpClient<AetherControl.Core.Updates.IUpdateCheckService, Updates.GitHubUpdateCheckService>(
            client => client.Timeout = TimeSpan.FromSeconds(10));
        services.AddSingleton<FanLabelStore>();
        services.AddSingleton<AlertSettingsStore>();
        services.AddSingleton<ThermalAuraSettingsStore>();
        // Optional read-only loopback endpoint (/metrics and /api/v1/snapshot). Singleton so one
        // process owns exactly one port, like every other shared source of truth here.
        services.AddSingleton<MetricsServerSettingsStore>();
        services.AddSingleton<LocalMetricsServer>();
        // Session alert history (Core AlertLog): written by TemperatureAlertService's background
        // trips, read once per dashboard poll to surface the latest alert in the Overview hero.
        services.AddSingleton<AetherControl.Core.Alerts.AlertLog>();
        services.AddSingleton<AutostartService>();
        // HardwareMonitorService implements both interfaces but must stay a single instance —
        // it owns the one LibreHardwareMonitor Computer session the whole process is allowed to
        // have open (see the class's own doc comment). Resolving IFanControlService separately
        // with its own AddSingleton<,> registration would silently construct a second Computer.
        services.AddSingleton<HardwareMonitorService>();
        services.AddSingleton<IHardwareMonitorService>(sp => sp.GetRequiredService<HardwareMonitorService>());
        services.AddSingleton<IFanControlService>(sp => sp.GetRequiredService<HardwareMonitorService>());

        services.AddSingleton<WindowsCleanupService>();
        services.AddSingleton<StartupAnalysisService>();
        services.AddSingleton<RestorePointService>();
        services.AddSingleton<GamingProfileService>();
        services.AddSingleton<IOptimisationService, OptimisationService>();
        services.AddSingleton<IGameProfileService, GameProfileService>();
        // Closed-loop fan-curve driver. Singleton for the same reason HardwareMonitorService is:
        // it subscribes to the shared snapshot and writes hardware state, so a per-page instance
        // would both double-drive the Super I/O chip and hand every channel back to BIOS when a
        // page's ViewModel is disposed on navigation away. The generic host disposes it at
        // shutdown (which resets channels to automatic, like process exit does).
        services.AddSingleton<FanCurveSettingsStore>();
        services.AddSingleton<FanCurveController>();

        services.AddSingleton<OpenRgbService>();
        services.AddSingleton<CorsairHidDirectService>();
        services.AddSingleton<AsusAuraUsbService>();
        services.AddSingleton<LightingSettingsStore>();
        services.AddSingleton<IRgbService, CompositeRgbService>();
        services.AddSingleton<IFirmwareDriverService, FirmwareDriverService>();
        services.AddSingleton<IPeripheralDetectionService, PeripheralDetectionService>();
        services.AddSingleton<ProcessRankerService>();
        services.AddSingleton<IFpsSource, RtssFpsSource>();
        services.AddSingleton<RtssOverlayService>();
        services.AddSingleton<IPluginManager, PluginManager>();

        return services;
    }
}

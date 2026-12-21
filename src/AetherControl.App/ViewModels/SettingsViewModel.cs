using System.ComponentModel;
using AetherControl.App.Services;
using AetherControl.App.Theming;
using AetherControl.Core.Enums;
using AetherControl.Core.Interfaces;
using AetherControl.Core.Models;
using AetherControl.Core.Updates;
using AetherControl.Services.Updates;
using AetherControl.Services.Hardware;
using AetherControl.Services.Metrics;
using AetherControl.Services.Optimisation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AetherControl.App.ViewModels;

public sealed partial class SettingsViewModel : ObservableObject
{
    // The only MetricKind values TrayReadoutFormatter actually knows how to render — see
    // TrayMetricOption's own doc comment for why the picker doesn't just enumerate the full enum.
    private static readonly (MetricKind Metric, string DisplayName, bool DefaultEnabled)[] SupportedTrayMetrics =
    [
        (MetricKind.CpuTemperature, "CPU temperature", true),
        (MetricKind.CpuUtilisation, "CPU utilisation", false),
        (MetricKind.GpuTemperature, "GPU temperature", true),
        (MetricKind.GpuUtilisation, "GPU utilisation", false),
        (MetricKind.RamUtilisationPercent, "RAM utilisation", true),
        (MetricKind.NetworkDownloadKbps, "Network download", false),
        (MetricKind.NetworkUploadKbps, "Network upload", false)
    ];

    // Every value that should be written as soon as the user changes it. Status and result
    // messages are deliberately absent: they change during a save, so including them would
    // schedule another save from inside the first one.
    private static readonly HashSet<string> AutoSaveProperties =
    [
        nameof(Accent),
        nameof(DashboardRefreshMs),
        nameof(StartWithWindows),
        nameof(StartMinimisedToTray),
        nameof(MinimiseToTrayOnClose),
        nameof(HistoryRetentionDays),
        nameof(LoggingEnabled),
        nameof(LogLevel),
        nameof(TemperatureAlertsEnabled),
        nameof(FanStopAlertsEnabled),
        nameof(MainGlowEnabled),
        nameof(PortraitGlowEnabled),
        nameof(LocalApiEnabled),
        nameof(LocalApiPort),
        nameof(PortraitSkinIndex),
        nameof(CpuTemperatureAlertThreshold),
        nameof(GpuTemperatureAlertThreshold),
        nameof(DriveAlertsEnabled),
        nameof(DriveTemperatureAlertThreshold),
        nameof(RamAlertsEnabled),
        nameof(RamLoadAlertThreshold),
        nameof(RtssOverlayEnabled),
        nameof(CheckForUpdatesOnStartup),
        nameof(ShowPublicIp)
    ];

    private readonly ISettingsService _settingsService;
    private readonly IHardwareMonitorService _hardwareMonitor;
    private readonly AlertSettingsStore _alertSettingsStore;
    private readonly ThermalAuraSettingsStore _auraSettingsStore;
    private readonly MetricsServerSettingsStore _metricsSettingsStore;
    private readonly LocalMetricsServer _metricsServer;
    private readonly AutostartService _autostartService;
    private readonly AetherControl.Core.Alerts.AlertLog _alertLog;
    private readonly SemaphoreSlim _saveLock = new(1, 1);

    private CancellationTokenSource? _autoSaveDebounce;
    private bool _initialized;
    private bool _suppressAutoSave;
    private bool _isDirty;
    // Incremented for every user change and for an import. A queued auto-save captures its
    // generation and skips if a newer change (or an import) has superseded it.
    private int _saveGeneration;
    private int _lastAppliedRefreshMs;
    // The toggle reflects Task Scheduler's real state on open, which can legitimately differ
    // from the database. Remember what was last applied so an unrelated auto-save does not run
    // schtasks again, while still applying a real toggle change (including drift repair).
    private bool _lastAppliedStartWithWindows;

    // Dark-only: Themes/Colors.xaml is a single hardcoded dark palette and App.xaml pins
    // RequestedTheme="Dark" so stock WinUI chrome matches it regardless of the system theme.
    // AppSettings still has a Theme field (left alone — no reason to force a data migration over
    // this), but the picker that let a user select an option with zero effect was removed from
    // Settings' UI.
    [ObservableProperty] private AccentColor accent;
    [ObservableProperty] private double dashboardRefreshMs;
    [ObservableProperty] private bool startWithWindows;
    [ObservableProperty] private bool startMinimisedToTray;
    [ObservableProperty] private bool minimiseToTrayOnClose;
    [ObservableProperty] private double historyRetentionDays;
    [ObservableProperty] private bool loggingEnabled;
    [ObservableProperty] private string logLevel = "Information";
    [ObservableProperty] private string statusMessage = string.Empty;
    [ObservableProperty] private IReadOnlyList<TrayMetricOption> trayMetricOptions = [];
    [ObservableProperty] private bool temperatureAlertsEnabled;
    [ObservableProperty] private bool fanStopAlertsEnabled;
    [ObservableProperty] private bool mainGlowEnabled;
    [ObservableProperty] private bool portraitGlowEnabled;
    [ObservableProperty] private bool localApiEnabled;
    [ObservableProperty] private double localApiPort = LocalMetricsServer.DefaultPort;
    [ObservableProperty] private string localApiStatusText = "Off.";
    // Index into PortraitSkinApplier.Skins (ComboBox binds SelectedIndex — SelectedItem's object
    // type won't TwoWay-bind under x:Bind, same reason as the fan-curve preset picker).
    [ObservableProperty] private int portraitSkinIndex;
    [ObservableProperty] private double cpuTemperatureAlertThreshold;
    [ObservableProperty] private double gpuTemperatureAlertThreshold;
    [ObservableProperty] private bool driveAlertsEnabled;
    [ObservableProperty] private double driveTemperatureAlertThreshold;
    [ObservableProperty] private bool ramAlertsEnabled;
    [ObservableProperty] private double ramLoadAlertThreshold;
    // Opt-in and off by default: the only reading that leaves this PC.
    [ObservableProperty] private bool showPublicIp;

    public IReadOnlyList<AccentColor> AccentOptions { get; } = Enum.GetValues<AccentColor>();
    public IReadOnlyList<string> PortraitSkinOptions { get; } =
        Theming.PortraitSkinApplier.Skins.Select(s => s.Label).ToList();
    public IReadOnlyList<string> LogLevelOptions { get; } = ["Debug", "Information", "Warning", "Error"];

    // ── About & updates ──
    private readonly IUpdateCheckService _updateCheckService;
    private readonly AetherControl.Services.Processes.RtssOverlayService _rtssOverlay;
    [ObservableProperty] private bool rtssOverlayEnabled;
    [ObservableProperty] private bool checkForUpdatesOnStartup;
    [ObservableProperty] private string updateStatusText = "Not checked yet.";
    [ObservableProperty] private string? releaseUrl;
    [ObservableProperty] private Uri? releaseUri;
    [ObservableProperty] private bool isCheckingForUpdates;

    /// <summary>"0.9.0" plus the short commit the build came from, when the SDK stamped one.</summary>
    public string AppVersionText { get; } = FormatVersion(GitHubUpdateCheckService.CurrentVersion);
    public string RuntimeText { get; } = $".NET {Environment.Version} · {System.Runtime.InteropServices.RuntimeInformation.OSDescription}";

    public SettingsViewModel(ISettingsService settingsService, IHardwareMonitorService hardwareMonitor,
        AlertSettingsStore alertSettingsStore, ThermalAuraSettingsStore auraSettingsStore, AutostartService autostartService,
        IUpdateCheckService updateCheckService, AetherControl.Core.Alerts.AlertLog alertLog, AetherControl.Services.Processes.RtssOverlayService rtssOverlay,
        MetricsServerSettingsStore metricsSettingsStore, LocalMetricsServer metricsServer)
    {
        _hardwareMonitor = hardwareMonitor;
        _metricsSettingsStore = metricsSettingsStore;
        _metricsServer = metricsServer;
        LocalApiEnabled = metricsSettingsStore.Current.Enabled;
        LocalApiPort = metricsSettingsStore.Current.Port;
        // The server is started by App.OnLaunched; this reports what is actually live, not what
        // the saved switch says (and includes the reason when a bind failed).
        LocalApiStatusText = metricsServer.StatusMessage;
        _updateCheckService = updateCheckService;
        _rtssOverlay = rtssOverlay;
        _alertLog = alertLog;
        _settingsService = settingsService;
        _alertSettingsStore = alertSettingsStore;
        _auraSettingsStore = auraSettingsStore;
        _autostartService = autostartService;

        var current = _settingsService.Current;
        ApplySettingsToView(current);
        _lastAppliedRefreshMs = current.DashboardRefreshMs;
        // Reflects the real Task Scheduler state, not just whatever was last saved to the database.
        _lastAppliedStartWithWindows = _autostartService.IsEnabled();
        StartWithWindows = _lastAppliedStartWithWindows;

        MainGlowEnabled = auraSettingsStore.Current.MainGlowEnabled;
        PortraitGlowEnabled = auraSettingsStore.Current.PortraitGlowEnabled;

        var alerts = _alertSettingsStore.Current;
        TemperatureAlertsEnabled = alerts.Enabled;
        FanStopAlertsEnabled = alerts.FanStopEnabled;
        CpuTemperatureAlertThreshold = alerts.CpuTemperatureThreshold;
        GpuTemperatureAlertThreshold = alerts.GpuTemperatureThreshold;
        DriveAlertsEnabled = alerts.DriveEnabled;
        DriveTemperatureAlertThreshold = alerts.DriveTemperatureThreshold;
        RamAlertsEnabled = alerts.RamEnabled;
        RamLoadAlertThreshold = alerts.RamLoadThreshold;

        _ = LoadTrayMetricOptionsAsync();
        _initialized = true;
    }

    /// <summary>Writes every changed value after a short pause. This replaced the single Save
    /// button at the bottom of a long page: a toggle near the top could be lost by navigating
    /// away, and the button sat below the fold on a 1080p screen.</summary>
    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (_initialized && !_suppressAutoSave && e.PropertyName is { } name && AutoSaveProperties.Contains(name))
        {
            QueueAutoSave();
        }
    }

    private void QueueAutoSave()
    {
        _isDirty = true;
        var generation = ++_saveGeneration;
        _autoSaveDebounce?.Cancel();
        _autoSaveDebounce?.Dispose();
        _autoSaveDebounce = new CancellationTokenSource();
        _ = AutoSaveAsync(generation, _autoSaveDebounce.Token);
    }

    private async Task AutoSaveAsync(int generation, CancellationToken cancellationToken)
    {
        try
        {
            // A NumberBox can emit several values while the user types or holds the spinner.
            await Task.Delay(350, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        try
        {
            await SaveCoreAsync(generation);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Couldn't save settings: {ex.Message}";
        }
    }

    /// <summary>Saves any debounced change now. The page calls this when it unloads, so a
    /// toggle changed just before navigating away is not lost in the debounce window. It is a
    /// no-op when nothing changed, so leaving Settings does not rewrite every store.</summary>
    public async Task FlushAsync()
    {
        _autoSaveDebounce?.Cancel();
        if (_isDirty)
        {
            await SaveAsync();
        }
    }

    private void ApplySettingsToView(AppSettings current)
    {
        Accent = current.Accent;
        DashboardRefreshMs = current.DashboardRefreshMs;
        StartWithWindows = current.StartWithWindows;
        StartMinimisedToTray = current.StartMinimisedToTray;
        MinimiseToTrayOnClose = current.MinimiseToTrayOnClose;
        HistoryRetentionDays = current.HistoryRetentionDays;
        LoggingEnabled = current.LoggingEnabled;
        LogLevel = current.LogLevel;
        CheckForUpdatesOnStartup = current.CheckForUpdatesOnStartup;
        RtssOverlayEnabled = current.RtssOverlayEnabled;
        ShowPublicIp = current.ShowPublicIp;
        PortraitSkinIndex = Math.Max(0, Theming.PortraitSkinApplier.Skins
            .Select((skin, index) => (skin, index))
            .FirstOrDefault(pair => pair.skin.Id == Theming.PortraitSkinApplier.Normalise(current.PortraitSkin)).index);
    }

    /// <summary>Re-applies imported settings to the controls while auto-save is suppressed. The
    /// imported values are already in the database; writing the old control values back would
    /// silently undo the import on the next edit.</summary>
    private void ReloadFromCurrent()
    {
        _suppressAutoSave = true;
        try
        {
            ApplySettingsToView(_settingsService.Current);
        }
        finally
        {
            _suppressAutoSave = false;
        }
    }

    private async Task LoadTrayMetricOptionsAsync()
    {
        var stored = await _settingsService.GetTrayMetricPreferencesAsync();
        var enabledByMetric = stored.ToDictionary(p => p.Metric, p => p.Enabled);

        var options = SupportedTrayMetrics
            .Select(m => new TrayMetricOption(m.Metric, m.DisplayName, enabledByMetric.GetValueOrDefault(m.Metric, m.DefaultEnabled)))
            .ToList();

        TrayMetricOptions = options;
        foreach (var option in options)
        {
            option.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(TrayMetricOption.IsEnabled))
                {
                    QueueAutoSave();
                }
            };
        }
    }

    // Wrapper so a failed explicit save shows on the page instead of faulting the caller.
    private async Task SaveAsync()
    {
        try
        {
            await SaveCoreAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Couldn't save settings: {ex.Message}";
        }
    }

    private async Task SaveCoreAsync(int? autoSaveGeneration = null)
    {
        // One save at a time: an auto-save can still be running when the next change lands.
        await _saveLock.WaitAsync();
        try
        {
            if (autoSaveGeneration is { } generation && generation != _saveGeneration)
            {
                // A newer change or an import has already superseded this queued save. Writing
                // the control values now would put stale data over the import.
                return;
            }

            var generationAtStart = _saveGeneration;
            StatusMessage = "Saving…";
            // Only mention the restart when the accent actually changed; every other auto-save
            // must not repeat that sentence.
            var accentChanged = Accent != _settingsService.Current.Accent;
            var updated = _settingsService.Current;
            updated.Accent = Accent;
            updated.DashboardRefreshMs = (int)DashboardRefreshMs;
            updated.StartWithWindows = StartWithWindows;
            updated.StartMinimisedToTray = StartMinimisedToTray;
            updated.MinimiseToTrayOnClose = MinimiseToTrayOnClose;
            updated.HistoryRetentionDays = (int)HistoryRetentionDays;
            updated.LoggingEnabled = LoggingEnabled;
            updated.LogLevel = LogLevel;
            updated.CheckForUpdatesOnStartup = CheckForUpdatesOnStartup;
            updated.RtssOverlayEnabled = RtssOverlayEnabled;
            updated.ShowPublicIp = ShowPublicIp;
            updated.PortraitSkin = Theming.PortraitSkinApplier.Skins[Math.Clamp(PortraitSkinIndex, 0, Theming.PortraitSkinApplier.Skins.Count - 1)].Id;

            // Was previously a bool saved to the database — nothing ever created or removed the
            // actual Task Scheduler entry. Run it only when the toggle really changed, or every
            // unrelated auto-save would call schtasks.
            var startWithWindowsChanged = StartWithWindows != _lastAppliedStartWithWindows;
            if (startWithWindowsChanged)
            {
                // schtasks can block for seconds; auto-save runs on the UI thread, so never wait
                // for it there. Await the work without holding up rendering.
                await Task.Run(() => _autostartService.SetEnabled(StartWithWindows));
            }

            await _settingsService.SaveAsync(updated);
            if (startWithWindowsChanged)
            {
                // Only remember success after the row is written, so a failed save retries the
                // task change next time instead of believing it already applied.
                _lastAppliedStartWithWindows = StartWithWindows;
            }
            // Apply the normalised copy, not the raw control values: an empty NumberBox can hand
            // back NaN, and the sanitizer is what turns that into a safe interval. This also makes
            // the refresh-rate setting take effect now instead of only after a restart.
            var saved = _settingsService.Current;
            if (saved.DashboardRefreshMs != _lastAppliedRefreshMs)
            {
                // Only restart the poll timer when the rate really changed. Every unrelated
                // auto-save would otherwise reset the hardware and network sampling baselines.
                _hardwareMonitor.SetPollingInterval(TimeSpan.FromMilliseconds(saved.DashboardRefreshMs));
                _lastAppliedRefreshMs = saved.DashboardRefreshMs;
            }

            LoggingSettings.Apply(saved.LoggingEnabled, saved.LogLevel);
            _rtssOverlay.SetEnabled(saved.RtssOverlayEnabled);

            var trayPreferences = TrayMetricOptions
                .Select((option, index) => new TrayMetricPreference { Metric = option.Metric, Enabled = option.IsEnabled, Order = index })
                .ToList();
            await _settingsService.SaveTrayMetricPreferencesAsync(trayPreferences);
            // The tray read these once at startup, so a changed tooltip needed a restart.
            (Microsoft.UI.Xaml.Application.Current as App)?.MainWindow?.ApplyTrayPreferences(trayPreferences);

            _alertSettingsStore.Save(new AlertSettings
            {
                Enabled = TemperatureAlertsEnabled,
                FanStopEnabled = FanStopAlertsEnabled,
                CpuTemperatureThreshold = CpuTemperatureAlertThreshold,
                GpuTemperatureThreshold = GpuTemperatureAlertThreshold,
                DriveEnabled = DriveAlertsEnabled,
                DriveTemperatureThreshold = DriveTemperatureAlertThreshold,
                RamEnabled = RamAlertsEnabled,
                RamLoadThreshold = RamLoadAlertThreshold
            });
            _auraSettingsStore.Save(new ThermalAuraSettings
            {
                MainGlowEnabled = MainGlowEnabled,
                PortraitGlowEnabled = PortraitGlowEnabled
            });

            // NumberBox can hand back NaN for an empty box — fall back to the default rather than
            // casting NaN to an undefined port number.
            var apiPort = double.IsFinite(LocalApiPort)
                ? (int)Math.Clamp(LocalApiPort, 1024, 65535)
                : LocalMetricsServer.DefaultPort;
            _metricsSettingsStore.Save(new MetricsServerSettings
            {
                Enabled = LocalApiEnabled,
                Port = apiPort
            });
            // Applies live: switching it on starts the listener without a restart, switching it off
            // releases the port. The text below reports what actually happened, including a bind
            // failure, so an enabled-but-off API is never silent.
            _metricsServer.Apply(LocalApiEnabled, apiPort);
            LocalApiStatusText = _metricsServer.StatusMessage;

            // Aether Control's own custom-styled elements (gauges, cards, hover borders) pick up the
            // new accent immediately since they share one mutated brush instance; stock WinUI controls
            // (buttons, switches, the nav selection pill) derive from SystemAccentColor through
            // ThemeResource chains that don't reliably re-resolve without a restart.
            AccentPalette.Apply(saved.Accent);
            // Skins mutate shared brushes, so this lands instantly — including an open Portrait window.
            Theming.PortraitSkinApplier.Apply(saved.PortraitSkin);
            StatusMessage = LocalApiEnabled && !_metricsServer.IsRunning
                ? $"Settings saved, but the local monitoring API did not start: {_metricsServer.StatusMessage}"
                : accentChanged
                    ? "Saved. Restart Aether Control to apply the new accent to standard controls."
                    : "Saved.";

            // A change that landed during this save keeps the dirty flag set; its own save runs
            // next. Otherwise this save is the last word and the page-exit flush can skip.
            if (generationAtStart == _saveGeneration)
            {
                _isDirty = false;
            }
        }
        finally
        {
            _saveLock.Release();
        }
    }

    /// <summary>Fires the exact toast + AlertLog path a real temperature trip uses, so the whole
    /// pipeline (registration → toast → Overview hero) is verifiable without heating the CPU.
    /// Records the test as an alert on purpose — seeing it appear in the hero is the point.</summary>
    [RelayCommand]
    private void SendTestAlert()
    {
        var now = DateTimeOffset.UtcNow;
        var title = "Test alert";
        var message = $"This is a test — thresholds are {CpuTemperatureAlertThreshold:F0} °C (CPU) and {GpuTemperatureAlertThreshold:F0} °C (GPU).";
        _alertLog.Add(now, title, message);
        StatusMessage = TemperatureAlertService.ShowAlert(title, message, page: "settings")
            ? "Test notification sent."
            : "Neither Windows nor the tray icon accepted the notification. Alerts still show on the Overview page.";
    }

    [RelayCommand]
    private async Task CheckForUpdatesAsync()
    {
        IsCheckingForUpdates = true;
        UpdateStatusText = "Checking GitHub releases…";
        try
        {
            var result = await _updateCheckService.CheckAsync();
            UpdateStatusText = result.Message ?? result.Status.ToString();
            ReleaseUrl = result.Status == UpdateStatus.UpdateAvailable ? result.ReleaseUrl : null;
            ReleaseUri = Uri.TryCreate(ReleaseUrl, UriKind.Absolute, out var uri) ? uri : null;
        }
        catch (Exception ex)
        {
            UpdateStatusText = $"Update check failed: {ex.Message}";
        }
        finally
        {
            IsCheckingForUpdates = false;
        }
    }

    private static string FormatVersion(string informational)
    {
        // "0.9.0+4f2c1ab9e..." → "0.9.0 (4f2c1ab)"
        var plus = informational.IndexOf('+');
        if (plus < 0)
        {
            return informational;
        }

        var hash = informational[(plus + 1)..];
        return $"{informational[..plus]} ({hash[..Math.Min(7, hash.Length)]})";
    }

    [RelayCommand]
    private async Task ExportAsync()
    {
        try
        {
            var json = await _settingsService.ExportConfigurationAsync();
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Aether Control", "export.json");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path, json);
            StatusMessage = $"Exported to {path}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Export failed: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task ImportAsync()
    {
        var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Aether Control", "export.json");
        if (!File.Exists(path))
        {
            StatusMessage = $"No export found at {path}";
            return;
        }

        try
        {
            var json = await File.ReadAllTextAsync(path);
            // Cancel a pending debounce and wait for a save already in flight before writing the
            // import. Otherwise that save could land afterwards and put the old control values
            // back over the imported ones.
            _autoSaveDebounce?.Cancel();
            // Invalidate every queued auto-save, including one already waiting on the lock: it
            // must not write the old control values after the import lands.
            _saveGeneration++;
            await _saveLock.WaitAsync();
            try
            {
                await _settingsService.ImportConfigurationAsync(json);
            }
            finally
            {
                _saveLock.Release();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Import failed: {ex.Message}";
            return;
        }

        try
        {
            // The imported values are already saved. Reload the controls before any auto-save can
            // write the old values back, then apply them (accent, logging, tray, autostart, API).
            ReloadFromCurrent();
            await LoadTrayMetricOptionsAsync();
            await SaveCoreAsync();
            StatusMessage = "Configuration imported.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Configuration imported, but applying it failed: {ex.Message}";
        }
    }
}

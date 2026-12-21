using AetherControl.App.Views;
using AetherControl.Core.Enums;
using AetherControl.Core.Events;
using AetherControl.Core.Interfaces;
using AetherControl.Core.Models;
using AetherControl.Core.Timing;
using AetherControl.Services.Tray;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace AetherControl.App;

public sealed partial class MainWindow : Window
{
    // Falls back to these when nothing's configured yet in Settings (tray_metric_preferences
    // starts empty on a fresh install) — CPU/GPU temp + RAM is the same trio HWiNFO's tray gadget
    // defaults to, and matches what a glance at the tray icon is actually for.
    private static readonly IReadOnlyList<TrayMetricPreference> DefaultTrayPreferences =
    [
        new() { Metric = MetricKind.CpuTemperature, Enabled = true, Order = 0 },
        new() { Metric = MetricKind.GpuTemperature, Enabled = true, Order = 1 },
        new() { Metric = MetricKind.RamUtilisationPercent, Enabled = true, Order = 2 }
    ];

    private bool _exitRequested;
    private bool _isClosing;
    private PortraitWindow? _portraitWindow;
    private IReadOnlyList<TrayMetricPreference> _trayPreferences = DefaultTrayPreferences;
    private Controls.ThermalAura? _aura;
    private readonly Controls.ThermalToneTracker _auraTone = new();

    public IRelayCommand ShowWindowCommand { get; }
    public IRelayCommand OpenDashboardCommand { get; }
    public IRelayCommand OpenPortraitModeCommand { get; }
    public IAsyncRelayCommand RunOptimisationCommand { get; }
    public IRelayCommand OpenRgbCommand { get; }
    public IRelayCommand OpenFirmwareCommand { get; }
    public IRelayCommand OpenSettingsCommand { get; }
    public IRelayCommand ResetFansCommand { get; }
    public IRelayCommand<string> StartFanCurveCommand { get; }
    public IRelayCommand ExitCommand { get; }

    public MainWindow()
    {
        InitializeComponent();
        Title = "Aether Control";
        ShowWindowCommand = new RelayCommand(ShowAndActivate);
        OpenDashboardCommand = new RelayCommand(() => { ShowAndActivate(); ContentFrame.Navigate(typeof(DashboardPage)); });
        OpenPortraitModeCommand = new RelayCommand(OpenPortraitWindow);
        RunOptimisationCommand = new AsyncRelayCommand(RunOptimisationAsync);
        OpenRgbCommand = new RelayCommand(() => { ShowAndActivate(); ContentFrame.Navigate(typeof(RgbPage)); });
        OpenFirmwareCommand = new RelayCommand(() => { ShowAndActivate(); ContentFrame.Navigate(typeof(FirmwarePage)); });
        OpenSettingsCommand = new RelayCommand(() => { ShowAndActivate(); ContentFrame.Navigate(typeof(SettingsPage)); });
        // Tray-accessible safety valve: stops any curve or manual drive and hands every channel
        // back to BIOS — via the controller's Stop (a raw service reset would be re-driven next tick).
        ResetFansCommand = new RelayCommand(() =>
            App.Services.GetRequiredService<AetherControl.Services.Optimisation.FanCurveController>().Stop());
        StartFanCurveCommand = new RelayCommand<string>(StartFanCurve);
        ExitCommand = new RelayCommand(() => { _exitRequested = true; Close(); });

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        ConfigureTitleBarButtons();
        CreateThermalAura();

        // BaseAlt is Mica's darker-tinted variant — reads correctly against the charcoal palette
        // instead of the lighter default Mica tuned for light-theme apps.
        SystemBackdrop = new MicaBackdrop { Kind = MicaKind.BaseAlt };

        // Reduced motion: drop the page slide entirely rather than shortening it.
        if (!Theming.Motion.AnimationsEnabled)
        {
            ContentFrame.ContentTransitions = null;
        }

        ContentFrame.Navigated += OnContentFrameNavigated;
        ContentFrame.Navigate(typeof(DashboardPage));

        Closed += OnWindowClosed;

        // Alerts are raised on the poll thread; the icon belongs to this one.
        Services.TemperatureAlertService.TrayPopup = (title, message) => DispatcherQueue.TryEnqueue(() =>
        {
            if (!_isClosing)
            {
                TrayIcon.ShowNotification(title, message);
            }
        });

        _ = InitializeTrayPreferencesAsync();
        _ = CheckForUpdatesAtStartupAsync();

        // The welcome guide needs a loaded XamlRoot. The constructor runs before the content is
        // in the visual tree (XamlRoot is null there), so wait for the root's first Loaded event.
        // Activated is a second chance if Loaded races the first layout; the method guards
        // against opening two dialogs.
        RootGrid.Loaded += async (_, _) => await ShowOnboardingIfFirstRunAsync();
        Activated += async (_, _) => await ShowOnboardingIfFirstRunAsync();

        // Ctrl+K anywhere in the window opens the quick-jump palette. RootGrid sees every
        // bubble-up keystroke (focus is virtually always somewhere inside the window), so no
        // per-page hookup is needed — and pages stay ignorant of the palette.
        RootGrid.KeyDown += OnRootGridKeyDown;
        App.Services.GetRequiredService<IHardwareMonitorService>().SnapshotUpdated += OnSnapshotUpdatedForTray;

        // Adaptive poll cadence: focus on either Aether window keeps the monitor at its full rate;
        // both windows unfocused (minimised, closed to tray, or simply alt-tabbed away) plus a
        // quiet machine lets it ease back — see HardwareMonitorService.ComputeEffectiveInterval.
        var uiActivity = App.Services.GetRequiredService<UiActivityTracker>();
        Activated += (_, e) =>
        {
            var active = e.WindowActivationState != WindowActivationState.Deactivated;
            uiActivity.SetWindowActive(UiActivityTracker.MainWindowKey, active);
            // A drift nobody can see (minimised, hidden to tray, alt-tabbed away) shouldn't spend
            // GPU cycles — tone updates still land while paused via UpdateHealthIndicator.
            _aura?.SetDriftPaused(!active);
        };
    }

    /// <summary>First-run welcome dialog, same fire-and-forget shape as the other startup tasks.
    /// A launch only hides itself after onboarding has been seen, so a visible window is always
    /// available to parent the dialog. Best-effort: a welcome dialog must never break launch.</summary>
    private bool _paletteOpen;
    private bool _onboardingOpen;

    private void OnRootGridKeyDown(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
    {
        if (e.Key != Windows.System.VirtualKey.K)
        {
            return;
        }

        var ctrl = Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(Windows.System.VirtualKey.Control);
        if (!ctrl.HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down) || _paletteOpen)
        {
            return;
        }

        e.Handled = true;
        _ = ShowCommandPaletteAsync();
    }

    /// <summary>Ctrl+K catalog: every page by its area name plus the window-level actions that
    /// otherwise hide behind the tray menu. Navigation reuses <see cref="ShowAndNavigateTo"/> so
    /// the nav highlight stays honest; fan reset goes through the curve controller's Stop (which
    /// hands channels back to BIOS itself) rather than the raw service, so a running curve can't
    /// re-drive the channels on the next tick.</summary>
    private async Task ShowCommandPaletteAsync()
    {
        _paletteOpen = true;
        try
        {
            var settings = App.Services.GetRequiredService<ISettingsService>();
            var fanCurves = App.Services.GetRequiredService<AetherControl.Services.Optimisation.FanCurveController>();
            var root = (Content as FrameworkElement)?.XamlRoot;
            if (root is null)
            {
                return;
            }

            var actions = new List<Controls.CommandPaletteDialog.ActionEntry>
            {
                new(new("overview", "Go to Overview", "Live system health", "dashboard home temps"),
                    () => ShowAndNavigateTo(typeof(DashboardPage))),
                new(new("performance", "Go to Performance", "Optimisation and fan control", "cooling fans curve tuneup"),
                    () => ShowAndNavigateTo(typeof(OptimisationPage))),
                new(new("lighting", "Go to Lighting", "RGB devices and scenes", "rgb colour color"),
                    () => ShowAndNavigateTo(typeof(RgbPage))),
                new(new("devices", "Go to Peripherals & Utilities", "Vendor utilities and peripherals", "devices razer logitech"),
                    () => ShowAndNavigateTo(typeof(DeviceUtilitiesPage))),
                new(new("firmware", "Go to Firmware & Drivers", "Driver and chipset status", "drivers bios chipset"),
                    () => ShowAndNavigateTo(typeof(FirmwarePage))),
                new(new("history", "Go to History", "Recorded telemetry", "graphs charts past"),
                    () => ShowAndNavigateTo(typeof(HistoryPage))),
                new(new("diagnostics", "Go to Diagnostics", "Capability report and support bundle", "debug report logs"),
                    () => ShowAndNavigateTo(typeof(DiagnosticsPage))),
                new(new("settings", "Go to Settings", "Preferences, alerts, updates", "config options"),
                    () => ShowAndNavigateTo(typeof(SettingsPage))),
                new(new("portrait", "Open Portrait Mode", "Second-screen stats window", "display monitor screen"),
                    OpenPortraitWindow),
                new(new("optimise", "Run optimisation now", "Runs the first available task", "tuneup clean memory"),
                    () => { if (RunOptimisationCommand.CanExecute(null)) RunOptimisationCommand.Execute(null); }),
                new(new("fans", "Reset all fans to BIOS control", "Stops curves and manual control", "cooling fan curve stop"),
                    fanCurves.Stop),
                new(new("fans-silent", "Fan curve: Silent", "Quietest preset, on every fan", "cooling quiet preset"),
                    () => StartFanCurve("Silent")),
                new(new("fans-balanced", "Fan curve: Balanced", "Everyday preset, on every fan", "cooling normal preset"),
                    () => StartFanCurve("Balanced")),
                new(new("fans-performance", "Fan curve: Performance", "Coolest preset, on every fan", "cooling loud turbo preset"),
                    () => StartFanCurve("Performance")),
                new(new("fans-custom", "Fan curve: Custom", "Your own curve from the Performance page", "cooling preset"),
                    () => StartFanCurve("Custom")),
                new(new("welcome", "Show welcome guide", "First-run introduction", "help onboarding about"),
                    () => { if (root is not null) _ = Controls.OnboardingDialog.ShowAsync(root, settings); }),
            };

            await Controls.CommandPaletteDialog.ShowAsync(root, actions);
        }
        catch
        {
            // Best-effort; a palette that fails to open must never break the window.
        }
        finally
        {
            _paletteOpen = false;
        }
    }

    private async Task ShowOnboardingIfFirstRunAsync()
    {
        try
        {
            var settings = App.Services.GetRequiredService<ISettingsService>();
            if (_onboardingOpen || settings.Current.HasSeenOnboarding)
            {
                return;
            }

            var xamlRoot = (Content as FrameworkElement)?.XamlRoot;
            if (xamlRoot is null)
            {
                return; // Loaded can fire before the root is fully connected; retry next launch.
            }

            _onboardingOpen = true;
            try
            {
                await Controls.OnboardingDialog.ShowAsync(xamlRoot, settings);
            }
            finally
            {
                _onboardingOpen = false;
            }
        }
        catch
        {
            // Best-effort; the dialog is re-openable from Settings → About.
        }
    }

    /// <summary>Tray and Ctrl+K preset switch. Follows whichever temperature source was used last.</summary>
    private static void StartFanCurve(string? name)
    {
        var settings = App.Services.GetRequiredService<AetherControl.Services.Optimisation.FanCurveSettingsStore>();
        if (settings.Curves.FirstOrDefault(c => c.Name == name) is { } curve)
        {
            App.Services.GetRequiredService<AetherControl.Services.Optimisation.FanCurveController>().Start(curve, settings.Source);
        }
    }

    internal void ApplyTrayPreferences(IReadOnlyList<TrayMetricPreference> preferences) => _trayPreferences = preferences;

    private async Task InitializeTrayPreferencesAsync()
    {
        var stored = await App.Services.GetRequiredService<ISettingsService>().GetTrayMetricPreferencesAsync();
        if (stored.Count > 0)
        {
            _trayPreferences = stored;
        }
    }

    /// <summary>Only when the user opted in (Settings → About, off by default). A newer release puts a
    /// small badge on Settings — no dialog, no toast, no download; Settings shows the details.</summary>
    private async Task CheckForUpdatesAtStartupAsync()
    {
        try
        {
            var settings = App.Services.GetRequiredService<ISettingsService>();
            if (!settings.Current.CheckForUpdatesOnStartup)
            {
                return;
            }

            var result = await App.Services.GetRequiredService<AetherControl.Core.Updates.IUpdateCheckService>().CheckAsync();
            if (result.Status == AetherControl.Core.Updates.UpdateStatus.UpdateAvailable
                && RootNavigationView.SettingsItem is NavigationViewItem settingsItem)
            {
                settingsItem.InfoBadge = new InfoBadge();
                ToolTipService.SetToolTip(settingsItem, $"Settings — {result.Message}");
            }
        }
        catch
        {
            // Best-effort; the manual check in Settings reports failures properly.
        }
    }

    private void OnSnapshotUpdatedForTray(object? sender, SensorsUpdatedEventArgs e)
    {
        // Fires on HardwareMonitorService's background polling thread — TrayIcon is a UI-thread object.
        var readout = TrayReadoutFormatter.Format(e.Snapshot, _trayPreferences);
        DispatcherQueue.TryEnqueue(() =>
        {
            // A callback can already be sitting in the UI-thread dispatch queue (enqueued from a
            // poll moments before the user closed the window) by the time OnWindowClosed disposes
            // TrayIcon — unsubscribing there stops NEW callbacks, this guard is what stops one
            // that's already queued from touching the now-closed TrayIcon.
            if (!_isClosing)
            {
                var text = string.IsNullOrWhiteSpace(readout) ? "Aether Control" : readout;
                TrayIcon.ToolTipText = text;
                // The native popup rebuilds from this same MenuFlyout on every open, so updating the
                // header item here keeps the menu's first row as live as the tooltip.
                TrayLiveItem.Text = text;
                UpdateHealthIndicator(e.Snapshot);
            }
        });
    }

    /// <summary>Thermal Aura backdrop, bottom layer above the Mica. Created only when the setting
    /// is on — off means the control never exists, not a hidden visual. Best-effort: a backdrop
    /// must never take down startup, so anything here fails silent. Takes effect on restart (the
    /// setting is read once, same precedent as the stock-control accent path).</summary>
    private void CreateThermalAura()
    {
        try
        {
            if (!App.Services.GetRequiredService<AetherControl.Services.Hardware.ThermalAuraSettingsStore>().Current.MainGlowEnabled)
            {
                return;
            }

            _aura = new Controls.ThermalAura();
            Grid.SetRowSpan(_aura, 2);
            RootGrid.Children.Insert(0, _aura);
        }
        catch
        {
            _aura = null;
        }
    }

    private void ConfigureTitleBarButtons()
    {
        var titleBar = AppWindow.TitleBar;
        titleBar.ButtonBackgroundColor = Colors.Transparent;
        titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
        // Title-bar caption buttons take Color values, not brushes — read from the same tokens.
        var resources = Microsoft.UI.Xaml.Application.Current.Resources;
        var primary = (Color)resources["TextPrimaryColor"];
        titleBar.ButtonForegroundColor = (Color)resources["TextSecondaryColor"];
        titleBar.ButtonHoverBackgroundColor = Color.FromArgb(30, 255, 255, 255);
        titleBar.ButtonHoverForegroundColor = primary;
        titleBar.ButtonPressedBackgroundColor = Color.FromArgb(50, 255, 255, 255);
        titleBar.ButtonPressedForegroundColor = primary;
    }

    private void OnNavigationSelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.IsSettingsSelected)
        {
            ContentFrame.Navigate(typeof(SettingsPage));
            return;
        }

        if (_syncingSelection)
        {
            return; // selection is being mirrored from a navigation that already happened
        }

        var tag = (args.SelectedItemContainer as NavigationViewItem)?.Tag as string;
        if (tag is not null && PageTypesByTag.TryGetValue(tag, out var pageType) && ContentFrame.CurrentSourcePageType != pageType)
        {
            ContentFrame.Navigate(pageType);
        }
    }

    // Route table: NavigationViewItem Tag → page. Tags are unchanged from before the 39.3 regrouping,
    // so tray commands and anything keyed on them keep working.
    private static readonly Dictionary<string, Type> PageTypesByTag = new()
    {
        ["Dashboard"] = typeof(DashboardPage),
        ["Optimisation"] = typeof(OptimisationPage),
        ["Rgb"] = typeof(RgbPage),
        ["Firmware"] = typeof(FirmwarePage),
        ["Devices"] = typeof(DeviceUtilitiesPage),
        ["History"] = typeof(HistoryPage),
        ["Diagnostics"] = typeof(DiagnosticsPage)
    };

    private bool _syncingSelection;

    /// <summary>Portrait Mode is a separate window, not a page — it's non-selectable
    /// (SelectsOnInvoked=False), so invoking it opens the window and leaves the highlight on the
    /// page actually being shown, instead of marking "Portrait Mode" as the current page.</summary>
    private void OnNavigationItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
    {
        if ((args.InvokedItemContainer as NavigationViewItem)?.Tag as string == "Portrait")
        {
            OpenPortraitWindow();
        }
    }

    /// <summary>Keeps the nav highlight honest when navigation didn't come from the nav itself —
    /// the tray menu's "Open Dashboard"/"RGB Control"/"Settings" previously navigated the frame but
    /// left the old item highlighted.</summary>
    private void OnContentFrameNavigated(object sender, Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
    {
        _syncingSelection = true;
        try
        {
            if (e.SourcePageType == typeof(SettingsPage))
            {
                RootNavigationView.SelectedItem = RootNavigationView.SettingsItem;
                return;
            }

            var tag = PageTypesByTag.FirstOrDefault(kv => kv.Value == e.SourcePageType).Key;
            var item = FindNavItem(RootNavigationView.MenuItems, tag) ?? FindNavItem(RootNavigationView.FooterMenuItems, tag);
            if (item is not null)
            {
                RootNavigationView.SelectedItem = item;
            }
        }
        finally
        {
            _syncingSelection = false;
        }
    }

    private static NavigationViewItem? FindNavItem(IList<object> items, string? tag)
    {
        if (tag is null)
        {
            return null;
        }

        foreach (var entry in items)
        {
            if (entry is not NavigationViewItem item)
            {
                continue;
            }

            if (item.Tag as string == tag)
            {
                return item;
            }

            if (FindNavItem(item.MenuItems, tag) is { } child)
            {
                return child;
            }
        }

        return null;
    }

    /// <summary>Title-bar health readout: worst of CPU/GPU temperature, as glyph + word + numbers.
    /// Uses the same thresholds Portrait Mode already shows, so the two never disagree.</summary>
    private void UpdateHealthIndicator(HardwareSnapshot snapshot)
    {
        var cpu = snapshot.Cpu.TemperatureCelsius;
        var gpu = snapshot.Gpu.TemperatureCelsius;
        var hasCpu = HasTemperature(cpu);
        var hasGpu = HasTemperature(gpu);
        if (!hasCpu && !hasGpu)
        {
            HealthIndicator.Visibility = Visibility.Collapsed; // no readings — say nothing rather than "Normal"
            return;
        }

        // A missing sensor must not vote on the verdict (it would read as a cool 0 °C), and its
        // slot in the detail line says "--" instead of a measured-looking "0°C".
        var worst = (ViewModels.PortraitSeverity)Math.Max(
            hasCpu ? (int)ViewModels.PortraitSeverityThresholds.ForTemp(cpu) : (int)ViewModels.PortraitSeverity.Normal,
            hasGpu ? (int)ViewModels.PortraitSeverityThresholds.ForTemp(gpu) : (int)ViewModels.PortraitSeverity.Normal);

        var (status, glyph, brushKey) = worst switch
        {
            ViewModels.PortraitSeverity.Critical => ("Hot", "", "StatusCriticalBrush"),
            ViewModels.PortraitSeverity.Warning => ("Warm", "", "StatusWarningBrush"),
            _ => ("Normal", "", "StatusNormalBrush")
        };

        // One sensor absent: say what is known instead of a flat "Normal" that implies both
        // readings arrived. Matches the Dashboard's SystemHealth wording.
        if (worst == ViewModels.PortraitSeverity.Normal && (!hasCpu || !hasGpu))
        {
            status = "Known normal";
        }

        var brush = (Brush)Microsoft.UI.Xaml.Application.Current.Resources[brushKey];
        HealthStatusText.Text = status;
        HealthStatusText.Foreground = brush;
        HealthGlyph.Glyph = glyph;
        HealthGlyph.Foreground = brush;
        HealthDetailText.Text = $"CPU {FormatTemperature(cpu)} · GPU {FormatTemperature(gpu)}";
        UpdateAuraTone(Math.Max(hasCpu ? cpu : 0, hasGpu ? gpu : 0));
        var cpuPhrase = hasCpu ? $"CPU {cpu:F0} degrees" : "CPU not reported";
        var gpuPhrase = hasGpu ? $"GPU {gpu:F0} degrees" : "GPU not reported";
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(HealthIndicator, $"System health {status}: {cpuPhrase}, {gpuPhrase}");
        HealthIndicator.Visibility = Visibility.Visible;
    }

    private static bool HasTemperature(double value) => double.IsFinite(value) && value > 0;

    private static string FormatTemperature(double value) => HasTemperature(value) ? $"{value:F0}°C" : "--";

    /// <summary>Retints the aura only on hysteresis-tracked tone changes (see ThermalToneTracker),
    /// never per poll. Colours: accent while cool, amber when warm, rose when hot.</summary>
    private void UpdateAuraTone(double worstTemp)
    {
        if (_aura is null)
        {
            return;
        }

        if (_auraTone.Update(worstTemp) is { } tone)
        {
            _aura.SetTone(Controls.ThermalToneTracker.GlowColorFor(tone));
        }
    }

    internal void OpenPortraitWindow()
    {
        _portraitWindow ??= new PortraitWindow();
        _portraitWindow.Activate();
    }

    internal void ShowAndActivate()
    {
        AppWindow.Show(); // hidden in the tray
        if (AppWindow.Presenter is Microsoft.UI.Windowing.OverlappedPresenter { State: Microsoft.UI.Windowing.OverlappedPresenterState.Minimized } presenter)
        {
            presenter.Restore();
        }

        Activate();
    }

    /// <summary>Toast click-through target: foregrounds the window and navigates to the page the
    /// toast deep-links (temperature alerts → dashboard, test notification → settings). A no-op
    /// navigation when already there keeps the existing nav highlight honest.</summary>
    internal void ShowAndNavigateTo(Type pageType)
    {
        ShowAndActivate();
        if (ContentFrame.CurrentSourcePageType != pageType)
        {
            ContentFrame.Navigate(pageType);
        }
    }

    private void OnWindowClosed(object sender, WindowEventArgs args)
    {
        var settings = App.Services.GetRequiredService<ISettingsService>();
        if (!_exitRequested && settings.Current.MinimiseToTrayOnClose)
        {
            args.Handled = true;
            AppWindow.Hide();
            return;
        }

        // Ordered shutdown. A recurring crash signature (RO_E_CLOSED / combase.dll, roughly weekly,
        // usually within ~30s of launch — i.e. shortly after open-then-close) matches this exactly:
        // OnSnapshotUpdatedForTray's DispatcherQueue.TryEnqueue callback, already queued from a
        // background poll moments before the user closed the window, running AFTER TrayIcon.Dispose()
        // below and touching the now-closed WinRT object. Stop everything that can enqueue new UI
        // work FIRST (unsubscribe + the _isClosing guard above), then dispose UI objects, then the
        // hardware session itself — not the reverse.
        _isClosing = true;
        var hardwareMonitor = App.Services.GetRequiredService<IHardwareMonitorService>();
        hardwareMonitor.SnapshotUpdated -= OnSnapshotUpdatedForTray;

        // TemperatureAlertService and IGameProfileService each subscribe to a long-lived singleton's
        // event or run their own background Timer, and previously were never disposed at all.
        ((App)Microsoft.UI.Xaml.Application.Current).StopBackgroundServices();

        _portraitWindow?.ForceClose();

        // H.NotifyIcon's TaskbarIcon owns a hidden native window for the tray icon that
        // Application.Exit() doesn't know about — without disposing it explicitly here, the
        // process stays alive (and the icon lingers in the tray) even after every XAML window closes.
        TrayIcon.Dispose();

        hardwareMonitor.Dispose();
        try
        {
            Microsoft.Windows.AppNotifications.AppNotificationManager.Default.Unregister();
        }
        catch
        {
            // Never registered; nothing may stop the exit below.
        }

        Microsoft.UI.Xaml.Application.Current.Exit();
    }

    private async Task RunOptimisationAsync()
    {
        var optimisation = App.Services.GetRequiredService<IOptimisationService>();
        var tasks = optimisation.GetAvailableTasks();
        if (tasks.Count > 0)
        {
            await optimisation.RunAsync(tasks[0].Id, createRestorePoint: false);
        }
    }
}

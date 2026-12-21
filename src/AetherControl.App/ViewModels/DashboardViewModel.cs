using System.Collections.ObjectModel;
using AetherControl.Core.Collections;
using AetherControl.Core.Enums;
using AetherControl.Core.Events;
using AetherControl.Core.Interfaces;
using AetherControl.Core.Models;
using AetherControl.Core.Timing;
using AetherControl.Services.Processes;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Dispatching;

namespace AetherControl.App.ViewModels;

public sealed partial class DashboardViewModel : ObservableObject, IDisposable
{
    private static readonly TimeSpan ProcessRankingInterval = TimeSpan.FromSeconds(2);
    // Top processes barely move on a quiet machine — a full Process.GetProcesses() sweep every 2s
    // while the dashboard sits unattended is pure background cost. Eases to 10s once CPU and GPU
    // have both been under the busy threshold for the sustained stretch (same IdleDetector the
    // hardware monitor's idle cadence uses), back to 2s on the first busy sample.
    private static readonly TimeSpan IdleProcessRankingInterval = TimeSpan.FromSeconds(10);
    private readonly IdleDetector _processRankingIdleDetector = new();
    private DateTimeOffset _lastProcessRankingRunUtc = DateTimeOffset.MinValue;
    // Matches Portrait Mode's own sparkline window — a minute of history at the default 1s poll.
    private const int TrendHistoryCapacity = 60;

    // How long a fired alert stays visible in the hero. Beyond this it's history, not a current
    // warning — matches the spirit of the motherboard-stale threshold (3 s) at a human timescale.
    private static readonly TimeSpan RecentAlertWindow = TimeSpan.FromMinutes(15);

    private readonly IHardwareMonitorService _hardwareMonitor;
    private readonly ProcessRankerService _processRanker;
    private readonly AetherControl.Core.Alerts.AlertLog _alertLog;
    private readonly DispatcherQueue _dispatcherQueue;
    private readonly Timer _processRankingTimer;
    private readonly PortraitHistory _cpuUsageHistory = new(TrendHistoryCapacity);
    private readonly PortraitHistory _gpuUsageHistory = new(TrendHistoryCapacity);

    [ObservableProperty] private string cpuName = "—";
    [ObservableProperty] private double cpuTemperature;
    [ObservableProperty] private double cpuPackagePower;
    [ObservableProperty] private double cpuUtilisation;
    [ObservableProperty] private double cpuClockSpeed;
    [ObservableProperty] private double cpuVoltage;
    // Reassigned wholesale each poll like the scalar properties above, not merged like the
    // ObservableCollections below — safe here because PortraitSparkline is one long-lived control
    // instance bound directly (Mode=OneWay), not an ItemsControl generating a container per item, so
    // there's no container-recreation cost to a fresh IReadOnlyList<double> reference every second.
    [ObservableProperty] private IReadOnlyList<double> cpuUsageHistory = [];

    [ObservableProperty] private string gpuName = "—";
    [ObservableProperty] private double gpuTemperature;
    [ObservableProperty] private double gpuHotspotTemperature;
    [ObservableProperty] private double gpuUtilisation;
    [ObservableProperty] private double gpuPowerDraw;
    [ObservableProperty] private double gpuVramUsedMb;
    [ObservableProperty] private double gpuFanSpeedPercent;
    [ObservableProperty] private IReadOnlyList<double> gpuUsageHistory = [];

    [ObservableProperty] private double ramUsedGb;
    [ObservableProperty] private double ramAvailableGb;
    [ObservableProperty] private double ramUtilisationPercent;
    [ObservableProperty] private double ramSpeedMhz;

    [ObservableProperty] private double networkUploadMbps;
    [ObservableProperty] private double networkDownloadMbps;
    [ObservableProperty] private double networkLatencyMs;
    [ObservableProperty] private string networkExternalIp = "—";
    // Tells the card why the address is missing when the opt-in lookup is off, instead of
    // showing a dash with a click hint that does nothing.
    [ObservableProperty] private string externalIpHint = "Off in Settings";

    /// <summary>The public IP is masked until clicked: it identified the user's connection in a
    /// shared screenshot of the Overview. Resets per page visit, never persisted.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NetworkExternalIpDisplay))]
    private bool isExternalIpRevealed;

    public string NetworkExternalIpDisplay =>
        IsExternalIpRevealed || NetworkExternalIp == "—" ? NetworkExternalIp : "•••.•••.•••.•••";

    partial void OnNetworkExternalIpChanged(string value) => OnPropertyChanged(nameof(NetworkExternalIpDisplay));

    [ObservableProperty] private string motherboardModel = "—";

    // Empty while live. Same rule as Portrait Mode's FANS header: poisoned Super I/O reads are
    // replaced by last-known-good values, which must not be presented as current readings.
    [ObservableProperty] private string motherboardStaleText = string.Empty;

    // Latest alert fired this session (temperature threshold crossed, or a test notification),
    // only while it's still within RecentAlertWindow — empty otherwise. Detail is the full toast
    // sentence, kept for a tooltip.
    [ObservableProperty] private string recentAlertText = string.Empty;
    [ObservableProperty] private string recentAlertDetail = string.Empty;
    partial void OnRecentAlertTextChanged(string value) => OnPropertyChanged(nameof(HasRecentAlert));
    public bool HasRecentAlert => RecentAlertText.Length > 0;

    // Overview hero verdict — see SystemHealth for exactly what it does and doesn't claim.
    [ObservableProperty] private AetherControl.Core.Health.HealthLevel healthLevel = AetherControl.Core.Health.HealthLevel.Unknown;
    [ObservableProperty] private string healthTitle = "Waiting for sensors";
    [ObservableProperty] private string healthDetail = string.Empty;
    private static readonly TimeSpan MotherboardStaleThreshold = TimeSpan.FromSeconds(3);

    // Each device/sensor/process gets a long-lived view model, created once per stable identity and
    // updated in place forever after (LiveCollectionSync.Sync issues Add only for a new key and
    // Remove only once a key's been absent for several consecutive polls — never Replace for an
    // existing one). This replaced an earlier ObservableCollectionMergeExtensions.MergeFrom approach
    // that compared whole immutable snapshot records for equality: any single naturally-volatile
    // field (temperature, a voltage's ripple, CPU% jitter) made two otherwise-identical readings
    // compare unequal, which degenerated into repeatedly recreating the bound MetricCard/NumberTween
    // for a device under continuous real activity (confirmed via a live UI-layer trace — see
    // ROADMAP.md Phase 32). A view model raising PropertyChanged only for the specific field that
    // actually changed doesn't have this failure mode at all.
    private readonly LiveCollectionSync<StorageDriveViewModel, StorageDriveInfo, string> _drivesSync =
        new(snapshotKey: d => d.DeviceId, viewModelKey: vm => vm.DeviceId, create: s => new StorageDriveViewModel(s), apply: (vm, s) => vm.Apply(s));

    private readonly LiveCollectionSync<NamedSensorValueViewModel, NamedSensorValue, string> _voltagesSync =
        new(snapshotKey: v => v.Name, viewModelKey: vm => vm.Name, create: s => new NamedSensorValueViewModel(s), apply: (vm, s) => vm.Apply(s));

    private readonly LiveCollectionSync<NamedSensorValueViewModel, NamedSensorValue, string> _fanSpeedsSync =
        new(snapshotKey: v => v.Name, viewModelKey: vm => vm.Name, create: s => new NamedSensorValueViewModel(s), apply: (vm, s) => vm.Apply(s));

    private readonly LiveCollectionSync<NamedSensorValueViewModel, NamedSensorValue, string> _vrmTemperaturesSync =
        new(snapshotKey: v => v.Name, viewModelKey: vm => vm.Name, create: s => new NamedSensorValueViewModel(s), apply: (vm, s) => vm.Apply(s));

    private readonly LiveCollectionSync<ProcessUsageViewModel, ProcessUsageInfo, int> _topProcessesSync =
        new(snapshotKey: p => p.Pid, viewModelKey: vm => vm.Pid, create: s => new ProcessUsageViewModel(s), apply: (vm, s) => vm.Apply(s),
            maxMissedSyncs: 1); // ranked top-N: a process that dropped out of the top 5 leaves now

    // Same ranking, GPU side — ProcessRankerService.GetTopByGpu was ported alongside the CPU
    // ranking but only Portrait Mode ever displayed it; the dashboard answered "what's using my
    // CPU" with no equivalent for the GPU a game is actually loading.
    private readonly LiveCollectionSync<ProcessUsageViewModel, ProcessUsageInfo, int> _topGpuProcessesSync =
        new(snapshotKey: p => p.Pid, viewModelKey: vm => vm.Pid, create: s => new ProcessUsageViewModel(s), apply: (vm, s) => vm.Apply(s),
            maxMissedSyncs: 1); // ranked top-N: a process that dropped out of the top 5 leaves now

    // Copy for the GPU list's empty card. "Nothing using meaningful GPU right now." is only true when
    // the driver actually exposes the "GPU Engine" counter category: without it GetTopByGpu always
    // returns an empty list, and the old fixed sentence claimed a measured idle GPU that was never
    // measured.
    // Starts neutral because the availability check needs the first ranking tick; the timer is due
    // immediately, so this shows for at most the first frame rather than stating a guess.
    private string _gpuProcessesEmptyText = "Checking GPU usage…";
    public string GpuProcessesEmptyText
    {
        get => _gpuProcessesEmptyText;
        set => SetProperty(ref _gpuProcessesEmptyText, value);
    }

    public ObservableCollection<StorageDriveViewModel> Drives => _drivesSync.Items;
    public ObservableCollection<NamedSensorValueViewModel> MotherboardVoltages => _voltagesSync.Items;
    public ObservableCollection<NamedSensorValueViewModel> MotherboardFanSpeeds => _fanSpeedsSync.Items;
    public ObservableCollection<NamedSensorValueViewModel> MotherboardVrmTemperatures => _vrmTemperaturesSync.Items;
    public ObservableCollection<ProcessUsageViewModel> TopProcessesByCpu => _topProcessesSync.Items;
    public ObservableCollection<ProcessUsageViewModel> TopProcessesByGpu => _topGpuProcessesSync.Items;

    // Not every CPU's own sensor set exposes a real core-voltage measurement (confirmed via a real
    // sensor dump: this AMD Ryzen 7 9800X3D only reports "VID" from the CPU side — the VRM's
    // target, not a measurement). HardwareMonitorService.Poll falls back to the motherboard Super
    // I/O chip's own Vcore reading when that happens (same physical rail, different sensor group);
    // this stays 0 — hiding the card rather than showing "0.00V" — only when neither source has a
    // real reading at all.
    public bool HasCpuVoltage => double.IsFinite(CpuVoltage) && CpuVoltage > 0;

    partial void OnCpuVoltageChanged(double value) => OnPropertyChanged(nameof(HasCpuVoltage));

    // Vendor logo badges (hero + CPU/GPU/Motherboard section headers). Detected from the names
    // above via Core HardwareBrands — pure string matching, tested there; empty string means
    // "unknown brand, show nothing" (BrandLogo collapses) rather than a guessed vendor.
    public string CpuBrandLogo => HardwareBrands.DetectCpu(CpuName)?.LogoUri ?? string.Empty;

    public string GpuBrandLogo => HardwareBrands.DetectGpu(GpuName)?.LogoUri ?? string.Empty;

    public string BoardBrandLogo => HardwareBrands.DetectMotherboard(MotherboardModel)?.LogoUri ?? string.Empty;

    /// <summary>Distinct logos across CPU/GPU/board for the hero badge strip (AMD CPU + Radeon GPU
    /// show once each, not twice).</summary>
    public IReadOnlyList<string> HeroBrandLogos
    {
        get
        {
            var logos = new List<string>();
            foreach (var logo in new[] { CpuBrandLogo, GpuBrandLogo, BoardBrandLogo })
            {
                if (logo.Length > 0 && !logos.Contains(logo))
                {
                    logos.Add(logo);
                }
            }

            return logos;
        }
    }

    partial void OnCpuNameChanged(string value)
    {
        OnPropertyChanged(nameof(CpuBrandLogo));
        OnPropertyChanged(nameof(HeroBrandLogos));
    }

    partial void OnGpuNameChanged(string value)
    {
        OnPropertyChanged(nameof(GpuBrandLogo));
        OnPropertyChanged(nameof(HeroBrandLogos));
    }

    partial void OnMotherboardModelChanged(string value)
    {
        OnPropertyChanged(nameof(BoardBrandLogo));
        OnPropertyChanged(nameof(HeroBrandLogos));
    }

    // Names the program sharing the sensor chip, so the fix ("close HWiNFO") is obvious.
    private static string DescribeContenders()
    {
        var running = AetherControl.Services.Hardware.SensorContenders.Running();
        return running.Count == 0
            ? "Another program is reading the sensor chip; see Diagnostics."
            : $"Also reading the sensor chip: {string.Join(", ", running)}. Close it for clean readings.";
    }

    public DashboardViewModel(IHardwareMonitorService hardwareMonitor, ProcessRankerService processRanker,
        AetherControl.Core.Alerts.AlertLog alertLog)
    {
        _hardwareMonitor = hardwareMonitor;
        _processRanker = processRanker;
        _alertLog = alertLog;
        _dispatcherQueue = DispatcherQueue.GetForCurrentThread();
        _hardwareMonitor.SnapshotUpdated += OnSnapshotUpdated;

        if (_hardwareMonitor.LatestSnapshot is { } snapshot)
        {
            Apply(snapshot);
        }

        // Its own slower-cadence timer rather than piggybacking on the per-second hardware poll —
        // Process.GetProcesses() over the full process list is real work, and running it on every
        // hardware tick would compete with the smooth per-second dashboard refresh this app has
        // already spent a lot of effort getting right.
        _processRankingTimer = new Timer(_ => RefreshTopProcesses(), null, TimeSpan.Zero, ProcessRankingInterval);
    }

    private void RefreshTopProcesses()
    {
        var now = DateTimeOffset.UtcNow;
        var interval = _processRankingIdleDetector.IsIdle(now, CpuUtilisation, GpuUtilisation)
            ? IdleProcessRankingInterval
            : ProcessRankingInterval;
        if (now - _lastProcessRankingRunUtc < interval)
        {
            return; // still inside the (possibly eased) interval for the current cadence
        }

        _lastProcessRankingRunUtc = now;
        var topByCpu = _processRanker.GetTopByCpu(5);
        var topByGpu = _processRanker.GetTopByGpu(5);
        // Same rule as the missing-sensor work: an absent source is not a zero reading. Some drivers
        // have no "GPU Engine" category at all, so the empty list there means "never measured", not
        // "GPU idle" — say so instead of reusing the idle sentence.
        var gpuEmptyText = _processRanker.IsGpuEngineCounterAvailable
            ? "Nothing using meaningful GPU right now."
            : "GPU usage counters are not available on this system.";
        _dispatcherQueue.TryEnqueue(() =>
        {
            _topProcessesSync.Sync(topByCpu);
            _topGpuProcessesSync.Sync(topByGpu);
            GpuProcessesEmptyText = gpuEmptyText;
        });
    }

    private void OnSnapshotUpdated(object? sender, SensorsUpdatedEventArgs e)
    {
        _dispatcherQueue.TryEnqueue(() => Apply(e.Snapshot));
    }

    // Missing sensors are stored as 0 by contract for most metrics. The dashboard maps those to NaN
    // so MetricCard/RadialGauge state "--" instead of a fabricated 0 — the same rule Portrait Mode
    // follows. Load now carries a quality flag and goes through MetricReadings instead, so a real
    // 0% stays a reading while a missing load sensor becomes NaN.
    private static double PositiveOrMissing(double value) => value > 0 ? value : double.NaN;

    // PortraitSparkline does not understand NaN. Leaving the old points untouched is truthful;
    // appending a fabricated 0 would draw a load dip that never happened.
    private static void AddLoadHistory(PortraitHistory history, MetricKind metric, double value, MetricQuality quality)
    {
        if (MetricReadings.ValueOrNull(metric, value, quality) is { } reading)
        {
            history.Add(reading);
        }
    }

    private void Apply(HardwareSnapshot snapshot)
    {
        CpuName = snapshot.Cpu.Name;
        CpuTemperature = PositiveOrMissing(snapshot.Cpu.TemperatureCelsius);
        CpuPackagePower = PositiveOrMissing(snapshot.Cpu.PackagePowerWatts);
        CpuUtilisation = MetricReadings.ValueOrNaN(MetricKind.CpuUtilisation, snapshot.Cpu.UtilisationPercent, snapshot.Cpu.UtilisationQuality);
        CpuClockSpeed = PositiveOrMissing(snapshot.Cpu.ClockSpeedMhz);
        CpuVoltage = PositiveOrMissing(snapshot.Cpu.CoreVoltage);
        AddLoadHistory(_cpuUsageHistory, MetricKind.CpuUtilisation, snapshot.Cpu.UtilisationPercent, snapshot.Cpu.UtilisationQuality);
        CpuUsageHistory = _cpuUsageHistory.Snapshot();

        GpuName = snapshot.Gpu.Name;
        GpuTemperature = PositiveOrMissing(snapshot.Gpu.TemperatureCelsius);
        GpuHotspotTemperature = PositiveOrMissing(snapshot.Gpu.HotspotTemperatureCelsius);
        GpuUtilisation = MetricReadings.ValueOrNaN(MetricKind.GpuUtilisation, snapshot.Gpu.UtilisationPercent, snapshot.Gpu.UtilisationQuality);
        GpuPowerDraw = PositiveOrMissing(snapshot.Gpu.PowerDrawWatts);
        GpuVramUsedMb = snapshot.Gpu.VramTotalMb > 0 ? snapshot.Gpu.VramUsedMb : double.NaN;
        GpuFanSpeedPercent = snapshot.Gpu.FanSpeedPercent;
        AddLoadHistory(_gpuUsageHistory, MetricKind.GpuUtilisation, snapshot.Gpu.UtilisationPercent, snapshot.Gpu.UtilisationQuality);
        GpuUsageHistory = _gpuUsageHistory.Snapshot();

        var memory = snapshot.Memory;
        var hasMemory = memory.TotalBytes > 0;
        RamUsedGb = hasMemory ? memory.UsedBytes / 1024 / 1024 / 1024 : double.NaN;
        RamAvailableGb = hasMemory ? memory.AvailableBytes / 1024 / 1024 / 1024 : double.NaN;
        RamUtilisationPercent = hasMemory ? memory.UtilisationPercent : double.NaN;
        RamSpeedMhz = PositiveOrMissing(memory.SpeedMhz);

        NetworkUploadMbps = snapshot.Network.UploadKbps / 1000;
        NetworkDownloadMbps = snapshot.Network.DownloadKbps / 1000;
        NetworkLatencyMs = PositiveOrMissing(snapshot.Network.LatencyMs);
        NetworkExternalIp = string.IsNullOrEmpty(snapshot.Network.ExternalIpAddress) ? "—" : snapshot.Network.ExternalIpAddress;
        ExternalIpHint = snapshot.Network.ExternalIpLookupEnabled ? "Click to show / hide" : "Off in Settings";

        _drivesSync.Sync(snapshot.Drives);
        MotherboardModel = snapshot.Motherboard.Model;
        MotherboardStaleText = snapshot.MotherboardAge > MotherboardStaleThreshold
            ? $"Stale — last valid sensor read {snapshot.MotherboardAge.TotalSeconds:F0}s ago. {DescribeContenders()}"
            : string.Empty;
        var health = AetherControl.Core.Health.SystemHealth.Evaluate(
            CpuTemperature, GpuTemperature, RamUtilisationPercent, MotherboardStaleText.Length > 0);
        HealthLevel = health.Level;
        HealthTitle = health.Title;
        HealthDetail = health.Detail;

        // Age-gated in Core (AlertLog.Recent) so an alert silently ages out of the hero rather
        // than needing a dismissal interaction.
        var recent = _alertLog.Recent(RecentAlertWindow, DateTimeOffset.UtcNow);
        RecentAlertText = recent.Count == 0
            ? string.Empty
            : $"{recent[0].Utc.ToLocalTime():HH:mm} · {recent[0].Title}";
        RecentAlertDetail = recent.Count == 0 ? string.Empty : recent[0].Message;

        _voltagesSync.Sync(snapshot.Motherboard.Voltages);
        _fanSpeedsSync.Sync(snapshot.Motherboard.FanSpeeds);
        _vrmTemperaturesSync.Sync(snapshot.Motherboard.VrmTemperatures);
    }

    public void Dispose()
    {
        _hardwareMonitor.SnapshotUpdated -= OnSnapshotUpdated;
        _processRankingTimer.Dispose();
    }
}

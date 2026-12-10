using System.Collections.ObjectModel;
using AetherControl.Core.Collections;
using AetherControl.Core.Enums;
using AetherControl.Core.Events;
using AetherControl.Core.Interfaces;
using AetherControl.Core.Models;
using AetherControl.Services.Hardware;
using AetherControl.Services.Processes;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Dispatching;

namespace AetherControl.App.ViewModels;

/// <summary>
/// Backs Portrait Mode's real layout (ported from Portrait Stats' own <c>MainWindow</c>) with
/// Aether Control's existing hardware/process/FPS services. Deliberately a separate ViewModel
/// from <see cref="DashboardViewModel"/> rather than a reuse — Portrait Mode's shape (history
/// buffers for sparklines, per-metric severity, vendor badges, a clock) doesn't overlap enough
/// with the dashboard's own card-grid shape to share one class cleanly.
/// </summary>
public sealed partial class PortraitViewModel : ObservableObject, IDisposable
{
    private const int HistoryCapacity = 60;
    private static readonly TimeSpan TickerInterval = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan ProcessRankingInterval = TimeSpan.FromSeconds(2);

    private readonly IHardwareMonitorService _hardwareMonitor;
    private readonly ProcessRankerService _processRanker;
    private readonly IFpsSource _fpsSource;
    private readonly FanLabelStore _fanLabelStore;
    private readonly DispatcherQueue _dispatcherQueue;
    private readonly Timer _tickerTimer;
    private readonly Timer _processRankingTimer;
    private readonly PortraitHistory _cpuHistory = new(HistoryCapacity);
    private readonly PortraitHistory _gpuHistory = new(HistoryCapacity);

    [ObservableProperty] private string currentTimeText = "--:--";
    [ObservableProperty] private string currentDateText = "—";

    [ObservableProperty] private string cpuName = "—";
    [ObservableProperty] private PortraitVendor cpuVendor;
    [ObservableProperty] private string cpuUsageText = "--";
    [ObservableProperty] private double cpuUsagePercent;
    [ObservableProperty] private IReadOnlyList<double> cpuUsageHistory = [];
    [ObservableProperty] private string cpuTempText = "--";
    [ObservableProperty] private PortraitSeverity cpuTempSeverity;
    [ObservableProperty] private string cpuClockText = "--";
    [ObservableProperty] private string cpuPowerText = "--";

    [ObservableProperty] private string gpuName = "—";
    [ObservableProperty] private PortraitVendor gpuVendor;
    [ObservableProperty] private string gpuUsageText = "--";
    [ObservableProperty] private double gpuUsagePercent;
    [ObservableProperty] private IReadOnlyList<double> gpuUsageHistory = [];
    [ObservableProperty] private string gpuTempText = "--";
    [ObservableProperty] private PortraitSeverity gpuTempSeverity;
    [ObservableProperty] private string gpuHotspotText = "--";
    [ObservableProperty] private PortraitSeverity gpuHotspotSeverity;
    [ObservableProperty] private string gpuFanText = "--";
    [ObservableProperty] private string gpuWattageText = "--";
    [ObservableProperty] private string gpuCoreClockText = "--";
    [ObservableProperty] private string gpuMemClockText = "--";
    [ObservableProperty] private string vramUsedText = "--";
    [ObservableProperty] private double vramPercent;

    [ObservableProperty] private string ramUsedText = "--";
    [ObservableProperty] private double ramPercent;
    [ObservableProperty] private PortraitSeverity ramSeverity;

    [ObservableProperty] private string driveTempText = "--";
    [ObservableProperty] private PortraitSeverity driveTempSeverity;

    [ObservableProperty] private string fpsText = "--";

    // Network row (Phase 47): upload/download/latency straight from the same snapshot the
    // dashboard's Network cards read — no extra polling. "--" until the first sample lands.
    [ObservableProperty] private string netUploadText = "--";
    [ObservableProperty] private string netDownloadText = "--";
    [ObservableProperty] private string netLatencyText = "--";

    // Empty while live. Poisoned Super I/O reads are silently replaced by last-known-good values,
    // so without this the fan list can show numbers tens of seconds old as though they were current.
    [ObservableProperty] private string fansStaleText = string.Empty;
    private static readonly TimeSpan StaleThreshold = TimeSpan.FromSeconds(3);

    // Long-lived rows, updated in place. Plain MergeFrom replaced the whole record whenever the
    // rounded RPM changed, and a Replace tears down the bound TextBox — so a rename typed while a
    // fan was ramping lost its edit. LiveCollectionSync keeps the same row instance and raises
    // PropertyChanged only for the field that actually changed.
    private readonly LiveCollectionSync<PortraitFanRow, PortraitFanSnapshot, string> _fansSync =
        new(snapshotKey: f => f.FanId, viewModelKey: f => f.FanId,
            create: f => new PortraitFanRow(f.FanId, f.DisplayName, f.RpmText),
            apply: (row, f) =>
            {
                row.DisplayName = f.DisplayName;
                row.RpmText = f.RpmText;
            },
            maxMissedSyncs: 1); // a header that read 0 RPM (unpopulated) leaves now

    public ObservableCollection<PortraitFanRow> Fans => _fansSync.Items;

    // Long-lived per-process view models (see StorageDriveViewModel's doc comment for why) — a
    // process that stays in the ranking across polls has a CpuPercent/GpuPercent that legitimately
    // jitters by fractions of a percent almost every poll, which made plain-record MergeFrom
    // recreate its row every time.
    private readonly LiveCollectionSync<ProcessUsageViewModel, ProcessUsageInfo, int> _topCpuProcessesSync =
        new(snapshotKey: p => p.Pid, viewModelKey: vm => vm.Pid, create: s => new ProcessUsageViewModel(s), apply: (vm, s) => vm.Apply(s),
            maxMissedSyncs: 1); // ranked top-N: a process that dropped out of the top 5 leaves now

    private readonly LiveCollectionSync<ProcessUsageViewModel, ProcessUsageInfo, int> _topGpuProcessesSync =
        new(snapshotKey: p => p.Pid, viewModelKey: vm => vm.Pid, create: s => new ProcessUsageViewModel(s), apply: (vm, s) => vm.Apply(s),
            maxMissedSyncs: 1); // ranked top-N: a process that dropped out of the top 5 leaves now

    public ObservableCollection<ProcessUsageViewModel> TopCpuProcesses => _topCpuProcessesSync.Items;
    public ObservableCollection<ProcessUsageViewModel> TopGpuProcesses => _topGpuProcessesSync.Items;

    public PortraitViewModel(
        IHardwareMonitorService hardwareMonitor,
        ProcessRankerService processRanker,
        IFpsSource fpsSource,
        FanLabelStore fanLabelStore)
    {
        _hardwareMonitor = hardwareMonitor;
        _processRanker = processRanker;
        _fpsSource = fpsSource;
        _fanLabelStore = fanLabelStore;
        _dispatcherQueue = DispatcherQueue.GetForCurrentThread();

        _hardwareMonitor.SnapshotUpdated += OnSnapshotUpdated;
        if (_hardwareMonitor.LatestSnapshot is { } snapshot)
        {
            Apply(snapshot);
        }

        _tickerTimer = new Timer(_ => Tick(), null, TimeSpan.Zero, TickerInterval);
        _processRankingTimer = new Timer(_ => RefreshTopProcesses(), null, TimeSpan.Zero, ProcessRankingInterval);
    }

    public void RenameFan(string fanId, string newLabel)
    {
        _fanLabelStore.SetLabel(fanId, newLabel);
        // Reflect the save immediately so the row does not show the old name until the next poll.
        foreach (var row in Fans)
        {
            if (row.FanId == fanId)
            {
                row.DisplayName = _fanLabelStore.GetLabel(fanId, fanId);
            }
        }
    }

    private void OnSnapshotUpdated(object? sender, SensorsUpdatedEventArgs e) =>
        _dispatcherQueue.TryEnqueue(() => Apply(e.Snapshot));

    private void Apply(HardwareSnapshot snapshot)
    {
        var cpu = snapshot.Cpu;
        CpuName = cpu.Name;
        CpuVendor = PortraitVendorDetector.FromName(cpu.Name);
        var cpuLoad = MetricReadings.ValueOrNull(MetricKind.CpuUtilisation, cpu.UtilisationPercent, cpu.UtilisationQuality);
        CpuUsagePercent = cpuLoad ?? double.NaN;
        CpuUsageText = cpuLoad is { } cpuLoadValue ? $"{cpuLoadValue:F0}%" : "--";
        if (cpuLoad is { } cpuHistoryValue)
        {
            _cpuHistory.Add(cpuHistoryValue);
        }

        CpuUsageHistory = _cpuHistory.Snapshot();
        CpuTempText = FormatTemperature(cpu.TemperatureCelsius);
        CpuTempSeverity = PortraitSeverityThresholds.ForTemp(cpu.TemperatureCelsius);
        CpuClockText = FormatClock(cpu.ClockSpeedMhz);
        CpuPowerText = FormatPower(cpu.PackagePowerWatts);

        var gpu = snapshot.Gpu;
        GpuName = gpu.Name;
        GpuVendor = PortraitVendorDetector.FromName(gpu.Name);
        var gpuLoad = MetricReadings.ValueOrNull(MetricKind.GpuUtilisation, gpu.UtilisationPercent, gpu.UtilisationQuality);
        GpuUsagePercent = gpuLoad ?? double.NaN;
        GpuUsageText = gpuLoad is { } gpuLoadValue ? $"{gpuLoadValue:F0}%" : "--";
        if (gpuLoad is { } gpuHistoryValue)
        {
            _gpuHistory.Add(gpuHistoryValue);
        }

        GpuUsageHistory = _gpuHistory.Snapshot();
        GpuTempText = FormatTemperature(gpu.TemperatureCelsius);
        GpuTempSeverity = PortraitSeverityThresholds.ForTemp(gpu.TemperatureCelsius);
        GpuHotspotText = FormatTemperature(gpu.HotspotTemperatureCelsius);
        GpuHotspotSeverity = PortraitSeverityThresholds.ForTemp(gpu.HotspotTemperatureCelsius);
        // Fan percent stays as measured: 0% is a real zero-RPM state, not a missing sensor.
        GpuFanText = $"{gpu.FanSpeedPercent:F0}%";
        GpuWattageText = FormatPower(gpu.PowerDrawWatts);
        GpuCoreClockText = FormatClock(gpu.CoreClockMhz);
        GpuMemClockText = FormatClock(gpu.MemoryClockMhz);
        VramUsedText = gpu.VramTotalMb > 0 ? $"{gpu.VramUsedMb / 1024:F1} GB" : "--";
        VramPercent = gpu.VramTotalMb > 0 ? gpu.VramUsedMb / gpu.VramTotalMb * 100.0 : double.NaN;

        var memory = snapshot.Memory;
        RamUsedText = memory.TotalBytes > 0 ? $"{memory.UsedBytes / 1024 / 1024 / 1024:F1} GB" : "--";
        // No total means no real percentage — NaN leaves the bar empty instead of drawing 0%.
        RamPercent = memory.TotalBytes > 0 ? memory.UtilisationPercent : double.NaN;
        RamSeverity = memory.TotalBytes > 0
            ? PortraitSeverityThresholds.ForPercent(memory.UtilisationPercent)
            : PortraitSeverity.Normal;

        var primaryDrive = snapshot.Drives.FirstOrDefault();
        if (primaryDrive is not null)
        {
            // A drive with no SMART temperature sensor reports 0 °C by contract
            // (TemperatureQuality.Unsupported). Painting that as "0°C" was the same
            // confidently-wrong pattern as the old VID voltage — "--" says the reading does not exist.
            DriveTempText = primaryDrive.TemperatureQuality == MetricQuality.Unsupported
                ? "--"
                : FormatTemperature(primaryDrive.TemperatureCelsius);
            DriveTempSeverity = primaryDrive.TemperatureQuality is MetricQuality.Good or MetricQuality.Stale
                ? PortraitSeverityThresholds.ForTemp(primaryDrive.TemperatureCelsius, warn: 50, critical: 60)
                : PortraitSeverity.Normal;
        }

        var network = snapshot.Network;
        // Throughput 0 is a real idle reading. Only latency uses "--" for a failed probe.
        NetUploadText = $"{network.UploadKbps / 1000:F1} Mbps";
        NetDownloadText = $"{network.DownloadKbps / 1000:F1} Mbps";
        // Latency 0 means the probe didn't get a reply (see NetworkMonitorService.MeasureLatency)
        // — showing "0 ms" would read as a perfect ping rather than a failed one.
        NetLatencyText = network.LatencyMs > 0 ? $"{network.LatencyMs:F0} ms" : "--";

        // A 0 RPM header is almost always an unpopulated fan header on this board, not a real fan
        // that stopped — Dashboard still shows every header raw (that page's job is "show the board
        // exactly as it reports"), but Portrait Mode is meant to be a compact, glanceable panel, and
        // 3-4 permanently-dead rows out of 7 just eat space for nothing. A real fan idling at
        // genuinely 0 RPM (a zero-RPM BIOS curve) will also disappear here while it's at 0 — an
        // accepted tradeoff for a smaller, real-signal-only list.
        var fanRows = snapshot.Motherboard.FanSpeeds
            .Where(f => f.Value > 0)
            .Select(f => new PortraitFanSnapshot(f.Name, _fanLabelStore.GetLabel(f.Name, f.Name), $"{f.Value:F0} RPM"))
            .ToList();
        _fansSync.Sync(fanRows);
        FansStaleText = snapshot.MotherboardAge > StaleThreshold
            ? $"STALE · {snapshot.MotherboardAge.TotalSeconds:F0}s old"
            : string.Empty;
    }

    private void Tick()
    {
        var now = DateTime.Now;
        _fpsSource.Refresh();
        var fps = _fpsSource.CurrentFps;

        _dispatcherQueue.TryEnqueue(() =>
        {
            CurrentTimeText = now.ToString("HH:mm:ss");
            CurrentDateText = now.ToString("dddd, d MMMM");
            FpsText = fps is { } value ? $"{value:F0}" : "--";
        });
    }

    private void RefreshTopProcesses()
    {
        var byCpu = _processRanker.GetTopByCpu(5);
        var byGpu = _processRanker.GetTopByGpu(5);
        _dispatcherQueue.TryEnqueue(() =>
        {
            _topCpuProcessesSync.Sync(byCpu);
            _topGpuProcessesSync.Sync(byGpu);
        });
    }

    // Missing sensors map to 0 by contract. Painting "0°C" / "0 W" / "0 MHz" makes an absent sensor
    // look like a real reading, so the glanceable panel states "--" instead — the same rule the
    // drive tile already followed for a missing SMART sensor.
    private static string FormatTemperature(double celsius) => celsius > 0 ? $"{celsius:F0}°C" : "--";
    private static string FormatPower(double watts) => watts > 0 ? $"{watts:F0} W" : "--";
    private static string FormatClock(double megahertz) => megahertz > 0 ? $"{megahertz:F0} MHz" : "--";

    public void Dispose()
    {
        _hardwareMonitor.SnapshotUpdated -= OnSnapshotUpdated;
        _tickerTimer.Dispose();
        _processRankingTimer.Dispose();
        // _fpsSource is a shared DI singleton, not owned here — disposing it would break every
        // other consumer of the same instance for the rest of the app's lifetime.
    }
}

/// <summary>A fan RPM readout paired with its (possibly user-renamed) display label. Long-lived and
/// mutable on purpose: <see cref="LiveCollectionSync{TViewModel,TSnapshot,TKey}"/> updates these in
/// place, so a rename typed into the row's TextBox is not wiped when the fan's RPM changes.
/// <c>FanId</c> is the stable sensor name used as the <see cref="FanLabelStore"/> key — renaming
/// never touches it, only <see cref="DisplayName"/>.</summary>
public sealed partial class PortraitFanRow : ObservableObject
{
    public string FanId { get; }

    [ObservableProperty] private string displayName;
    [ObservableProperty] private string rpmText;

    public PortraitFanRow(string fanId, string displayName, string rpmText)
    {
        FanId = fanId;
        this.displayName = displayName;
        this.rpmText = rpmText;
    }
}

/// <summary>One poll's fan reading. <c>FanId</c> matches <see cref="PortraitFanRow.FanId"/>.</summary>
public sealed record PortraitFanSnapshot(string FanId, string DisplayName, string RpmText);

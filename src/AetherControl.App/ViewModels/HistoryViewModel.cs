using AetherControl.Core.Charts;
using AetherControl.Core.Enums;
using AetherControl.Core.Interfaces;
using AetherControl.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Dispatching;
using Windows.Foundation;

namespace AetherControl.App.ViewModels;

public sealed partial class HistoryViewModel : ObservableObject, IDisposable
{
    // Live enough to feel like part of the dashboard rather than a one-shot report, without
    // hammering the history DB — a 30-day range barely moves visually within 30 seconds anyway.
    private static readonly TimeSpan AutoRefreshInterval = TimeSpan.FromSeconds(30);

    private readonly IHistoryService _historyService;
    private readonly DispatcherQueue _dispatcherQueue;
    private readonly Timer _autoRefreshTimer;

    [ObservableProperty] private MetricKind selectedMetric = MetricKind.CpuTemperature;
    [ObservableProperty] private HistoryResolution selectedResolution = HistoryResolution.Daily;
    // One list per unbroken run of samples. The repository bucket size decides where a hole is a
    // hole, so it is passed through to HistoryChart rather than guessed from the points.
    [ObservableProperty] private IReadOnlyList<IReadOnlyList<Point>> chartSegments = [];
    [ObservableProperty] private string summary = "No data loaded yet.";

    public IReadOnlyList<MetricKind> AvailableMetrics { get; } =
    [
        MetricKind.CpuTemperature, MetricKind.CpuUtilisation, MetricKind.GpuTemperature,
        MetricKind.GpuUtilisation, MetricKind.RamUtilisationPercent, MetricKind.NetworkDownloadKbps
    ];

    public IReadOnlyList<HistoryResolution> AvailableResolutions { get; } =
    [
        HistoryResolution.Daily, HistoryResolution.Weekly, HistoryResolution.Monthly
    ];

    public HistoryViewModel(IHistoryService historyService)
    {
        _historyService = historyService;
        _dispatcherQueue = DispatcherQueue.GetForCurrentThread();

        // Previously required an explicit "Load" click for every single view of this page,
        // including the very first — picking a metric (or just opening the page with the defaults
        // already selected) now loads it immediately, and the auto-refresh timer keeps it current
        // without another click.
        _ = LoadCommand.ExecuteAsync(null);
        _autoRefreshTimer = new Timer(_ => _dispatcherQueue.TryEnqueue(() => _ = LoadCommand.ExecuteAsync(null)),
            null, AutoRefreshInterval, AutoRefreshInterval);
    }

    partial void OnSelectedMetricChanged(MetricKind value) => _ = LoadCommand.ExecuteAsync(null);

    partial void OnSelectedResolutionChanged(HistoryResolution value) => _ = LoadCommand.ExecuteAsync(null);

    public void Dispose() => _autoRefreshTimer.Dispose();

    // A selection change must start its own load even if the previous one is still running.
    // The stale-result guard below discards the old query when it returns.
    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task LoadAsync()
    {
        // Capture the selection so an overlapping load cannot label old samples with a new unit.
        var metric = SelectedMetric;
        var resolution = SelectedResolution;
        var to = DateTimeOffset.UtcNow;
        var from = resolution switch
        {
            HistoryResolution.Daily => to.AddDays(-1),
            HistoryResolution.Weekly => to.AddDays(-7),
            _ => to.AddDays(-30)
        };

        var samples = await _historyService.QueryAsync(metric, from, to, resolution);
        if (metric != SelectedMetric || resolution != SelectedResolution)
        {
            return; // a newer selection already started its own load
        }

        if (samples.Count == 0)
        {
            ChartSegments = [];
            Summary = "No samples for this metric and range yet.";
            return;
        }

        var min = samples.Min(s => s.Value);
        var max = samples.Max(s => s.Value);

        // Matches HistoryRepository's own buckets: hourly points for a day, daily points for a
        // week or a month. A whole missing bucket is an outage, so the line breaks there.
        var bucketSize = resolution == HistoryResolution.Daily
            ? TimeSpan.FromHours(1)
            : TimeSpan.FromDays(1);

        ChartSegments = HistoryChart
            .BuildSegments(samples, from, to, bucketSize)
            .Select(segment => (IReadOnlyList<Point>)segment.Select(p => new Point(p.X, p.Y)).ToList())
            .ToList();

        // Network history is stored in Kbps; the summary reads better in Mbps. Everything else
        // is already in its display unit.
        var (unit, scale) = metric switch
        {
            MetricKind.CpuTemperature or MetricKind.GpuTemperature => ("°C", 1d),
            MetricKind.NetworkDownloadKbps => ("Mbps", 0.001d),
            _ => ("%", 1d)
        };
        var avg = samples.Average(s => s.Value) * scale;
        Summary = $"Min {min * scale:F1} {unit}  ·  Max {max * scale:F1} {unit}  ·  Avg {avg:F1} {unit}  ·  {samples.Count} points";
    }
}

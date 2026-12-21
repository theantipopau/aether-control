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

    // An index, because SelectedItem won't TwoWay-bind to a typed property under x:Bind.
    [ObservableProperty] private int selectedMetricIndex;
    [ObservableProperty] private HistoryResolution selectedResolution = HistoryResolution.Daily;
    // One list per unbroken run of samples. The repository bucket size decides where a hole is a
    // hole, so it is passed through to HistoryChart rather than guessed from the points.
    [ObservableProperty] private IReadOnlyList<IReadOnlyList<Point>> chartSegments = [];
    [ObservableProperty] private string summary = "No data loaded yet.";

    // Axis labels: value at the top, middle and bottom of the chart; time at its left, middle and right.
    [ObservableProperty] private string axisTop = string.Empty;
    [ObservableProperty] private string axisMiddle = string.Empty;
    [ObservableProperty] private string axisBottom = string.Empty;
    [ObservableProperty] private string axisStart = string.Empty;
    [ObservableProperty] private string axisCentre = string.Empty;
    [ObservableProperty] private string axisEnd = string.Empty;
    // The optional second line. It has its own scale, so its labels sit on the right-hand axis.
    [ObservableProperty] private int compareMetricIndex;
    [ObservableProperty] private IReadOnlyList<IReadOnlyList<Point>> compareSegments = [];
    [ObservableProperty] private string compareTop = string.Empty;
    [ObservableProperty] private string compareMiddle = string.Empty;
    [ObservableProperty] private string compareBottom = string.Empty;
    [ObservableProperty] private string compareSummary = string.Empty;
    [ObservableProperty] private string exportMessage = string.Empty;

    public IReadOnlyList<HistoryMetric> AvailableMetrics => HistoryMetrics.All;

    public IReadOnlyList<string> CompareOptions { get; } = ["Nothing", .. HistoryMetrics.All.Select(m => m.Name)];

    private HistoryMetric? CompareMetric =>
        CompareMetricIndex >= 1 && CompareMetricIndex <= HistoryMetrics.All.Count ? HistoryMetrics.All[CompareMetricIndex - 1] : null;

    private HistoryMetric SelectedMetric => HistoryMetrics.All[Math.Clamp(SelectedMetricIndex, 0, HistoryMetrics.All.Count - 1)];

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

    partial void OnSelectedMetricIndexChanged(int value) => _ = LoadCommand.ExecuteAsync(null);

    partial void OnCompareMetricIndexChanged(int value) => _ = LoadCommand.ExecuteAsync(null);

    partial void OnSelectedResolutionChanged(HistoryResolution value) => _ = LoadCommand.ExecuteAsync(null);

    public void Dispose() => _autoRefreshTimer.Dispose();

    // A selection change must start its own load even if the previous one is still running.
    // The stale-result guard below discards the old query when it returns.
    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task LoadAsync()
    {
        // Capture the selection so an overlapping load cannot label old samples with a new unit.
        var metric = SelectedMetric;
        var compare = CompareMetric;
        var resolution = SelectedResolution;
        var to = DateTimeOffset.UtcNow;
        var from = StartOf(resolution, to);

        var samples = await _historyService.QueryAsync(metric.Kind, from, to, resolution);
        var compareSamples = compare is null ? [] : await _historyService.QueryAsync(compare.Kind, from, to, resolution);
        if (metric != SelectedMetric || compare != CompareMetric || resolution != SelectedResolution)
        {
            return; // a newer selection already started its own load
        }

        // Matches HistoryRepository's own buckets: hourly points for a day, daily points for a
        // week or a month. A whole missing bucket is an outage, so the line breaks there.
        var bucketSize = resolution == HistoryResolution.Daily
            ? TimeSpan.FromHours(1)
            : TimeSpan.FromDays(1);
        IReadOnlyList<IReadOnlyList<Point>> Segments(IReadOnlyList<SensorSample> series) => HistoryChart
            .BuildSegments(series, from, to, bucketSize)
            .Select(segment => (IReadOnlyList<Point>)segment.Select(p => new Point(p.X, p.Y)).ToList())
            .ToList();

        CompareSegments = Segments(compareSamples);
        if (compare is null || compareSamples.Count == 0)
        {
            CompareTop = CompareMiddle = CompareBottom = string.Empty;
            CompareSummary = compare is null ? string.Empty : $"{compare.Name}: no samples for this range yet.";
        }
        else
        {
            var low = compareSamples.Min(s => s.Value);
            var high = compareSamples.Max(s => s.Value);
            CompareTop = compare.Text(high);
            CompareMiddle = compare.Text((low + high) / 2);
            CompareBottom = compare.Text(low);
            CompareSummary = $"{compare.Name} (dashed, right-hand scale): Min {CompareBottom}  ·  Max {CompareTop}  ·  Avg {compare.Text(compareSamples.Average(s => s.Value))}";
        }

        if (samples.Count == 0)
        {
            ChartSegments = [];
            AxisTop = AxisMiddle = AxisBottom = AxisStart = AxisCentre = AxisEnd = string.Empty;
            Summary = "No samples for this metric and range yet.";
            return;
        }

        var min = samples.Min(s => s.Value);
        var max = samples.Max(s => s.Value);

        ChartSegments = Segments(samples);

        AxisTop = metric.Text(max);
        AxisMiddle = metric.Text((min + max) / 2);
        AxisBottom = metric.Text(min);
        var timeFormat = resolution == HistoryResolution.Daily ? "t" : "d MMM";
        AxisStart = from.LocalDateTime.ToString(timeFormat);
        AxisCentre = (from + (to - from) / 2).LocalDateTime.ToString(timeFormat);
        AxisEnd = to.LocalDateTime.ToString(timeFormat);

        Summary = $"Min {AxisBottom}  ·  Max {AxisTop}  ·  Avg {metric.Text(samples.Average(s => s.Value))}  ·  {samples.Count} {(samples.Count == 1 ? "point" : "points")}";
    }

    private static DateTimeOffset StartOf(HistoryResolution range, DateTimeOffset to) => range switch
    {
        HistoryResolution.Daily => to.AddDays(-1),
        HistoryResolution.Weekly => to.AddDays(-7),
        _ => to.AddDays(-30)
    };

    /// <summary>Every recorded sample in the range (one a minute), not the averaged points on the chart.</summary>
    [RelayCommand]
    private async Task ExportCsvAsync()
    {
        try
        {
            var metric = SelectedMetric;
            var to = DateTimeOffset.UtcNow;
            var samples = await _historyService.QueryAsync(metric.Kind, StartOf(SelectedResolution, to), to, HistoryResolution.Raw);
            if (samples.Count == 0)
            {
                ExportMessage = "Nothing to export for this metric and range.";
                return;
            }

            var directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Aether Control");
            Directory.CreateDirectory(directory);
            var path = Path.Combine(directory, $"{metric.Name} {DateTime.Now:yyyy-MM-dd HHmmss}.csv");
            // With a BOM: without one Excel misreads the degree sign in the header.
            await File.WriteAllTextAsync(path, HistoryMetrics.ToCsv(metric, samples), new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            ExportMessage = $"Exported {samples.Count} samples to {path}";
        }
        catch (Exception ex)
        {
            ExportMessage = $"Export failed: {ex.Message}";
        }
    }
}

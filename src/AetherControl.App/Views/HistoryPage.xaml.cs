using System.ComponentModel;
using AetherControl.App.ViewModels;
using AetherControl.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace AetherControl.App.Views;

public sealed partial class HistoryPage : Page
{
    public HistoryViewModel ViewModel { get; }

    public HistoryPage()
    {
        InitializeComponent();
        ViewModel = new HistoryViewModel(App.Services.GetRequiredService<IHistoryService>());
        ViewModel.PropertyChanged += OnViewModelPropertyChanged;
        Unloaded += (_, _) => ViewModel.Dispose();
    }

    // Window-size-dependent type scale — text grows/shrinks with the page width (WindowScale).
    private void OnPageSizeChanged(object sender, SizeChangedEventArgs e) =>
        Controls.ResponsiveScale.Apply(RootContent, e.NewSize.Width, e.NewSize.Height);

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(HistoryViewModel.ChartSegments))
        {
            RedrawChart();
        }
    }

    private void OnChartCanvasSizeChanged(object sender, SizeChangedEventArgs e) => RedrawChart();

    private void RedrawChart()
    {
        var width = ChartCanvas.ActualWidth;
        var height = ChartCanvas.ActualHeight;
        if (width <= 0 || height <= 0)
        {
            return;
        }

        ChartLine.Data = BuildLineGeometry(width, height);
        ChartArea.Data = BuildAreaGeometry(width, height);
    }

    /// <summary>One path figure per unbroken run, not one figure for the whole series: the figure
    /// ends at a missing bucket, so the next run starts its own line instead of a straight join
    /// across an outage (HistoryChart decides where the runs are).</summary>
    private PathGeometry? BuildLineGeometry(double width, double height)
    {
        var geometry = new PathGeometry();
        foreach (var segment in ViewModel.ChartSegments)
        {
            if (segment.Count < 2)
            {
                // A sample with a gap on both sides has no line, so it gets a dot. Skipping it left
                // an empty chart under a summary that counted two points (2026-12-21).
                const double radius = 2;
                var centre = ScalePoint(segment[0], width, height);
                var left = new Point(centre.X - radius, centre.Y);
                var dot = new PathFigure { StartPoint = left };
                dot.Segments.Add(new ArcSegment { Point = new Point(centre.X + radius, centre.Y), Size = new Size(radius, radius), SweepDirection = SweepDirection.Clockwise });
                dot.Segments.Add(new ArcSegment { Point = left, Size = new Size(radius, radius), SweepDirection = SweepDirection.Clockwise });
                geometry.Figures.Add(dot);
                continue;
            }

            var figure = new PathFigure { StartPoint = ScalePoint(segment[0], width, height) };
            var line = new PolyLineSegment();
            for (var i = 1; i < segment.Count; i++)
            {
                line.Points.Add(ScalePoint(segment[i], width, height));
            }

            figure.Segments.Add(line);
            geometry.Figures.Add(figure);
        }

        return geometry.Figures.Count == 0 ? null : geometry;
    }

    /// <summary>The wash under each run is its own closed figure, closed down to the baseline, so a
    /// gap shows as empty space rather than a filled bridge.</summary>
    private PathGeometry? BuildAreaGeometry(double width, double height)
    {
        var geometry = new PathGeometry();
        foreach (var segment in ViewModel.ChartSegments)
        {
            if (segment.Count < 2)
            {
                continue;
            }

            var first = ScalePoint(segment[0], width, height);
            var figure = new PathFigure { StartPoint = new Point(first.X, height), IsClosed = true };
            var line = new PolyLineSegment();
            line.Points.Add(first);
            for (var i = 1; i < segment.Count; i++)
            {
                line.Points.Add(ScalePoint(segment[i], width, height));
            }

            line.Points.Add(new Point(ScalePoint(segment[^1], width, height).X, height));
            figure.Segments.Add(line);
            geometry.Figures.Add(figure);
        }

        return geometry.Figures.Count == 0 ? null : geometry;
    }

    private static Point ScalePoint(Point normalized, double width, double height) =>
        new(normalized.X * width, normalized.Y * height);
}

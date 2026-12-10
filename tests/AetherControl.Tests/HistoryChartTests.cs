using AetherControl.Core.Charts;
using AetherControl.Core.Enums;
using AetherControl.Core.Models;

namespace AetherControl.Tests;

public class HistoryChartTests
{
    private static readonly DateTimeOffset From = new(2026, 1, 15, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset To = From.AddDays(1);
    private static readonly TimeSpan Hourly = TimeSpan.FromHours(1);

    private static SensorSample Sample(int hour, double value) => new()
    {
        Metric = MetricKind.CpuUtilisation,
        TimestampUtc = From.AddHours(hour),
        Value = value
    };

    [Fact]
    public void ContiguousHours_StayOneSegment()
    {
        var segments = HistoryChart.BuildSegments(
            [Sample(0, 10), Sample(1, 20), Sample(2, 30)], From, To, Hourly);

        var segment = Assert.Single(segments);
        Assert.Equal(3, segment.Count);
    }

    [Fact]
    public void MissingBucket_BreaksTheLine()
    {
        // Two hours, a five-hour hole, then two more: one straight line across the hole would show
        // a steady reading for hours that were never recorded.
        var segments = HistoryChart.BuildSegments(
            [Sample(0, 10), Sample(1, 20), Sample(6, 30), Sample(7, 40)], From, To, Hourly);

        Assert.Equal(2, segments.Count);
        Assert.Equal(2, segments[0].Count);
        Assert.Equal(2, segments[1].Count);
    }

    [Fact]
    public void LateBucketStart_IsNotAGap()
    {
        // Bucket timestamps are the bucket's first sample, so 58 minutes is normal spacing.
        var late = new SensorSample
        {
            Metric = MetricKind.CpuUtilisation,
            TimestampUtc = From.AddMinutes(58),
            Value = 20
        };
        var segments = HistoryChart.BuildSegments([Sample(0, 10), late], From, To, Hourly);

        Assert.Single(segments);
    }

    [Fact]
    public void XFollowsTime_NotIndex()
    {
        var segments = HistoryChart.BuildSegments([Sample(12, 50)], From, To, Hourly);

        var point = Assert.Single(Assert.Single(segments));
        Assert.Equal(0.5, point.X, 6);
    }

    [Fact]
    public void YIsInvertedAndScaledToTheRange()
    {
        var segment = Assert.Single(HistoryChart.BuildSegments(
            [Sample(0, 10), Sample(1, 30)], From, To, Hourly));

        Assert.Equal(1, segment[0].Y, 6); // lowest value sits on the baseline
        Assert.Equal(0, segment[1].Y, 6); // highest value sits at the top
    }

    [Fact]
    public void NoSamples_NoSegments()
    {
        Assert.Empty(HistoryChart.BuildSegments([], From, To, Hourly));
    }
}

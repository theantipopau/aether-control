using AetherControl.Core.Models;

namespace AetherControl.Core.Charts;

/// <summary>A point on a normalised chart: X runs left to right and Y runs top to bottom, both
/// 0..1, so the caller only has to multiply by the canvas size.</summary>
public readonly record struct ChartPoint(double X, double Y);

/// <summary>
/// Turns time-ordered history samples into one or more line segments, breaking wherever the gap
/// between two samples is wider than the bucket spacing. History never stores a missing reading
/// (see <see cref="MetricReadings"/>), so a hole in the samples is the only evidence that the
/// sensor was absent; joining the two sides with one line would draw a steady reading that was
/// never measured. Pure so the rule is unit-tested.
/// </summary>
public static class HistoryChart
{
    // Bucket timestamps are the MIN of each bucket, so normal spacing is close to exact. The
    // tolerance keeps a bucket that starts a few seconds late from counting as a gap, while a
    // whole missing bucket still does.
    private const double GapFactor = 1.5;

    /// <param name="samples">Samples in time order, as the repository returns them.</param>
    /// <param name="fromUtc">Left edge of the chart window.</param>
    /// <param name="toUtc">Right edge of the chart window.</param>
    /// <param name="bucketSize">Spacing the repository used (an hour for the daily range, a day for
    /// the weekly and monthly ranges).</param>
    public static IReadOnlyList<IReadOnlyList<ChartPoint>> BuildSegments(
        IReadOnlyList<SensorSample> samples,
        DateTimeOffset fromUtc,
        DateTimeOffset toUtc,
        TimeSpan bucketSize)
    {
        if (samples.Count == 0)
        {
            return [];
        }

        // A zero-width window would divide by zero; one second keeps every point at X = 0..1.
        var windowSeconds = (toUtc - fromUtc).TotalSeconds;
        if (!(windowSeconds > 0))
        {
            windowSeconds = 1;
        }

        var min = samples.Min(s => s.Value);
        var max = samples.Max(s => s.Value);
        var range = Math.Max(max - min, 0.0001);
        var gapLimit = bucketSize.TotalSeconds * GapFactor;

        var segments = new List<IReadOnlyList<ChartPoint>>();
        List<ChartPoint>? current = null;
        DateTimeOffset? previous = null;

        foreach (var sample in samples)
        {
            // A gap starts a new segment. X follows the sample's real time, not its index, so a
            // five-hour outage is drawn five times as wide as a one-hour one.
            if (current is null || (previous is { } last && (sample.TimestampUtc - last).TotalSeconds > gapLimit))
            {
                current = [];
                segments.Add(current);
            }

            var x = Math.Clamp((sample.TimestampUtc - fromUtc).TotalSeconds / windowSeconds, 0, 1);
            current.Add(new ChartPoint(x, 1 - (sample.Value - min) / range));
            previous = sample.TimestampUtc;
        }

        return segments;
    }
}

using AetherControl.Core.Enums;

namespace AetherControl.Core.Models;

/// <summary>How to read a metric's zero. HardwareSnapshotMapper writes 0 when a sensor has no
/// reading, so for most metrics 0 is the absent-sensor sentinel, not a measurement. A few metrics
/// can honestly be zero — an idle CPU, no network traffic, a stopped fan — and keep it. Metrics
/// with a quality flag also require <see cref="MetricQuality.Good"/>: a carried numeric value is
/// not a reading when the sensor itself did not report one.</summary>
public static class MetricReadings
{
    public static bool ZeroIsReal(MetricKind metric) => metric is
        MetricKind.CpuUtilisation
        or MetricKind.GpuUtilisation
        or MetricKind.GpuFanSpeed
        or MetricKind.RamAvailableBytes
        or MetricKind.NetworkUploadKbps
        or MetricKind.NetworkDownloadKbps
        or MetricKind.StorageUsedBytes;

    /// <summary>True when the value is a real reading, false when it is the 0 (or NaN) sentinel
    /// for an absent sensor.</summary>
    public static bool HasReading(MetricKind metric, double value) =>
        double.IsFinite(value) && (value > 0 || ZeroIsReal(metric));

    /// <summary>Quality-aware form of <see cref="HasReading(MetricKind, double)"/>. Only a Good
    /// sample can be a reading; Stale/Unsupported/etc. means the sensor did not report this value,
    /// even if a caller still carries a number alongside it. A Good 0 stays real for the metrics
    /// where zero is a valid state.</summary>
    public static bool HasReading(MetricKind metric, double value, MetricQuality quality) =>
        quality == MetricQuality.Good && HasReading(metric, value);

    /// <summary>The reading, or null when there is none — the shared rule behind JSON null fields,
    /// omitted Prometheus series and "--" text.</summary>
    public static double? ValueOrNull(MetricKind metric, double value, MetricQuality quality) =>
        HasReading(metric, value, quality) ? value : null;

    /// <summary>The reading, or NaN when there is none — for UI bindings that already treat NaN as
    /// "no value" (MetricCard, RadialGauge).</summary>
    public static double ValueOrNaN(MetricKind metric, double value, MetricQuality quality) =>
        ValueOrNull(metric, value, quality) ?? double.NaN;
}

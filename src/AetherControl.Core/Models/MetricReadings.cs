using AetherControl.Core.Enums;

namespace AetherControl.Core.Models;

/// <summary>How to read a metric's zero. HardwareSnapshotMapper writes 0 when a sensor has no
/// reading, so for most metrics 0 is the absent-sensor sentinel, not a measurement. A few metrics
/// can honestly be zero — an idle CPU, no network traffic, a stopped fan — and keep it.</summary>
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
}

using System.Globalization;
using System.Text;
using AetherControl.Core.Enums;
using AetherControl.Core.Models;

namespace AetherControl.Core.Charts;

/// <summary>How a recorded metric is shown: its name, display unit, and the factor from the stored
/// value to that unit (network is stored in Kbps, memory in bytes or MB).</summary>
public sealed record HistoryMetric(MetricKind Kind, string Name, string Unit, double Scale = 1, string Format = "F0")
{
    public string Text(double storedValue) => $"{(storedValue * Scale).ToString(Format, CultureInfo.CurrentCulture)} {Unit}";
}

public static class HistoryMetrics
{
    /// <summary>Everything <c>HistoryService.RecordAsync</c> stores, in the order the page lists it.
    /// The page used to offer 6 of the 15; the rest were recorded and never visible.</summary>
    public static IReadOnlyList<HistoryMetric> All { get; } =
    [
        new(MetricKind.CpuTemperature, "CPU temperature", "°C"),
        new(MetricKind.CpuUtilisation, "CPU load", "%"),
        new(MetricKind.CpuPackagePower, "CPU power", "W"),
        new(MetricKind.CpuClockSpeed, "CPU clock", "MHz"),
        new(MetricKind.CpuVoltage, "CPU voltage", "V", 1, "F3"),
        new(MetricKind.GpuTemperature, "GPU temperature", "°C"),
        new(MetricKind.GpuHotspotTemperature, "GPU hotspot", "°C"),
        new(MetricKind.GpuUtilisation, "GPU load", "%"),
        new(MetricKind.GpuPowerDraw, "GPU power", "W"),
        new(MetricKind.GpuVramUsage, "GPU memory", "GB", 1 / 1024d, "F1"),
        new(MetricKind.RamUtilisationPercent, "RAM load", "%"),
        new(MetricKind.RamUsedBytes, "RAM used", "GB", 1 / (1024d * 1024 * 1024), "F1"),
        new(MetricKind.NetworkDownloadKbps, "Download", "Mbps", 0.001, "F1"),
        new(MetricKind.NetworkUploadKbps, "Upload", "Mbps", 0.001, "F1"),
        new(MetricKind.NetworkLatencyMs, "Latency", "ms")
    ];

    /// <summary>CSV in the display unit. Invariant culture, so a decimal comma never splits a column.</summary>
    public static string ToCsv(HistoryMetric metric, IEnumerable<SensorSample> samples)
    {
        var csv = new StringBuilder($"time_utc,{metric.Name} ({metric.Unit})\r\n");
        foreach (var sample in samples)
        {
            csv.Append(CultureInfo.InvariantCulture, $"{sample.TimestampUtc.UtcDateTime:yyyy-MM-ddTHH:mm:ssZ},{sample.Value * metric.Scale:0.###}\r\n");
        }

        return csv.ToString();
    }
}

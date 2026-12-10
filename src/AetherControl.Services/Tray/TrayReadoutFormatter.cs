using AetherControl.Core.Enums;
using AetherControl.Core.Models;

namespace AetherControl.Services.Tray;

/// <summary>Formats the enabled tray metrics from a snapshot into a single compact line (e.g. "CPU 54°C · GPU 48°C · RAM 37%").</summary>
public static class TrayReadoutFormatter
{
    public static string Format(HardwareSnapshot snapshot, IEnumerable<TrayMetricPreference> preferences)
    {
        var parts = preferences
            .Where(p => p.Enabled)
            .OrderBy(p => p.Order)
            .Select(p => FormatMetric(p.Metric, snapshot))
            .Where(s => s is not null);

        return string.Join("  ·  ", parts);
    }

    private static string? FormatMetric(MetricKind metric, HardwareSnapshot snapshot) => metric switch
    {
        MetricKind.CpuTemperature => FormatTemperature("CPU", snapshot.Cpu.TemperatureCelsius),
        MetricKind.CpuUtilisation => FormatLoad("CPU", MetricKind.CpuUtilisation, snapshot.Cpu.UtilisationPercent, snapshot.Cpu.UtilisationQuality),
        MetricKind.GpuTemperature => FormatTemperature("GPU", snapshot.Gpu.TemperatureCelsius),
        MetricKind.GpuUtilisation => FormatLoad("GPU", MetricKind.GpuUtilisation, snapshot.Gpu.UtilisationPercent, snapshot.Gpu.UtilisationQuality),
        // A missing total makes UtilisationPercent 0 by construction — not an idle machine.
        MetricKind.RamUtilisationPercent => snapshot.Memory.TotalBytes > 0
            ? $"RAM {snapshot.Memory.UtilisationPercent:F0}%"
            : "RAM --",
        MetricKind.NetworkDownloadKbps => $"NET {snapshot.Network.DownloadKbps / 1000:F0}Mbps",
        MetricKind.NetworkUploadKbps => $"UP {snapshot.Network.UploadKbps / 1000:F0}Mbps",
        _ => null
    };

    /// <summary>Load 0 is real only when the sensor reported it. A missing sensor says "--"
    /// rather than the 0 the mapper would otherwise carry.</summary>
    private static string FormatLoad(string label, MetricKind metric, double value, MetricQuality quality) =>
        MetricReadings.ValueOrNull(metric, value, quality) is { } reading
            ? $"{label} {reading:F0}%"
            : $"{label} --";

    /// <summary>0 °C is not a real temperature reading (it is the absent-sensor sentinel), so the
    /// tray says "--" instead of a number that looks measured.</summary>
    private static string FormatTemperature(string label, double celsius) =>
        double.IsFinite(celsius) && celsius > 0 ? $"{label} {celsius:F0}°C" : $"{label} --";
}

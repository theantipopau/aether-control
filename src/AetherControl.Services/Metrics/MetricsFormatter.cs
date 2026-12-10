using System.Globalization;
using System.Text;
using System.Text.Json;
using AetherControl.Core.Enums;
using AetherControl.Core.Models;

namespace AetherControl.Services.Metrics;

/// <summary>
/// Formats the shared <see cref="HardwareSnapshot"/> for the local read-only monitoring endpoints.
/// Pure (no I/O, no LibreHardwareMonitor types), so the exact Prometheus and JSON shapes are
/// unit-testable without a socket or a motherboard.
/// <para>
/// Missing sensors are omitted from Prometheus and null in JSON. A sensor that LHM does not expose
/// is stored as a sentinel (0, or NaN with an Unsupported quality), and exporting that as a measured
/// number would be confidently wrong — the same rule the Portrait tiles follow with "--".
/// </para>
/// </summary>
public static class MetricsFormatter
{
    // Sensor values are records with PascalCase properties; consumers get one casing everywhere.
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    /// <summary>Prometheus text for <c>GET /metrics</c>.</summary>
    public static string FormatPrometheus(HardwareSnapshot snapshot, string version)
    {
        var text = new StringBuilder(2048);

        text.Append("# HELP aether_app_info Aether Control build information.\n");
        text.Append("# TYPE aether_app_info gauge\n");
        text.Append("aether_app_info{version=\"").Append(EscapeLabel(version)).Append("\"} 1\n");

        // Optional: 0 means "sensor absent" for these, so no sample is the honest answer.
        AppendOptionalGauge(text, "aether_cpu_temperature_celsius", "CPU package temperature in degrees Celsius.", snapshot.Cpu.TemperatureCelsius);
        AppendOptionalGauge(text, "aether_cpu_power_watts", "CPU package power in watts.", snapshot.Cpu.PackagePowerWatts);
        AppendOptionalGauge(text, "aether_cpu_clock_mhz", "CPU effective clock in megahertz.", snapshot.Cpu.ClockSpeedMhz);
        AppendOptionalGauge(text, "aether_cpu_core_voltage_volts", "Measured CPU core voltage in volts.", snapshot.Cpu.CoreVoltage);
        // Load can genuinely be 0, but only when the sensor reported it.
        AppendLoadGauge(text, "aether_cpu_utilisation_percent", "CPU total load in percent.",
            MetricKind.CpuUtilisation, snapshot.Cpu.UtilisationPercent, snapshot.Cpu.UtilisationQuality);

        AppendOptionalGauge(text, "aether_gpu_temperature_celsius", "GPU core temperature in degrees Celsius.", snapshot.Gpu.TemperatureCelsius);
        AppendOptionalGauge(text, "aether_gpu_hotspot_temperature_celsius", "GPU hot-spot temperature in degrees Celsius.", snapshot.Gpu.HotspotTemperatureCelsius);
        AppendOptionalGauge(text, "aether_gpu_power_watts", "GPU package power in watts.", snapshot.Gpu.PowerDrawWatts);
        AppendOptionalGauge(text, "aether_gpu_core_clock_mhz", "GPU core clock in megahertz.", snapshot.Gpu.CoreClockMhz);
        AppendOptionalGauge(text, "aether_gpu_memory_clock_mhz", "GPU memory clock in megahertz.", snapshot.Gpu.MemoryClockMhz);
        AppendLoadGauge(text, "aether_gpu_utilisation_percent", "GPU core load in percent.",
            MetricKind.GpuUtilisation, snapshot.Gpu.UtilisationPercent, snapshot.Gpu.UtilisationQuality);
        // 0% fan is a real zero-RPM state on modern cards.
        AppendGauge(text, "aether_gpu_fan_percent", "GPU fan speed in percent.", snapshot.Gpu.FanSpeedPercent);

        if (snapshot.Gpu.VramTotalMb > 0)
        {
            AppendGauge(text, "aether_gpu_vram_used_megabytes", "GPU VRAM in use in megabytes.", snapshot.Gpu.VramUsedMb);
            AppendGauge(text, "aether_gpu_vram_total_megabytes", "GPU VRAM installed in megabytes.", snapshot.Gpu.VramTotalMb);
        }

        if (snapshot.Memory.TotalBytes > 0)
        {
            AppendGauge(text, "aether_memory_used_bytes", "Physical memory in use in bytes.", snapshot.Memory.UsedBytes);
            AppendGauge(text, "aether_memory_total_bytes", "Physical memory installed in bytes.", snapshot.Memory.TotalBytes);
            AppendGauge(text, "aether_memory_utilisation_percent", "Physical memory in use in percent.", snapshot.Memory.UtilisationPercent);
        }

        AppendGauge(text, "aether_network_download_kilobits_per_second", "Download rate in kilobits per second.", snapshot.Network.DownloadKbps);
        AppendGauge(text, "aether_network_upload_kilobits_per_second", "Upload rate in kilobits per second.", snapshot.Network.UploadKbps);
        AppendOptionalGauge(text, "aether_network_latency_milliseconds", "ICMP latency in milliseconds (omitted when the probe got no reply).", snapshot.Network.LatencyMs);

        AppendGauge(text, "aether_superio_polls_total", "Super I/O polls this session.", snapshot.SuperIoPolls);
        AppendGauge(text, "aether_superio_poisoned_polls_total", "Super I/O polls replaced by the last known-good reading this session.", snapshot.SuperIoPoisonedPolls);
        AppendGauge(text, "aether_motherboard_age_seconds", "Age of the motherboard reading in seconds.", snapshot.MotherboardAge.TotalSeconds);

        if (snapshot.Drives.Count > 0)
        {
            text.Append("# HELP aether_drive_temperature_celsius Drive temperature in degrees Celsius.\n");
            text.Append("# TYPE aether_drive_temperature_celsius gauge\n");
            foreach (var drive in snapshot.Drives)
            {
                if (drive.TemperatureQuality == MetricQuality.Unsupported)
                {
                    continue; // no SMART temperature sensor — no sample, not 0°C
                }

                // DeviceId is unique; two identical SSD models would otherwise collide on one
                // label set and Prometheus would reject the whole scrape as duplicate series.
                text.Append("aether_drive_temperature_celsius{drive=\"")
                    .Append(EscapeLabel(drive.DeviceId))
                    .Append("\",model=\"")
                    .Append(EscapeLabel(drive.Model))
                    .Append("\"} ")
                    .Append(Format(drive.TemperatureCelsius))
                    .Append('\n');
            }
        }

        AppendNamed(text, "aether_board_temperature_celsius", "Motherboard sensor temperature in degrees Celsius.", snapshot.Motherboard.VrmTemperatures);
        AppendNamed(text, "aether_board_fan_rpm", "Motherboard fan header speed in RPM.", snapshot.Motherboard.FanSpeeds);
        AppendNamed(text, "aether_board_voltage_volts", "Motherboard voltage rail in volts.", snapshot.Motherboard.Voltages);

        return text.ToString();
    }

    /// <summary>Stable JSON for <c>GET /api/v1/snapshot</c>. Property names are camelCase for every
    /// nested object, and absent readings are null rather than 0.</summary>
    public static string FormatJson(HardwareSnapshot snapshot, string version) =>
        JsonSerializer.Serialize(new
        {
            version,
            timestampUtc = snapshot.TimestampUtc,
            cpu = new
            {
                name = snapshot.Cpu.Name,
                temperatureC = Optional(snapshot.Cpu.TemperatureCelsius),
                utilisationPercent = OptionalLoad(MetricKind.CpuUtilisation, snapshot.Cpu.UtilisationPercent, snapshot.Cpu.UtilisationQuality),
                powerWatts = Optional(snapshot.Cpu.PackagePowerWatts),
                clockMhz = Optional(snapshot.Cpu.ClockSpeedMhz),
                coreVoltage = Optional(snapshot.Cpu.CoreVoltage),
                cores = snapshot.Cpu.Cores.Select(c => new
                {
                    index = c.Index,
                    loadPercent = c.LoadPercent,
                    clockMhz = c.ClockSpeedMhz,
                    temperatureC = Optional(c.TemperatureCelsius)
                })
            },
            gpu = new
            {
                name = snapshot.Gpu.Name,
                temperatureC = Optional(snapshot.Gpu.TemperatureCelsius),
                hotspotTemperatureC = Optional(snapshot.Gpu.HotspotTemperatureCelsius),
                utilisationPercent = OptionalLoad(MetricKind.GpuUtilisation, snapshot.Gpu.UtilisationPercent, snapshot.Gpu.UtilisationQuality),
                powerWatts = Optional(snapshot.Gpu.PowerDrawWatts),
                vramUsedMb = snapshot.Gpu.VramTotalMb > 0 ? snapshot.Gpu.VramUsedMb : (double?)null,
                vramTotalMb = snapshot.Gpu.VramTotalMb > 0 ? snapshot.Gpu.VramTotalMb : (double?)null,
                fanPercent = snapshot.Gpu.FanSpeedPercent,
                coreClockMhz = Optional(snapshot.Gpu.CoreClockMhz),
                memoryClockMhz = Optional(snapshot.Gpu.MemoryClockMhz)
            },
            memory = new
            {
                usedBytes = snapshot.Memory.TotalBytes > 0 ? snapshot.Memory.UsedBytes : (double?)null,
                totalBytes = snapshot.Memory.TotalBytes > 0 ? snapshot.Memory.TotalBytes : (double?)null,
                utilisationPercent = snapshot.Memory.TotalBytes > 0 ? snapshot.Memory.UtilisationPercent : (double?)null
            },
            drives = snapshot.Drives.Select(d => new
            {
                deviceId = d.DeviceId,
                model = d.Model,
                // A drive without a SMART sensor, or without a resolved capacity/free-space
                // reading, has null fields — not a fabricated 0 that looks measured.
                temperatureC = d.TemperatureQuality == MetricQuality.Good ? d.TemperatureCelsius : (double?)null,
                health = d.Health.ToString(),
                capacityGb = d.CapacityBytes > 0 ? Math.Round(d.CapacityGb, 1) : (double?)null,
                freeGb = d.FreeSpaceQuality is MetricQuality.Good or MetricQuality.Stale
                    ? Math.Round(d.FreeGb, 1)
                    : (double?)null
            }),
            motherboard = new
            {
                model = snapshot.Motherboard.Model,
                temperatures = snapshot.Motherboard.VrmTemperatures,
                fans = snapshot.Motherboard.FanSpeeds,
                voltages = snapshot.Motherboard.Voltages
            },
            network = new
            {
                adapter = snapshot.Network.AdapterName,
                uploadKbps = snapshot.Network.UploadKbps,
                downloadKbps = snapshot.Network.DownloadKbps,
                latencyMs = Optional(snapshot.Network.LatencyMs),
                externalIp = snapshot.Network.ExternalIpAddress
            },
            superIo = new
            {
                polls = snapshot.SuperIoPolls,
                poisonedPolls = snapshot.SuperIoPoisonedPolls,
                motherboardAgeSeconds = Math.Round(snapshot.MotherboardAge.TotalSeconds, 1)
            }
        }, JsonOptions);

    private static void AppendGauge(StringBuilder text, string name, string help, double value)
    {
        text.Append("# HELP ").Append(name).Append(' ').Append(help).Append('\n');
        text.Append("# TYPE ").Append(name).Append(" gauge\n");
        text.Append(name).Append(' ').Append(Format(value)).Append('\n');
    }

    private static void AppendLoadGauge(
        StringBuilder text, string name, string help, MetricKind metric, double value, MetricQuality quality)
    {
        if (MetricReadings.ValueOrNull(metric, value, quality) is { } reading)
        {
            AppendGauge(text, name, help, reading);
        }
    }

    private static double? OptionalLoad(MetricKind metric, double value, MetricQuality quality) =>
        MetricReadings.ValueOrNull(metric, value, quality);

    private static void AppendOptionalGauge(StringBuilder text, string name, string help, double value)
    {
        if (value > 0)
        {
            AppendGauge(text, name, help, value);
        }
    }

    private static void AppendNamed(
        StringBuilder text, string name, string help, IReadOnlyList<NamedSensorValue> sensors)
    {
        if (sensors.Count == 0)
        {
            return;
        }

        text.Append("# HELP ").Append(name).Append(' ').Append(help).Append('\n');
        text.Append("# TYPE ").Append(name).Append(" gauge\n");
        foreach (var sensor in sensors)
        {
            text.Append(name).Append("{sensor=\"").Append(EscapeLabel(sensor.Name)).Append("\"} ")
                .Append(Format(sensor.Value)).Append('\n');
        }
    }

    private static double? Optional(double value) => value > 0 ? value : null;

    private static string Format(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);

    private static string EscapeLabel(string value) => value
        .Replace("\\", "\\\\", StringComparison.Ordinal)
        .Replace("\"", "\\\"", StringComparison.Ordinal)
        .Replace("\n", "\\n", StringComparison.Ordinal);
}

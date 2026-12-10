using System.Text.Json;
using AetherControl.Core.Enums;
using AetherControl.Core.Models;
using AetherControl.Services.Metrics;

namespace AetherControl.Tests;

/// <summary>
/// Pins the local monitoring API's wire shapes. These strings are consumed by tools outside this
/// repo (Prometheus scrapers, dashboards), so a silently renamed metric or a decimal comma is a
/// breaking change — not a cosmetic one.
/// </summary>
public class MetricsFormatterTests
{
    private static HardwareSnapshot Snapshot() => new()
    {
        Cpu = new CpuInfo
        {
            Name = "AMD Ryzen 7 9800X3D",
            TemperatureCelsius = 52.5,
            UtilisationPercent = 12,
            PackagePowerWatts = 65,
            ClockSpeedMhz = 4200,
            CoreVoltage = 1.2
        },
        Gpu = new GpuInfo
        {
            Name = "AMD Radeon RX 9070 XT",
            TemperatureCelsius = 61,
            HotspotTemperatureCelsius = 78,
            UtilisationPercent = 40,
            PowerDrawWatts = 210,
            VramUsedMb = 4096,
            VramTotalMb = 16384,
            FanSpeedPercent = 35
        },
        Memory = new MemoryInfo { TotalBytes = 32L * 1024 * 1024 * 1024, UsedBytes = 16L * 1024 * 1024 * 1024 },
        Drives =
        [
            // Quotes and backslashes are the label-escaping cases a naive formatter breaks on.
            new StorageDriveInfo
            {
                DeviceId = "nvme0",
                Model = "NVMe \"X\"\\1",
                TemperatureCelsius = 41,
                Health = DriveHealthStatus.Good
            }
        ],
        Motherboard = new MotherboardInfo
        {
            Model = "ASUS PRIME B650EM-A WIFI",
            Voltages = [new NamedSensorValue { Name = "Vcore", Value = 1.376, Unit = "V" }],
            FanSpeeds = [new NamedSensorValue { Name = "Fan #2", Value = 1500, Unit = "RPM" }],
            VrmTemperatures = [new NamedSensorValue { Name = "Temperature #1", Value = 38, Unit = "°C" }]
        },
        Network = new NetworkInfo
        {
            AdapterName = "Ethernet",
            UploadKbps = 100,
            DownloadKbps = 2500,
            LatencyMs = 12,
            ExternalIpAddress = "203.0.113.7"
        }
    };

    [Fact]
    public void Prometheus_UsesInvariantNumbers_AndStandardGauges()
    {
        var text = MetricsFormatter.FormatPrometheus(Snapshot(), "0.9.11");

        Assert.Contains("aether_app_info{version=\"0.9.11\"} 1", text);
        Assert.Contains("aether_cpu_temperature_celsius 52.5", text);
        Assert.Contains("aether_gpu_hotspot_temperature_celsius 78", text);
        Assert.Contains("aether_memory_utilisation_percent 50", text);
        Assert.Contains("aether_network_latency_milliseconds 12", text);
        Assert.DoesNotContain("52,5", text);
    }

    [Fact]
    public void Prometheus_EscapesLabelValues_AndKeepsSensorNames()
    {
        var text = MetricsFormatter.FormatPrometheus(Snapshot(), "0.9.11");

        Assert.Contains("aether_drive_temperature_celsius{drive=\"nvme0\",model=\"NVMe \\\"X\\\"\\\\1\"} 41", text);
        Assert.Contains("aether_board_voltage_volts{sensor=\"Vcore\"} 1.376", text);
        Assert.Contains("aether_board_fan_rpm{sensor=\"Fan #2\"} 1500", text);
        Assert.Contains("aether_board_temperature_celsius{sensor=\"Temperature #1\"} 38", text);
    }

    [Fact]
    public void Json_CarriesTheSameReadings()
    {
        var json = MetricsFormatter.FormatJson(Snapshot(), "0.9.11");

        Assert.Contains("\"version\":\"0.9.11\"", json);
        Assert.Contains("\"temperatureC\":52.5", json);
        Assert.Contains("\"hotspotTemperatureC\":78", json);
        Assert.Contains("\"health\":\"Good\"", json);
        Assert.Contains("\"name\":\"Vcore\"", json);
        Assert.Contains("\"externalIp\":\"203.0.113.7\"", json);
    }

    [Fact]
    public void EmptySnapshot_StillProducesValidText()
    {
        var text = MetricsFormatter.FormatPrometheus(new HardwareSnapshot(), "0.9.11");

        Assert.Contains("aether_app_info{version=\"0.9.11\"} 1", text);
        Assert.DoesNotContain("aether_drive_temperature_celsius{", text);
    }

    [Fact]
    public void Prometheus_OmitsAbsentSensors_InsteadOfExportingZero()
    {
        // LHM stores "no sensor" as 0. Exporting that 0 would turn an absent reading into a
        // measured one; an absent series is the truthful representation.
        var text = MetricsFormatter.FormatPrometheus(new HardwareSnapshot(), "0.9.11");

        Assert.DoesNotContain("aether_cpu_temperature_celsius", text);
        Assert.DoesNotContain("aether_gpu_temperature_celsius", text);
        Assert.DoesNotContain("aether_gpu_hotspot_temperature_celsius", text);
        Assert.DoesNotContain("aether_network_latency_milliseconds", text);
        // A Good 0 load and a 0 fan are real states, so those stay present.
        Assert.Contains("aether_cpu_utilisation_percent 0", text);
        Assert.Contains("aether_gpu_utilisation_percent 0", text);
        Assert.Contains("aether_gpu_fan_percent 0", text);
    }

    [Fact]
    public void Prometheus_OmitsUnsupportedLoad_InsteadOfExportingZero()
    {
        var snapshot = new HardwareSnapshot
        {
            Cpu = new CpuInfo { UtilisationPercent = 0, UtilisationQuality = MetricQuality.Unsupported },
            Gpu = new GpuInfo { UtilisationPercent = 0, UtilisationQuality = MetricQuality.Unsupported }
        };

        var text = MetricsFormatter.FormatPrometheus(snapshot, "0.9.11");

        Assert.DoesNotContain("aether_cpu_utilisation_percent", text);
        Assert.DoesNotContain("aether_gpu_utilisation_percent", text);
    }

    [Fact]
    public void Json_UnsupportedLoadIsNull_RealZeroStaysZero()
    {
        var snapshot = new HardwareSnapshot
        {
            Cpu = new CpuInfo { UtilisationPercent = 0, UtilisationQuality = MetricQuality.Unsupported },
            Gpu = new GpuInfo { UtilisationPercent = 0, UtilisationQuality = MetricQuality.Good }
        };

        using var document = JsonDocument.Parse(MetricsFormatter.FormatJson(snapshot, "0.9.11"));
        var root = document.RootElement;

        Assert.Equal(JsonValueKind.Null, root.GetProperty("cpu").GetProperty("utilisationPercent").ValueKind);
        Assert.Equal(0, root.GetProperty("gpu").GetProperty("utilisationPercent").GetDouble());
    }

    [Fact]
    public void Prometheus_TwoIdenticalDriveModels_DoNotCollideOnOneLabelSet()
    {
        // A duplicate series makes Prometheus reject the whole scrape. DeviceId is the unique key;
        // the model stays as a human-readable label.
        var snapshot = Snapshot();
        snapshot.Drives =
        [
            new StorageDriveInfo { DeviceId = "nvme0", Model = "Same SSD", TemperatureCelsius = 40 },
            new StorageDriveInfo { DeviceId = "nvme1", Model = "Same SSD", TemperatureCelsius = 44 }
        ];

        var text = MetricsFormatter.FormatPrometheus(snapshot, "0.9.11");

        Assert.Contains("{drive=\"nvme0\",model=\"Same SSD\"} 40", text);
        Assert.Contains("{drive=\"nvme1\",model=\"Same SSD\"} 44", text);
        Assert.Equal(2, CountOccurrences(text, "aether_drive_temperature_celsius{"));
    }

    [Fact]
    public void Json_AbsentSensorsAreNull()
    {
        var json = MetricsFormatter.FormatJson(new HardwareSnapshot(), "0.9.11");

        Assert.Contains("\"temperatureC\":null", json);
        Assert.Contains("\"latencyMs\":null", json);
        Assert.Contains("\"vramTotalMb\":null", json);
    }

    [Fact]
    public void Json_DriveWithoutReadings_HasNullFields()
    {
        var snapshot = new HardwareSnapshot
        {
            Drives =
            [
                new StorageDriveInfo
                {
                    DeviceId = "nvme0",
                    Model = "No sensor",
                    TemperatureCelsius = 0,
                    TemperatureQuality = MetricQuality.Unsupported,
                    CapacityBytes = 0,
                    FreeBytes = 0,
                    FreeSpaceQuality = MetricQuality.Unavailable
                }
            ]
        };

        var json = MetricsFormatter.FormatJson(snapshot, "0.9.11");

        Assert.Contains("\"temperatureC\":null", json);
        Assert.Contains("\"capacityGb\":null", json);
        Assert.Contains("\"freeGb\":null", json);
    }

    private static int CountOccurrences(string text, string value)
    {
        var count = 0;
        var index = 0;
        while ((index = text.IndexOf(value, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += value.Length;
        }

        return count;
    }
}

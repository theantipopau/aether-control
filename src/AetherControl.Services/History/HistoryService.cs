using AetherControl.Core.Enums;
using AetherControl.Core.Interfaces;
using AetherControl.Core.Models;
using AetherControl.Data.Repositories;

namespace AetherControl.Services.History;

public sealed class HistoryService(HistoryRepository historyRepository) : IHistoryService
{
    public Task RecordAsync(HardwareSnapshot snapshot, CancellationToken ct = default)
    {
        var timestamp = snapshot.TimestampUtc;
        var samples = new List<SensorSample>();

        // A sensor with no reading must not enter history as a real 0 — that would put a fake
        // dip into every chart that includes it. Metrics where 0 is a real state (load, network
        // throughput) still record it, but only when the sensor actually reported Good.
        void Add(MetricKind metric, double value, MetricQuality quality = MetricQuality.Good)
        {
            if (MetricReadings.HasReading(metric, value, quality))
            {
                samples.Add(Sample(metric, value, timestamp));
            }
        }

        Add(MetricKind.CpuTemperature, snapshot.Cpu.TemperatureCelsius);
        Add(MetricKind.CpuPackagePower, snapshot.Cpu.PackagePowerWatts);
        Add(MetricKind.CpuUtilisation, snapshot.Cpu.UtilisationPercent, snapshot.Cpu.UtilisationQuality);
        Add(MetricKind.CpuClockSpeed, snapshot.Cpu.ClockSpeedMhz);
        Add(MetricKind.CpuVoltage, snapshot.Cpu.CoreVoltage);
        Add(MetricKind.GpuTemperature, snapshot.Gpu.TemperatureCelsius);
        Add(MetricKind.GpuHotspotTemperature, snapshot.Gpu.HotspotTemperatureCelsius);
        Add(MetricKind.GpuUtilisation, snapshot.Gpu.UtilisationPercent, snapshot.Gpu.UtilisationQuality);
        Add(MetricKind.GpuPowerDraw, snapshot.Gpu.PowerDrawWatts);
        Add(MetricKind.GpuVramUsage, snapshot.Gpu.VramUsedMb);

        // Used bytes and utilisation are both 0 when the total is unknown (MemoryInfo derives
        // UtilisationPercent from them), so neither memory metric is a reading in that poll.
        if (snapshot.Memory.TotalBytes > 0)
        {
            Add(MetricKind.RamUsedBytes, snapshot.Memory.UsedBytes);
            Add(MetricKind.RamUtilisationPercent, snapshot.Memory.UtilisationPercent);
        }

        Add(MetricKind.NetworkUploadKbps, snapshot.Network.UploadKbps);
        Add(MetricKind.NetworkDownloadKbps, snapshot.Network.DownloadKbps);
        Add(MetricKind.NetworkLatencyMs, snapshot.Network.LatencyMs);

        return historyRepository.InsertAsync(samples, ct);
    }

    public Task<IReadOnlyList<SensorSample>> QueryAsync(
        MetricKind metric,
        DateTimeOffset fromUtc,
        DateTimeOffset toUtc,
        HistoryResolution resolution,
        CancellationToken ct = default)
        => historyRepository.QueryAsync(metric, fromUtc, toUtc, resolution, ct);

    public Task PurgeOlderThanAsync(TimeSpan age, CancellationToken ct = default)
        => historyRepository.PurgeOlderThanAsync(DateTimeOffset.UtcNow - age, ct);

    private static SensorSample Sample(MetricKind metric, double value, DateTimeOffset timestamp) => new()
    {
        Metric = metric,
        Value = value,
        TimestampUtc = timestamp
    };
}

using AetherControl.Core.Enums;
using AetherControl.Core.Models;
using AetherControl.Data;
using AetherControl.Data.Repositories;
using AetherControl.Services.History;
using Microsoft.Data.Sqlite;

namespace AetherControl.Tests;

public class HistoryServiceTests : IDisposable
{
    private readonly string _dbPath;
    private readonly HistoryRepository _repository;
    private readonly HistoryService _service;

    public HistoryServiceTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"aethercontrol-history-test-{Guid.NewGuid():N}.db");
        _repository = new HistoryRepository(new SqliteConnectionFactory(_dbPath));
        _service = new HistoryService(_repository);
    }

    [Fact]
    public async Task RecordAsync_SkipsAbsentSensors_AndKeepsRealZeros()
    {
        var now = DateTimeOffset.UtcNow;
        var snapshot = new HardwareSnapshot
        {
            TimestampUtc = now,
            Cpu = new CpuInfo { TemperatureCelsius = 0, UtilisationPercent = 42 },
            Gpu = new GpuInfo { TemperatureCelsius = 55 },
            Memory = new MemoryInfo { UsedBytes = 8_000_000_000, TotalBytes = 16_000_000_000 },
            Network = new NetworkInfo { DownloadKbps = 0, LatencyMs = 0 }
        };

        await _service.RecordAsync(snapshot);

        Assert.Empty(await QueryAsync(MetricKind.CpuTemperature, now));
        Assert.Equal(55, Assert.Single(await QueryAsync(MetricKind.GpuTemperature, now)).Value);
        Assert.Equal(42, Assert.Single(await QueryAsync(MetricKind.CpuUtilisation, now)).Value);
        Assert.Equal(8_000_000_000, Assert.Single(await QueryAsync(MetricKind.RamUsedBytes, now)).Value);
        Assert.Equal(50, Assert.Single(await QueryAsync(MetricKind.RamUtilisationPercent, now)).Value, 3);
        Assert.Equal(0, Assert.Single(await QueryAsync(MetricKind.NetworkDownloadKbps, now)).Value);
        Assert.Empty(await QueryAsync(MetricKind.NetworkLatencyMs, now));
    }

    [Fact]
    public async Task RecordAsync_DoesNotRecordMissingLoad_ButKeepsARealZero()
    {
        var now = DateTimeOffset.UtcNow;
        var snapshot = new HardwareSnapshot
        {
            TimestampUtc = now,
            Cpu = new CpuInfo { UtilisationPercent = 0, UtilisationQuality = MetricQuality.Unsupported },
            Gpu = new GpuInfo { UtilisationPercent = 0, UtilisationQuality = MetricQuality.Good }
        };

        await _service.RecordAsync(snapshot);

        // Missing load is a gap, not a 0% dip; a real measured 0 is still a reading.
        Assert.Empty(await QueryAsync(MetricKind.CpuUtilisation, now));
        Assert.Equal(0, Assert.Single(await QueryAsync(MetricKind.GpuUtilisation, now)).Value);
    }

    [Fact]
    public async Task RecordAsync_SkipsMemoryMetrics_WhenTotalIsUnknown()
    {
        var now = DateTimeOffset.UtcNow;
        var snapshot = new HardwareSnapshot
        {
            TimestampUtc = now,
            Memory = new MemoryInfo { UsedBytes = 0, TotalBytes = 0 }
        };

        await _service.RecordAsync(snapshot);

        Assert.Empty(await QueryAsync(MetricKind.RamUsedBytes, now));
        Assert.Empty(await QueryAsync(MetricKind.RamUtilisationPercent, now));
    }

    private Task<IReadOnlyList<SensorSample>> QueryAsync(MetricKind metric, DateTimeOffset now) =>
        _repository.QueryAsync(metric, now.AddHours(-1), now.AddHours(1), HistoryResolution.Raw);

    public void Dispose()
    {
        // Microsoft.Data.Sqlite pools connections by connection string, so the native handle
        // can outlive the SqliteConnection's own Dispose — clear the pool first or the temp
        // file is still locked when we try to delete it here.
        SqliteConnection.ClearAllPools();

        foreach (var path in new[] { _dbPath, _dbPath + "-wal", _dbPath + "-shm" })
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}

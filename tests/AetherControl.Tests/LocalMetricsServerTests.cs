using System.Net;
using AetherControl.Core.Events;
using AetherControl.Core.Interfaces;
using AetherControl.Core.Models;
using AetherControl.Services.Metrics;
using Microsoft.Extensions.Logging.Abstractions;

namespace AetherControl.Tests;

/// <summary>
/// End-to-end checks for the optional loopback API: a real <c>HttpListener</c> on a random port,
/// a real HTTP GET, and a clean stop. The formatter tests pin the payload; these pin the wiring
/// (routes, status codes, port release) that a unit test on the formatter cannot see.
/// </summary>
public sealed class LocalMetricsServerTests
{
    private sealed class FakeMonitor : IHardwareMonitorService
    {
        public HardwareSnapshot? LatestSnapshot { get; set; }
#pragma warning disable CS0067 // the server reads LatestSnapshot; nothing needs to raise this
        public event EventHandler<SensorsUpdatedEventArgs>? SnapshotUpdated;
#pragma warning restore CS0067
        public void Start(TimeSpan pollingInterval) { }
        public void Stop() { }
        public void SetPollingInterval(TimeSpan interval) { }
        public void Dispose() { }
    }

    private static LocalMetricsServer StartOnAFreePort(FakeMonitor monitor)
    {
        var server = new LocalMetricsServer(monitor, NullLogger<LocalMetricsServer>.Instance);
        // A fixed port could be held by a developer's own instance or another test run.
        for (var attempt = 0; attempt < 10 && !server.IsRunning; attempt++)
        {
            server.Apply(true, Random.Shared.Next(20000, 60000));
        }

        return server;
    }

    [Fact]
    public async Task ServesMetricsAndJson_AndStopsCleanly()
    {
        var monitor = new FakeMonitor
        {
            LatestSnapshot = new HardwareSnapshot
            {
                Cpu = new CpuInfo { TemperatureCelsius = 52.5 },
                Gpu = new GpuInfo { TemperatureCelsius = 61, HotspotTemperatureCelsius = 78 }
            }
        };

        using var server = StartOnAFreePort(monitor);
        Assert.True(server.IsRunning, server.StatusMessage);
        var port = server.Port;

        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        var metrics = await http.GetStringAsync($"http://127.0.0.1:{port}/metrics");
        Assert.Contains("aether_cpu_temperature_celsius 52.5", metrics);
        Assert.Contains("aether_gpu_hotspot_temperature_celsius 78", metrics);

        var json = await http.GetStringAsync($"http://127.0.0.1:{port}/api/v1/snapshot");
        Assert.Contains("\"temperatureC\":52.5", json);

        using var missing = await http.GetAsync($"http://127.0.0.1:{port}/nope");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        server.Stop();
        Assert.False(server.IsRunning);
    }

    [Fact]
    public void ReapplyingTheSamePort_DoesNotDropTheListener()
    {
        var monitor = new FakeMonitor { LatestSnapshot = new HardwareSnapshot() };
        using var server = StartOnAFreePort(monitor);
        Assert.True(server.IsRunning, server.StatusMessage);
        var port = server.Port;

        // Every Settings save calls Apply; an unrelated save must not briefly take the API offline.
        server.Apply(true, port);

        Assert.True(server.IsRunning);
        Assert.Equal(port, server.Port);
        Assert.Contains(port.ToString(), server.StatusMessage);
    }
}

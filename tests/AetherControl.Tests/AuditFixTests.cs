using AetherControl.Core.Alerts;
using AetherControl.Core.Charts;
using AetherControl.Core.Enums;
using AetherControl.Core.Interfaces;
using AetherControl.Core.Models;
using AetherControl.Services.Infrastructure;
using AetherControl.Services.Optimisation;
using AetherControl.Services.Rgb;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Win32;

namespace AetherControl.Tests;

public sealed class AuditFixTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("aether-audit-").FullName;

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private static readonly DateTimeOffset T0 = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);

    private static NamedSensorValue[] Fan(double rpm) => [new() { Name = "Fan #2", Value = rpm }];

    [Fact]
    public void FanStop_FiresOnce_AfterTheStopIsConfirmed()
    {
        var monitor = new FanStopMonitor();
        Assert.Empty(monitor.Update(Fan(900), T0));
        Assert.Empty(monitor.Update(Fan(0), T0.AddSeconds(1)));
        Assert.Equal(["Fan #2"], monitor.Update(Fan(0), T0.AddSeconds(17)));
        Assert.Empty(monitor.Update(Fan(0), T0.AddSeconds(60)));

        monitor.Update(Fan(900), T0.AddSeconds(61)); // spinning again re-arms it
        monitor.Update(Fan(0), T0.AddSeconds(62));
        Assert.Single(monitor.Update(Fan(0), T0.AddSeconds(80)));
    }

    [Fact]
    public void FanStop_IgnoresEmptyHeadersAndSingleBadReads()
    {
        var monitor = new FanStopMonitor();
        Assert.Empty(monitor.Update(Fan(0), T0)); // never spun: nothing plugged in
        Assert.Empty(monitor.Update(Fan(0), T0.AddMinutes(5)));

        monitor.Update(Fan(900), T0.AddMinutes(6));
        monitor.Update(Fan(0), T0.AddMinutes(6).AddSeconds(1));
        monitor.Update(Fan(900), T0.AddMinutes(6).AddSeconds(2));
        Assert.Empty(monitor.Update(Fan(0), T0.AddMinutes(7)));
    }

    // Locations as Win32_StartupCommand reported them on the test rig, 2026-12-21.
    [Theory]
    [InlineData(@"HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Run", "HKEY_LOCAL_MACHINE", @"StartupApproved\Run")]
    [InlineData(@"HKLM\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Run", "HKEY_LOCAL_MACHINE", @"StartupApproved\Run32")]
    [InlineData(@"HKU\S-1-5-18\SOFTWARE\Microsoft\Windows\CurrentVersion\Run", "HKEY_USERS", @"StartupApproved\Run")]
    [InlineData("Startup", "HKEY_CURRENT_USER", @"StartupApproved\StartupFolder")]
    [InlineData("Common Startup", "HKEY_LOCAL_MACHINE", @"StartupApproved\StartupFolder")]
    public void StartupApproval_UsesTheHiveTheEntryLivesIn(string location, string hive, string keySuffix)
    {
        var (actualHive, keyPath, _) = StartupAnalysisService.ApprovalLocation(location);
        Assert.Equal(hive, actualHive.Name);
        Assert.EndsWith(keySuffix, keyPath, StringComparison.Ordinal);
        Assert.Equal(location.Contains("S-1-5-18"), keyPath.StartsWith(@"S-1-5-18\", StringComparison.Ordinal));
    }

    [Fact]
    public void StartupApproval_FlagsMatchWindows()
    {
        Assert.True(StartupAnalysisService.IsEnabledFlag(0x02));
        Assert.True(StartupAnalysisService.IsEnabledFlag(0x06)); // SecurityHealth on the test rig
        Assert.False(StartupAnalysisService.IsEnabledFlag(0x03));
        Assert.Equal(new byte[] { 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, StartupAnalysisService.ApprovalValue(true, T0.UtcDateTime));
        var disabled = StartupAnalysisService.ApprovalValue(false, T0.UtcDateTime);
        Assert.Equal(3, disabled[0]);
        Assert.Equal(T0.UtcDateTime, DateTime.FromFileTimeUtc(BitConverter.ToInt64(disabled, 4)));
    }

    private sealed class FakeOptimisation : IOptimisationService
    {
        public List<bool> Applied { get; } = [];
        public bool IsGamingProfileActive => Applied.LastOrDefault();
        public Task<OptimisationResult> ApplyGamingProfileAsync(bool enable, CancellationToken ct = default)
        {
            Applied.Add(enable);
            return Task.FromResult(new OptimisationResult { Success = true });
        }

        public IReadOnlyList<OptimisationTaskDescriptor> GetAvailableTasks() => [];
        public Task<OptimisationResult> RunAsync(string taskId, bool createRestorePoint, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<StartupEntry>> GetStartupEntriesAsync(CancellationToken ct = default) => throw new NotSupportedException();
        public Task SetStartupEntryEnabledAsync(StartupEntry entry, bool enabled, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<CleanupLocationPreview>> ScanCleanupLocationsAsync(CancellationToken ct = default) => throw new NotSupportedException();
        public Task<OptimisationResult> CleanLocationsAsync(IReadOnlyList<string> paths, CancellationToken ct = default) => throw new NotSupportedException();
    }

    private sealed class FakeRgb : IRgbService
    {
        public List<string> Shown { get; } = [];
        public Task ShowTemporaryColorAsync(byte r, byte g, byte b) { Shown.Add($"{r:X2}{g:X2}{b:X2}"); return Task.CompletedTask; }
        public Task EndTemporaryColorAsync() { Shown.Add("saved"); return Task.CompletedTask; }
        public Task ReleaseAsync() => Task.CompletedTask;
        public int Brightness => 100;
        public bool RestoreAtStartup { get; set; }
        public Task<IReadOnlyList<RgbDeviceInfo>> DiscoverDevicesAsync(CancellationToken ct = default) => throw new NotSupportedException();
        public Task SetColorAsync(string deviceId, byte r, byte g, byte b, CancellationToken ct = default) => throw new NotSupportedException();
        public Task SetBrightnessAsync(int percent, CancellationToken ct = default) => throw new NotSupportedException();
        public Task RestoreAsync(CancellationToken ct = default) => throw new NotSupportedException();
        public Task SetEffectAsync(string deviceId, string effectName, CancellationToken ct = default) => throw new NotSupportedException();
        public Task SaveToDeviceAsync(string deviceId, CancellationToken ct = default) => throw new NotSupportedException();
        public bool IsAuraSyncInstalled() => false;
        public void LaunchAuraSync() { }
    }

    [Fact]
    public async Task GameLighting_ShowsWhileTheGameRuns_ThenPutsTheSavedLightingBack()
    {
        var rgb = new FakeRgb();
        var path = Path.Combine(_dir, "games.json");
        var service = new GameProfileService(new FakeOptimisation(), rgb, NullLogger<GameProfileService>.Instance, path);
        await service.AddProfileAsync("Plain", "plain.exe");
        await service.AddProfileAsync("Red game", "red.exe");
        await service.SetLightingAsync(service.GetProfiles().Single(p => p.Name == "Red game").Id, "Red");

        service.Apply(new HashSet<string> { "plain" }); // keeps lighting: nothing is sent
        service.Apply(new HashSet<string> { "plain", "red" });
        service.Apply(new HashSet<string> { "plain", "red" }); // still running: not sent again
        service.Apply(new HashSet<string> { "plain" });
        service.Apply(new HashSet<string> { "red" });
        service.Dispose(); // the app closes mid-game

        Assert.Equal(["FF2D2D", "saved", "FF2D2D", "saved"], rgb.Shown);
        var reloaded = new GameProfileService(new FakeOptimisation(), rgb, NullLogger<GameProfileService>.Instance, path);
        Assert.Equal("Red", reloaded.GetProfiles().Single(p => p.Name == "Red game").Lighting);
    }

    [Theory]
    [InlineData("disable")]
    [InlineData("remove")]
    [InlineData("exit")]
    public async Task GameProfile_RevertsWhenItsEntryGoesAwayMidGame(string how)
    {
        var optimisation = new FakeOptimisation();
        var service = new GameProfileService(optimisation, new FakeRgb(), NullLogger<GameProfileService>.Instance, Path.Combine(_dir, "games.json"));
        await service.AddProfileAsync("Game", "game.exe");
        var id = service.GetProfiles().Single().Id;
        var running = new HashSet<string> { "game" };
        service.Apply(running);
        Assert.Equal([true], optimisation.Applied);

        switch (how)
        {
            case "disable": await service.SetEnabledAsync(id, false); service.Apply(running); break;
            case "remove": await service.RemoveProfileAsync(id); service.Apply(running); break;
            default: service.Dispose(); break;
        }

        Assert.Equal([true, false], optimisation.Applied);
    }

    [Fact]
    public void JsonFile_ReplacesAtomically_AndKeepsACorruptFile()
    {
        var path = Path.Combine(_dir, "sub", "settings.json");
        Assert.True(JsonFile.Save(path, new List<int> { 1 }));
        Assert.True(JsonFile.Save(path, new List<int> { 2 }));
        Assert.Equal([2], JsonFile.Load<List<int>>(path)!);
        Assert.False(File.Exists(path + ".tmp"));

        File.WriteAllText(path, "[1,");
        Assert.Null(JsonFile.Load<List<int>>(path));
        Assert.Equal("[1,", File.ReadAllText(path + ".corrupt"));
    }

    [Fact]
    public void Lighting_RemembersPerDevice()
    {
        var path = Path.Combine(_dir, "lighting.json");
        var store = new LightingSettingsStore(path);
        store.For("a").Color = "FF0000";
        store.Current.Brightness = 40;
        store.Save();

        var reloaded = new LightingSettingsStore(path);
        Assert.Equal("FF0000", reloaded.For("a").Color);
        Assert.Equal(40, reloaded.Current.Brightness);
        Assert.False(reloaded.Current.RestoreAtStartup);
    }

    [Fact]
    public void HistoryCsv_UsesDisplayUnitsAndInvariantNumbers()
    {
        var previous = Thread.CurrentThread.CurrentCulture;
        Thread.CurrentThread.CurrentCulture = new("de-DE");
        try
        {
            var download = HistoryMetrics.All.Single(m => m.Kind == MetricKind.NetworkDownloadKbps);
            var csv = HistoryMetrics.ToCsv(download, [new SensorSample { Metric = download.Kind, TimestampUtc = T0, Value = 1500 }]);
            Assert.Equal("time_utc,Download (Mbps)\r\n2026-12-21T12:00:00Z,1.5\r\n", csv);
        }
        finally
        {
            Thread.CurrentThread.CurrentCulture = previous;
        }
    }
}

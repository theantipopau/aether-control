using AetherControl.Core.Events;
using AetherControl.Core.Fans;
using AetherControl.Core.Interfaces;
using AetherControl.Core.Models;
using AetherControl.Services.Optimisation;
using Microsoft.Extensions.Logging.Abstractions;

namespace AetherControl.Tests;

public sealed class FanCurveControllerTests : IDisposable
{
    private sealed class FakeFanControl : IFanControlService
    {
        public bool IsSoftwareControlSafe { get; set; } = true;
        public List<FanControlChannel> Channels { get; } = [];
        public List<(string Id, int Percent)> Writes { get; } = [];
        public int ResetAllCount { get; private set; }

        public bool IsConflictingVendorSoftwareRunning() => false;
        public IReadOnlyList<string> RunningConflictingSoftware() => [];
        public bool ChannelsRead { get; private set; }
        public Action? OnGetChannels { get; set; }
        public IReadOnlyList<FanControlChannel> GetChannels()
        {
            ChannelsRead = true;
            OnGetChannels?.Invoke();
            return Channels.ToList();
        }


        public void SetPercent(string channelId, int percent) => Writes.Add((channelId, percent));
        public List<string> Resets { get; } = [];
        public void ResetToAutomatic(string channelId) => Resets.Add(channelId);
        public void ResetAllToAutomatic() => ResetAllCount++;
    }

    private sealed class FakeMonitor : IHardwareMonitorService
    {
        public HardwareSnapshot? LatestSnapshot { get; private set; }
        public event EventHandler<SensorsUpdatedEventArgs>? SnapshotUpdated;

        public void Publish(double cpuTempC, double gpuTempC = 0)
        {
            var snapshot = new HardwareSnapshot
            {
                Cpu = new CpuInfo { TemperatureCelsius = cpuTempC },
                Gpu = new GpuInfo { TemperatureCelsius = gpuTempC }
            };
            LatestSnapshot = snapshot;
            SnapshotUpdated?.Invoke(this, new SensorsUpdatedEventArgs(snapshot));
        }

        public void Start(TimeSpan pollingInterval) { }
        public void Stop() { }
        public void SetPollingInterval(TimeSpan interval) { }
        public void Dispose() { }
    }

    private static FanCurve TestCurve() => new("Test",
    [
        new FanCurvePoint(40, 20),
        new FanCurvePoint(80, 100)
    ]);

    private sealed class FakeClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private readonly string _settingsPath = Path.Combine(Path.GetTempPath(), $"aether-fan-{Guid.NewGuid():N}.json");
    private readonly FakeClock _clock = new();
    private readonly FakeFanControl _fans = new();
    private readonly FakeMonitor _monitor = new();
    private readonly List<FanCurveController> _controllers = [];

    private FanCurveController Create()
    {
        var controller = new FanCurveController(_fans, _monitor, NullLogger<FanCurveController>.Instance,
            new FanCurveSettingsStore(_settingsPath), _clock);
        _controllers.Add(controller);
        return controller;
    }

    public void Dispose()
    {
        foreach (var controller in _controllers)
        {
            controller.Dispose();
        }

        File.Delete(_settingsPath);
    }

    private void AddChannel(string id = "ch1", double currentPercent = 20) =>
        _fans.Channels.Add(new FanControlChannel { Id = id, Name = "Fan", CurrentPercent = currentPercent });

    [Fact]
    public void EachHeader_FollowsItsOwnChoice_AndAPumpIsLeftToTheBios()
    {
        AddChannel("case");
        AddChannel("quiet");
        AddChannel("bios");
        _fans.Channels.Add(new FanControlChannel { Id = "pump", Name = "AIO Pump" });
        var settings = new FanCurveSettingsStore(_settingsPath);
        settings.SaveChannelChoice("quiet", "Silent");
        settings.SaveChannelChoice("bios", FanCurveSettingsStore.LeaveOnBios);
        var controller = Create(); // reads the choices back from the file
        controller.Start(TestCurve());

        _monitor.Publish(60);

        var silent = settings.Curves.Single(c => c.Name == "Silent").Evaluate(60);
        Assert.NotEqual(60, silent);
        Assert.Equal([("case", 60), ("quiet", silent)], _fans.Writes.OrderBy(w => w.Id).ToArray());
    }

    [Fact]
    public void HeaderMovedToTheBiosWhileACurveRuns_IsHandedBack()
    {
        AddChannel();
        var settings = new FanCurveSettingsStore(_settingsPath);
        using var controller = new FanCurveController(_fans, _monitor, NullLogger<FanCurveController>.Instance, settings, _clock);
        controller.Start(TestCurve());
        _monitor.Publish(60);
        _fans.Channels[0].IsSoftwareControlled = true;

        settings.SaveChannelChoice("ch1", FanCurveSettingsStore.LeaveOnBios);
        controller.ReloadChannelChoices();
        _monitor.Publish(80);

        Assert.Equal(["ch1"], _fans.Resets);
        Assert.Single(_fans.Writes); // the 60 from before, nothing since
    }

    [Fact]
    public void HotSnapshot_WritesInterpolatedTarget()
    {
        AddChannel();
        var controller = Create();
        controller.Start(TestCurve());

        _monitor.Publish(60); // halfway (40,20)→(80,100) → 60

        Assert.Contains(("ch1", 60), _fans.Writes);
    }

    [Fact]
    public void GpuSource_UsesGpuTemperature_NotCpuTemperature()
    {
        AddChannel(currentPercent: 20);
        var controller = Create();
        controller.Start(TestCurve(), FanCurveSource.Gpu);

        // CPU 90 would ask for 100%; GPU 60 evaluates to 60% on this curve.
        _monitor.Publish(90, 60);

        Assert.Equal(FanCurveSource.Gpu, controller.ActiveSource);
        Assert.Contains(("ch1", 60), _fans.Writes);
    }

    [Fact]
    public void CpuSource_IgnoresAHotGpu()
    {
        AddChannel(currentPercent: 20);
        var controller = Create();
        controller.Start(TestCurve(), FanCurveSource.Cpu);

        _monitor.Publish(60, 90);

        Assert.Contains(("ch1", 60), _fans.Writes);
    }

    [Fact]
    public void GpuSource_WithNoGpuSensor_NeverDrivesFans()
    {
        AddChannel(currentPercent: 20);
        var controller = Create();
        controller.Start(TestCurve(), FanCurveSource.Gpu);

        _monitor.Publish(90, 0);

        Assert.Empty(_fans.Writes);
    }

    [Fact]
    public void SubStepWobble_DoesNotRewrite()
    {
        AddChannel();
        var controller = Create();
        controller.Start(TestCurve());

        _monitor.Publish(60); // 60 %
        _monitor.Publish(61); // 62 % — inside the 5pp gate

        Assert.Equal([("ch1", 60)], _fans.Writes);
    }

    [Fact]
    public void MissingTemperature_NeverDrivesFans()
    {
        AddChannel();
        var controller = Create();
        controller.Start(TestCurve());

        _monitor.Publish(0);

        Assert.Empty(_fans.Writes);
    }

    [Fact]
    public void FirstTick_TakesTheChannelOver_EvenWhenBiosIsAlreadyClose()
    {
        // Within the gate of the target, but the BIOS owns it and can move it at any time.
        AddChannel(currentPercent: 58);
        Create().Start(TestCurve());

        _monitor.Publish(60);

        Assert.Equal([("ch1", 60)], _fans.Writes);
    }

    [Fact]
    public void Endpoints_AreReached_FromInsideTheGate()
    {
        AddChannel();
        Create().Start(TestCurve());

        _monitor.Publish(78); // 96 %
        _monitor.Publish(80); // 100 %, only 4 points away
        _monitor.Publish(41); // 22 %
        _monitor.Publish(40); // 20 %

        Assert.Equal([96, 100, 22, 20], _fans.Writes.Select(x => x.Percent));
    }

    [Fact]
    public void HottestSource_FollowsWhicheverIsHotter()
    {
        AddChannel();
        Create().Start(TestCurve(), FanCurveSource.Hottest);

        _monitor.Publish(50, 70);
        _monitor.Publish(80, 60);

        Assert.Equal([80, 100], _fans.Writes.Select(x => x.Percent));
    }

    [Fact]
    public void LostReading_HandsFansToBios_ThenResumes()
    {
        AddChannel();
        var controller = Create();
        controller.Start(TestCurve());
        _monitor.Publish(60);

        _monitor.Publish(0);
        _clock.Now += FanCurveController.FailsafeDelay - TimeSpan.FromSeconds(1);
        _monitor.Publish(0);
        Assert.Equal(0, _fans.ResetAllCount); // a short dropout changes nothing

        _clock.Now += TimeSpan.FromSeconds(1);
        _monitor.Publish(0);
        _monitor.Publish(0);
        Assert.Equal(1, _fans.ResetAllCount); // once, not on every poll
        Assert.True(controller.IsFailsafeActive);

        _monitor.Publish(60);
        Assert.False(controller.IsFailsafeActive);
        Assert.Equal([("ch1", 60), ("ch1", 60)], _fans.Writes); // taken back from the BIOS
    }

    [Fact]
    public void RunningCurve_ResumesNextLaunch_ButAStoppedOneDoesNot()
    {
        AddChannel();
        var first = Create();
        first.Start(FanCurvePresets.Silent, FanCurveSource.Gpu);
        first.Dispose(); // app exit, not a user stop

        var second = Create();
        second.Resume();
        Assert.Equal("Silent", second.ActiveCurve?.Name);
        Assert.Equal(FanCurveSource.Gpu, second.ActiveSource);

        second.Stop();
        var third = Create();
        third.Resume();
        Assert.Null(third.ActiveCurve);
    }

    [Fact]
    public void Start_NeverCallsTheHardware_OnTheCallersThread()
    {
        // The poll thread holds the hardware lock and then wants the controller's lock; a Start
        // that held the controller's lock while reading channels deadlocked against it.
        AddChannel();
        _fans.OnGetChannels = () => throw new InvalidOperationException("hardware touched");

        Create().Start(TestCurve());

        Assert.False(_fans.ChannelsRead);
    }

    [Fact]
    public void CustomCurve_IsClampedToTheFloor_AndSurvivesABadFile()
    {
        var store = new FanCurveSettingsStore(_settingsPath);
        store.SaveCustom([new FanCurvePoint(30, 5), new FanCurvePoint(90, 100)]);
        Assert.Equal(20, new FanCurveSettingsStore(_settingsPath).Custom.Evaluate(30));

        File.WriteAllText(_settingsPath, "{ half a file");
        Assert.Equal(100, new FanCurveSettingsStore(_settingsPath).Custom.Evaluate(90));
        Assert.True(File.Exists(_settingsPath + ".corrupt"));
        File.Delete(_settingsPath + ".corrupt");
    }

    [Fact]
    public void UnsafeControl_NeverDrivesFans()
    {
        AddChannel();
        _fans.IsSoftwareControlSafe = false;
        var controller = Create();
        controller.Start(TestCurve());

        _monitor.Publish(90);

        Assert.Empty(_fans.Writes);
    }

    [Fact]
    public void InactiveController_IgnoresSnapshots()
    {
        AddChannel();
        Create(); // never started

        _monitor.Publish(90);

        Assert.Empty(_fans.Writes);
    }

    [Fact]
    public void Stop_ResetsToAutomatic_AndStopsDriving()
    {
        AddChannel();
        var controller = Create();
        controller.Start(TestCurve());
        controller.Stop();

        Assert.Equal(1, _fans.ResetAllCount);
        _fans.Writes.Clear();
        _monitor.Publish(90);

        Assert.Empty(_fans.Writes);
    }

    [Fact]
    public void Dispose_Unsubscribes_AndResetsToAutomatic()
    {
        AddChannel();
        var controller = Create();
        controller.Start(TestCurve());
        controller.Dispose();

        Assert.Equal(1, _fans.ResetAllCount);
        _monitor.Publish(90);

        Assert.Empty(_fans.Writes);
    }
}

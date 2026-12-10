using AetherControl.Core.Alerts;

namespace AetherControl.Tests;

public class TemperatureAlertGateTests
{
    [Fact]
    public void FiresOnce_PerCrossing()
    {
        var gate = new TemperatureAlertGate();

        Assert.True(gate.Update(86, 85));
        Assert.False(gate.Update(90, 85));
    }

    [Fact]
    public void ReArms_OnlyAfterHysteresis()
    {
        var gate = new TemperatureAlertGate();

        Assert.True(gate.Update(86, 85));
        Assert.False(gate.Update(82, 85)); // within the 5 °C band — still tripped
        Assert.False(gate.Update(90, 85)); // still tripped — no second alert
        Assert.False(gate.Update(80, 85)); // exactly 5 °C below re-arms, without firing
        Assert.True(gate.Update(90, 85));
    }

    [Fact]
    public void MissingReading_DoesNotReArmOrFire()
    {
        var gate = new TemperatureAlertGate();

        Assert.True(gate.Update(86, 85));
        Assert.False(gate.Update(0, 85));       // absent sensor, not a cool reading
        Assert.False(gate.Update(double.NaN, 85));
        Assert.False(gate.Update(90, 85));      // dropout did not re-arm the alert
        Assert.False(gate.Update(80, 85));      // a real cool reading does re-arm
        Assert.True(gate.Update(90, 85));
    }

    [Fact]
    public void MissingReading_NeverFires()
    {
        var gate = new TemperatureAlertGate();

        Assert.False(gate.Update(0, 85));
        Assert.False(gate.Update(double.NaN, 85));
        Assert.False(gate.Update(-1, 85));
    }
}

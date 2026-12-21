using AetherControl.Core.Lighting;
using AetherControl.Services.Rgb;

namespace AetherControl.Tests;

public class CorsairBragiTests
{
    [Fact]
    public void Colors_ArePlanar_AfterAnEightByteHeader()
    {
        var report = BragiPackets.Colors(0x08, [(1, 2, 3), (4, 5, 6)]);

        Assert.Equal(65, report.Length);
        Assert.Equal(new byte[] { 0, 0x08, 0x06, 0x00, 6, 0, 0, 0, 1, 4, 2, 5, 3, 6, 0 }, report[..15]);
    }

    [Fact]
    public void ControlReports_MatchTheProtocol()
    {
        Assert.Equal(new byte[] { 0, 0x09, 0x01, 0x03, 0x00, 0x02 }, BragiPackets.SetMode(0x09, BragiPackets.SoftwareMode)[..6]);
        Assert.Equal(new byte[] { 0, 0x08, 0x0D, 0x00, 0x01 }, BragiPackets.OpenLighting(0x08)[..5]);
        Assert.Equal(new byte[] { 0, 0x08, 0x05, 0x01, 0x00 }, BragiPackets.CloseLighting(0x08)[..5]);
    }

    [Fact]
    public void EveryModel_FitsOneReport()
    {
        foreach (var model in BragiPackets.Models.Values)
        {
            Assert.Equal(65, BragiPackets.Colors(model.Target, new (byte, byte, byte)[model.LedCount]).Length);
        }
    }

    [Fact]
    public void Effects_UseTheColourAndTheBrightness()
    {
        Assert.All(LightingEffects.Frame("Static", (200, 100, 50), 3, 7, 50), led => Assert.Equal(((byte)100, (byte)50, (byte)25), led));
        Assert.Equal(((byte)200, (byte)100, (byte)50), LightingEffects.Frame("Breathing", (200, 100, 50), 1, 0, 100)[0]);
        Assert.Equal(((byte)0, (byte)0, (byte)0), LightingEffects.Frame("Breathing", (200, 100, 50), 1, 2, 100)[0]);
        Assert.Equal(6, LightingEffects.Frame("Wave", default, 6, 0, 100).Distinct().Count());
        Assert.Single(LightingEffects.Frame("Spectrum", default, 6, 1, 100).Distinct());
        Assert.All(LightingEffects.Frame("Wave", default, 6, 3, 0), led => Assert.Equal(((byte)0, (byte)0, (byte)0), led));
    }
}

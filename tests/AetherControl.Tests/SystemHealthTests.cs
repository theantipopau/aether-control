using AetherControl.Core.Health;

namespace AetherControl.Tests;

public class SystemHealthTests
{
    [Fact]
    public void NoReadings_IsUnknown_NotNormal()
    {
        var result = SystemHealth.Evaluate(0, 0, 50, motherboardStale: false);
        Assert.Equal(HealthLevel.Unknown, result.Level);
    }

    [Fact]
    public void AllBelowThresholds_IsNormal()
    {
        var result = SystemHealth.Evaluate(61, 45, 60, motherboardStale: false);
        Assert.Equal(HealthLevel.Normal, result.Level);
        Assert.DoesNotContain("stale", result.Detail, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void WorstReadingWins_AndIsListedFirst()
    {
        var result = SystemHealth.Evaluate(90, 76, 60, motherboardStale: false);
        Assert.Equal(HealthLevel.Critical, result.Level);
        Assert.StartsWith("CPU at 90", result.Detail);
        Assert.Contains("GPU at 76", result.Detail);
    }

    [Fact]
    public void HighRam_IsWarning()
    {
        // Matches the screenshot case: RAM 77% is fine, 85% is a warning.
        Assert.Equal(HealthLevel.Normal, SystemHealth.Evaluate(61, 45, 77, false).Level);
        Assert.Equal(HealthLevel.Warning, SystemHealth.Evaluate(61, 45, 85, false).Level);
    }

    [Fact]
    public void WarningTitle_DescribesTemperature_NotWorkload()
    {
        // The old title was "Under load" at 75 °C, which described the workload rather than the
        // thermal state the warning was actually about.
        var result = SystemHealth.Evaluate(80, 45, 60, motherboardStale: false);

        Assert.Equal(HealthLevel.Warning, result.Level);
        Assert.Equal("Warm", result.Title);
    }

    [Fact]
    public void StaleMotherboard_IsMentioned_WithoutChangingLevel()
    {
        var result = SystemHealth.Evaluate(61, 45, 60, motherboardStale: true);
        Assert.Equal(HealthLevel.Normal, result.Level);
        Assert.Contains("stale", result.Detail, StringComparison.OrdinalIgnoreCase);
        // Regression (screenshot 2026-10-26: CPU 82, GPU 51, RAM 84, stale): the issue list ran
        // straight into the stale sentence ("84% used Motherboard sensors").
        Assert.DoesNotContain("used Motherboard", SystemHealth.Evaluate(82, 51, 84, motherboardStale: true).Detail);
        // The headline must not read as fully healthy while half the data is old.
        Assert.Contains("stale", result.Title, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void MissingGpuTemp_StillEvaluatesCpu()
    {
        Assert.Equal(HealthLevel.Warning, SystemHealth.Evaluate(80, 0, 40, false).Level);
    }

    [Fact]
    public void OneMissingTemperature_DoesNotClaimAllReadingsNormal()
    {
        // The dashboard passes NaN for an absent sensor. A clean verdict must name what was not
        // measured instead of claiming both temperatures were within range.
        var result = SystemHealth.Evaluate(61, double.NaN, 60, motherboardStale: false);

        Assert.Equal(HealthLevel.Normal, result.Level);
        Assert.Equal("Known readings normal", result.Title);
        Assert.Contains("Not reported: GPU temperature", result.Detail);
    }

    [Fact]
    public void MissingMemory_IsNamedAsNotReported()
    {
        var result = SystemHealth.Evaluate(61, 45, double.NaN, motherboardStale: false);

        Assert.Equal(HealthLevel.Normal, result.Level);
        Assert.Contains("Not reported: memory usage", result.Detail);
    }
}

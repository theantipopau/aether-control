using AetherControl.Core.Fans;
using AetherControl.Services.Infrastructure;

namespace AetherControl.Services.Optimisation;

public sealed class FanCurveSettings
{
    /// <summary>Name of the curve to resume at startup; null while the BIOS has the fans.</summary>
    public string? ActiveCurve { get; set; }
    public FanCurveSource Source { get; set; }
    public List<FanCurvePoint> CustomPoints { get; set; } = [];
}

/// <summary>
/// Remembers the running fan curve and the user's custom one. Without it every restart silently put
/// the fans back on the BIOS curve, which matters once no vendor utility is setting them either.
/// </summary>
public sealed class FanCurveSettingsStore
{
    public const string CustomName = "Custom";
    private const int MinPercent = 20; // the same floor HardwareMonitorService.SetPercent enforces

    /// <summary>The editor offers one slider per temperature here, so points can never be out of order.</summary>
    public static IReadOnlyList<int> EditorTemperatures { get; } = [30, 40, 50, 60, 70, 80, 90];

    private readonly string _path;
    private readonly FanCurveSettings _settings;

    public FanCurveSettingsStore(string? path = null)
    {
        _path = path ?? JsonFile.InAppData("fan-curve.json");
        _settings = JsonFile.Load<FanCurveSettings>(_path) ?? new FanCurveSettings();
    }

    public FanCurveSource Source => _settings.Source;

    public FanCurve Custom
    {
        get
        {
            try
            {
                return new FanCurve(CustomName, _settings.CustomPoints.Select(p => p with { Percent = Math.Clamp(p.Percent, MinPercent, 100) }));
            }
            catch (Exception ex) when (ex is ArgumentException or NullReferenceException)
            {
                // Never edited, or a hand-edited file: start from Balanced.
                return new FanCurve(CustomName, EditorTemperatures.Select(t => new FanCurvePoint(t, FanCurvePresets.Balanced.Evaluate(t))));
            }
        }
    }

    public IReadOnlyList<FanCurve> Curves => [.. FanCurvePresets.All, Custom];

    /// <summary>The curve to resume, or null when none was running (or its name is unknown).</summary>
    public FanCurve? Active => _settings.ActiveCurve is { } name ? Curves.FirstOrDefault(c => c.Name == name) : null;

    public void SaveCustom(IEnumerable<FanCurvePoint> points)
    {
        _settings.CustomPoints = [.. points];
        JsonFile.Save(_path, _settings);
    }

    public void SaveActive(string? curveName, FanCurveSource source)
    {
        _settings.ActiveCurve = curveName;
        _settings.Source = source;
        JsonFile.Save(_path, _settings);
    }
}

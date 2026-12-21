using AetherControl.Core.Fans;
using AetherControl.Services.Infrastructure;

namespace AetherControl.Services.Optimisation;

public sealed class FanCurveSettings
{
    /// <summary>Name of the curve to resume at startup; null while the BIOS has the fans.</summary>
    public string? ActiveCurve { get; set; }
    public FanCurveSource Source { get; set; }
    public List<FanCurvePoint> CustomPoints { get; set; } = [];
    /// <summary>Per fan header: a curve name, <see cref="FanCurveSettingsStore.FollowMain"/> or
    /// <see cref="FanCurveSettingsStore.LeaveOnBios"/>. Absent means nobody has chosen.</summary>
    public Dictionary<string, string> Channels { get; set; } = [];
}

/// <summary>
/// Remembers the running fan curve and the user's custom one. Without it every restart silently put
/// the fans back on the BIOS curve, which matters once no vendor utility is setting them either.
/// </summary>
public sealed class FanCurveSettingsStore
{
    public const string CustomName = "Custom";
    public const string FollowMain = "Main curve";
    public const string LeaveOnBios = "Leave on BIOS";
    private const int MinPercent = 20; // the same floor HardwareMonitorService.SetPercent enforces

    /// <summary>The editor offers one slider per temperature here, so points can never be out of order.</summary>
    public static IReadOnlyList<int> EditorTemperatures { get; } = [30, 40, 50, 60, 70, 80, 90];

    private readonly string _path;
    private readonly FanCurveSettings _settings;

    public FanCurveSettingsStore(string? path = null)
    {
        _path = path ?? JsonFile.InAppData("fan-curve.json");
        _settings = JsonFile.Load<FanCurveSettings>(_path) ?? new FanCurveSettings();
        _settings.Channels ??= [];
    }

    public IReadOnlyList<string> ChannelOptions => [FollowMain, LeaveOnBios, .. Curves.Select(c => c.Name)];

    /// <summary>What a header does while a curve runs. Until someone chooses, a header named as a pump
    /// stays with the BIOS: slowing a pump with the case fans can overheat the CPU.</summary>
    public string ChannelChoice(string channelId, string channelName) =>
        _settings.Channels.TryGetValue(channelId, out var choice) ? choice
        : channelName.Contains("pump", StringComparison.OrdinalIgnoreCase) ? LeaveOnBios
        : FollowMain;

    public void SaveChannelChoice(string channelId, string choice)
    {
        // Replaced, not edited: the poll thread reads this dictionary while the page writes it.
        _settings.Channels = new Dictionary<string, string>(_settings.Channels) { [channelId] = choice };
        JsonFile.Save(_path, _settings);
    }

    /// <summary>The curve a header follows while <paramref name="main"/> runs, or null for the BIOS.</summary>
    public FanCurve? CurveFor(string channelId, string channelName, FanCurve main) => ChannelChoice(channelId, channelName) switch
    {
        LeaveOnBios => null,
        FollowMain => main,
        var name => Curves.FirstOrDefault(c => c.Name == name) ?? main
    };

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

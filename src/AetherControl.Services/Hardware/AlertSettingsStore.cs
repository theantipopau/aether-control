using AetherControl.Services.Infrastructure;

namespace AetherControl.Services.Hardware;

public sealed class AlertSettings
{
    public bool Enabled { get; set; } = true;
    public double CpuTemperatureThreshold { get; set; } = 85;
    public double GpuTemperatureThreshold { get; set; } = 85;
    /// <summary>Warn when a case-fan header that was spinning reads 0 RPM.</summary>
    public bool FanStopEnabled { get; set; } = true;
}

/// <summary>
/// Persists temperature-alert thresholds. A separate small JSON file rather than a column on
/// <c>AppSettings</c>/the SQLite schema — same reasoning as <see cref="FanLabelStore"/>: this is
/// simple key-value state that doesn't need a relational shape, and avoids a schema migration
/// for two numbers and a bool.
/// </summary>
public sealed class AlertSettingsStore
{
    private readonly string _path = JsonFile.InAppData("alert-settings.json");

    public AlertSettingsStore() => Current = JsonFile.Load<AlertSettings>(_path) ?? new AlertSettings();

    public AlertSettings Current { get; private set; }

    public void Save(AlertSettings settings)
    {
        Current = settings;
        JsonFile.Save(_path, settings);
    }
}

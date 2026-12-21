using AetherControl.Services.Infrastructure;

namespace AetherControl.Services.Metrics;

public sealed class MetricsServerSettings
{
    /// <summary>Opt-in: an open port is a real change to the machine's surface, even loopback-only.</summary>
    public bool Enabled { get; set; }

    public int Port { get; set; } = LocalMetricsServer.DefaultPort;
}

/// <summary>
/// Persists the local monitoring API switch. A small JSON file like
/// <see cref="Hardware.ThermalAuraSettingsStore"/>, not an <c>AppSettings</c> column — two values do
/// not need a schema migration.
/// </summary>
public sealed class MetricsServerSettingsStore
{
    private readonly string _path = JsonFile.InAppData("metrics-server-settings.json");

    public MetricsServerSettingsStore()
    {
        Current = JsonFile.Load<MetricsServerSettings>(_path) ?? new MetricsServerSettings();
        if (Current.Port is < 1024 or > 65535)
        {
            // Keep the saved switch even if an old/hand-edited file has a bad port.
            Current.Port = LocalMetricsServer.DefaultPort;
        }
    }

    public MetricsServerSettings Current { get; private set; }

    public void Save(MetricsServerSettings settings)
    {
        Current = settings;
        JsonFile.Save(_path, settings);
    }
}

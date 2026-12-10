using System.Text.Json;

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
    private readonly string _path;
    private MetricsServerSettings _settings;

    public MetricsServerSettingsStore()
    {
        var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Aether Control");
        Directory.CreateDirectory(dir);
        _path = Path.Combine(dir, "metrics-server-settings.json");
        _settings = Load();
    }

    public MetricsServerSettings Current => _settings;

    public void Save(MetricsServerSettings settings)
    {
        _settings = settings;
        try
        {
            File.WriteAllText(_path, JsonSerializer.Serialize(settings));
        }
        catch
        {
            // Non-critical — the listener still applies for this session.
        }
    }

    private MetricsServerSettings Load()
    {
        try
        {
            if (File.Exists(_path))
            {
                var json = File.ReadAllText(_path);
                var loaded = JsonSerializer.Deserialize<MetricsServerSettings>(json);
                if (loaded is not null)
                {
                    // Keep the saved switch even if an old/hand-edited file has a bad port.
                    loaded.Port = loaded.Port is >= 1024 and <= 65535
                        ? loaded.Port
                        : LocalMetricsServer.DefaultPort;
                    return loaded;
                }
            }
        }
        catch
        {
            // Corrupt or unreadable — defaults rather than crash the app over this.
        }

        return new MetricsServerSettings();
    }
}

using System.Text.Json;
using AetherControl.Core.Interfaces;
using AetherControl.Core.Models;
using AetherControl.Data.Repositories;

namespace AetherControl.Services.Settings;

public sealed class SettingsService(SettingsRepository settingsRepository) : ISettingsService
{
    private const int CurrentConfigurationVersion = 1;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        // Hand-edited exports are a real support case; do not require exact casing.
        PropertyNameCaseInsensitive = true
    };

    public AppSettings Current { get; private set; } = new();

    public event EventHandler<AppSettings>? SettingsChanged;

    public async Task InitializeAsync(CancellationToken ct = default)
    {
        // One normalisation point for the row on disk. The repository already falls back from
        // unknown enum names, but ranges and the log-level spelling are checked here.
        Current = AppSettingsSanitizer.Normalize(await settingsRepository.GetAsync(ct).ConfigureAwait(false));
    }

    public async Task SaveAsync(AppSettings settings, CancellationToken ct = default)
    {
        var safe = AppSettingsSanitizer.Normalize(settings);
        await settingsRepository.SaveAsync(safe, ct).ConfigureAwait(false);
        Current = safe;
        SettingsChanged?.Invoke(this, safe);
    }

    public Task<IReadOnlyList<TrayMetricPreference>> GetTrayMetricPreferencesAsync(CancellationToken ct = default)
        => settingsRepository.GetTrayMetricPreferencesAsync(ct);

    public Task SaveTrayMetricPreferencesAsync(IReadOnlyList<TrayMetricPreference> preferences, CancellationToken ct = default)
        => settingsRepository.SaveTrayMetricPreferencesAsync(
            AppSettingsSanitizer.NormalizeTrayPreferences(preferences), ct);

    public async Task<string> ExportConfigurationAsync(CancellationToken ct = default)
    {
        var trayPreferences = await settingsRepository.GetTrayMetricPreferencesAsync(ct).ConfigureAwait(false);
        var export = new ConfigurationExport
        {
            Version = CurrentConfigurationVersion,
            Settings = Current,
            TrayMetrics = trayPreferences
        };
        return JsonSerializer.Serialize(export, JsonOptions);
    }

    public async Task ImportConfigurationAsync(string json, CancellationToken ct = default)
    {
        var import = JsonSerializer.Deserialize<ConfigurationExport>(json, JsonOptions)
            ?? throw new InvalidOperationException("Configuration file is empty or malformed.");

        if (import.Version > CurrentConfigurationVersion)
        {
            // Fail loudly instead of guessing at fields this build does not know. Silently
            // dropping a newer profile is worse than asking the user to update first.
            throw new InvalidOperationException(
                "This configuration was made by a newer version of Aether Control. Update Aether Control, then import again.");
        }

        if (import.Settings is null)
        {
            throw new InvalidOperationException("Configuration file has no settings to import.");
        }

        await SaveAsync(import.Settings, ct).ConfigureAwait(false);

        if (import.TrayMetrics is not null)
        {
            await SaveTrayMetricPreferencesAsync(import.TrayMetrics, ct).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// The exported shape. It is a class (not a record) so an export from before versioning —
    /// which has no <c>Version</c> property — still gets <see cref="CurrentConfigurationVersion"/>
    /// from the initialiser instead of 0 or a constructor failure.
    /// </summary>
    private sealed class ConfigurationExport
    {
        public int Version { get; set; } = CurrentConfigurationVersion;
        public AppSettings? Settings { get; set; }
        public IReadOnlyList<TrayMetricPreference>? TrayMetrics { get; set; }
    }
}

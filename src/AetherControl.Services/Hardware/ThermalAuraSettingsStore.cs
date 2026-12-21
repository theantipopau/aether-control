using AetherControl.Services.Infrastructure;

namespace AetherControl.Services.Hardware;

public sealed class ThermalAuraSettings
{
    /// <summary>Main window ambient glow. Default on — it is subtle by design.</summary>
    public bool MainGlowEnabled { get; set; } = true;
    /// <summary>Portrait Mode glow. Default off — an always-on panel pays GPU cost per frame.</summary>
    public bool PortraitGlowEnabled { get; set; }
}

/// <summary>
/// Persists the Thermal Aura toggles. A small JSON file like <see cref="AlertSettingsStore"/>,
/// not an <c>AppSettings</c> column — same reasoning: two bools don't need a schema migration.
/// </summary>
public sealed class ThermalAuraSettingsStore
{
    private readonly string _path = JsonFile.InAppData("thermal-aura-settings.json");

    public ThermalAuraSettingsStore() => Current = JsonFile.Load<ThermalAuraSettings>(_path) ?? new ThermalAuraSettings();

    public ThermalAuraSettings Current { get; private set; }

    public void Save(ThermalAuraSettings settings)
    {
        Current = settings;
        JsonFile.Save(_path, settings);
    }
}

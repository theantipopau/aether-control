using AetherControl.Services.Infrastructure;

namespace AetherControl.Services.Rgb;

/// <summary>Last lighting chosen for one device. The colour is kept alongside an effect because
/// effects such as Breathing run in the last colour.</summary>
public sealed class DeviceLighting
{
    public string? Color { get; set; } // RRGGBB
    public string? Effect { get; set; }
}

public sealed class LightingSettings
{
    public int Brightness { get; set; } = 100;
    /// <summary>Off by default: re-sending means writing to USB devices at every launch.</summary>
    public bool RestoreAtStartup { get; set; }
    public Dictionary<string, DeviceLighting> Devices { get; set; } = [];
}

/// <summary>Remembers the last lighting so it can be sent again at startup. Colours aren't stored on
/// the devices themselves (see <see cref="AsusAuraUsbService"/>), so a reboot loses them otherwise.</summary>
public sealed class LightingSettingsStore
{
    private readonly string _path;

    public LightingSettingsStore(string? path = null)
    {
        _path = path ?? JsonFile.InAppData("lighting.json");
        Current = JsonFile.Load<LightingSettings>(_path) ?? new LightingSettings();
        Current.Brightness = Math.Clamp(Current.Brightness, 0, 100);
        Current.Devices ??= [];
    }

    public LightingSettings Current { get; }

    public DeviceLighting For(string deviceId) =>
        Current.Devices.TryGetValue(deviceId, out var saved) ? saved : Current.Devices[deviceId] = new DeviceLighting();

    public void Save() => JsonFile.Save(_path, Current);
}

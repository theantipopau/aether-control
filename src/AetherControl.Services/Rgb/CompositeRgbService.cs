using System.Collections.Concurrent;
using System.Globalization;
using AetherControl.Core.Enums;
using AetherControl.Core.Interfaces;
using AetherControl.Core.Models;
using Microsoft.Extensions.Logging;

namespace AetherControl.Services.Rgb;

/// <summary>
/// Merges every RGB backend Aether Control knows about behind the single <see cref="IRgbService"/>
/// contract the UI already binds to — OpenRGB (needs its server running), Matt's own direct-HID
/// Corsair implementation, and the native ASUS Aura motherboard controller (both need nothing
/// installed). Adding a backend means adding a case here, not touching <c>RgbViewModel</c>/<c>RgbPage</c>.
/// </summary>
public sealed class CompositeRgbService(OpenRgbService openRgb, CorsairHidDirectService corsairDirect, AsusAuraUsbService asusAura,
    LightingSettingsStore lighting, ILogger<CompositeRgbService> logger) : IRgbService
{
    private readonly ConcurrentDictionary<string, RgbBackend> _deviceBackends = new();

    public async Task<IReadOnlyList<RgbDeviceInfo>> DiscoverDevicesAsync(CancellationToken ct = default)
    {
        _deviceBackends.Clear();
        ApplyBrightness();

        var openRgbDevices = await openRgb.DiscoverDevicesAsync(ct).ConfigureAwait(false);
        var corsairDevices = await corsairDirect.DiscoverDevicesAsync().ConfigureAwait(false);
        var auraDevices = await asusAura.DiscoverDevicesAsync().ConfigureAwait(false);

        var all = new List<RgbDeviceInfo>(openRgbDevices.Count + corsairDevices.Count + auraDevices.Count);
        all.AddRange(auraDevices);
        all.AddRange(corsairDevices);
        all.AddRange(openRgbDevices);

        foreach (var device in all)
        {
            _deviceBackends[device.Id] = device.Backend;
        }

        return all;
    }

    private RgbBackend BackendOf(string deviceId) => _deviceBackends.GetValueOrDefault(deviceId);

    public async Task SetColorAsync(string deviceId, byte r, byte g, byte b, CancellationToken ct = default)
    {
        // Remembered first: a sleeping mouse refuses it now but should still get it at the next start.
        var saved = lighting.For(deviceId);
        (saved.Color, saved.Effect) = ($"{r:X2}{g:X2}{b:X2}", null);
        lighting.Save();
        await SendColorAsync(deviceId, r, g, b, ct).ConfigureAwait(false);
    }

    public async Task SetEffectAsync(string deviceId, string effectName, CancellationToken ct = default)
    {
        lighting.For(deviceId).Effect = effectName;
        lighting.Save();
        await SendEffectAsync(deviceId, effectName, ct).ConfigureAwait(false);
    }

    private Task SendColorAsync(string deviceId, byte r, byte g, byte b, CancellationToken ct) => BackendOf(deviceId) switch
    {
        RgbBackend.CorsairDirect => corsairDirect.SetColorAsync(deviceId, r, g, b),
        RgbBackend.AsusAuraDirect => asusAura.SetColorAsync(deviceId, r, g, b),
        _ => openRgb.SetColorAsync(deviceId, r, g, b, ct)
    };

    private Task SendEffectAsync(string deviceId, string effectName, CancellationToken ct) => BackendOf(deviceId) switch
    {
        RgbBackend.CorsairDirect => corsairDirect.SetEffectAsync(deviceId, effectName),
        RgbBackend.AsusAuraDirect => asusAura.SetEffectAsync(deviceId, effectName),
        _ => openRgb.SetEffectAsync(deviceId, effectName, ct)
    };

    public int Brightness => lighting.Current.Brightness;

    public async Task SetBrightnessAsync(int percent, CancellationToken ct = default)
    {
        lighting.Current.Brightness = Math.Clamp(percent, 0, 100);
        lighting.Save();
        ApplyBrightness();
        await ResendAsync(ct).ConfigureAwait(false);
    }

    private void ApplyBrightness()
    {
        openRgb.SetBrightness(Brightness);
        corsairDirect.SetBrightness(Brightness);
        asusAura.SetBrightness(Brightness);
    }

    public bool RestoreAtStartup
    {
        get => lighting.Current.RestoreAtStartup;
        set
        {
            lighting.Current.RestoreAtStartup = value;
            lighting.Save();
        }
    }

    public async Task RestoreAsync(CancellationToken ct = default)
    {
        try
        {
            await DiscoverDevicesAsync(ct).ConfigureAwait(false);
            await ResendAsync(ct).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Couldn't re-send the saved lighting");
        }
    }

    /// <summary>Sends each present device its saved lighting. One device failing doesn't stop the
    /// others; the first failure is rethrown at the end so the caller can report it.</summary>
    // ponytail: OpenRGB ids are its list positions, so adding a device there can shift which one gets
    // which colour. Key on the controller's name or serial if that turns up.
    private async Task ResendAsync(CancellationToken ct)
    {
        Exception? failure = null;
        foreach (var id in _deviceBackends.Keys)
        {
            if (!lighting.Current.Devices.TryGetValue(id, out var saved))
            {
                continue;
            }

            try
            {
                if (uint.TryParse(saved.Color, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var rgb))
                {
                    await SendColorAsync(id, (byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, ct).ConfigureAwait(false);
                }

                if (saved.Effect is { } effect)
                {
                    await SendEffectAsync(id, effect, ct).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                failure ??= ex;
            }
        }

        if (failure is not null)
        {
            throw new InvalidOperationException($"Not every device took the change: {failure.Message}", failure);
        }
    }

    public async Task ShowTemporaryColorAsync(byte r, byte g, byte b)
    {
        if (_deviceBackends.IsEmpty)
        {
            await DiscoverDevicesAsync().ConfigureAwait(false);
        }

        foreach (var id in _deviceBackends.Keys.Where(lighting.Current.Devices.ContainsKey))
        {
            try
            {
                await SendColorAsync(id, r, g, b, CancellationToken.None).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Couldn't show the game's colour on {Device}", id);
            }
        }
    }

    public async Task EndTemporaryColorAsync()
    {
        try
        {
            await ResendAsync(CancellationToken.None).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Couldn't put the saved lighting back after a game");
        }
    }

    public Task ReleaseAsync() => corsairDirect.ReleaseAsync();

    public Task SaveToDeviceAsync(string deviceId, CancellationToken ct = default) =>
        BackendOf(deviceId) == RgbBackend.AsusAuraDirect ? asusAura.SaveToDeviceAsync(deviceId) : Task.CompletedTask;

    public bool IsAuraSyncInstalled() => openRgb.IsAuraSyncInstalled();

    public void LaunchAuraSync() => openRgb.LaunchAuraSync();
}

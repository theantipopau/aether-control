using AetherControl.Core.Interfaces;
using AetherControl.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AetherControl.App.ViewModels;

public sealed partial class RgbViewModel : ObservableObject
{
    private readonly IRgbService _rgbService;
    private readonly bool _initialized;
    private CancellationTokenSource? _brightnessDebounce;

    [ObservableProperty] private IReadOnlyList<RgbDeviceInfo> devices = [];
    [ObservableProperty] private bool isScanning;
    [ObservableProperty] private bool auraSyncInstalled;
    [ObservableProperty] private double brightness;

    public bool RestoreAtStartup
    {
        get => _rgbService.RestoreAtStartup;
        set => _rgbService.RestoreAtStartup = value;
    }

    partial void OnBrightnessChanged(double value)
    {
        if (_initialized)
        {
            _brightnessDebounce?.Cancel();
            _brightnessDebounce = new CancellationTokenSource();
            _ = ApplyBrightnessAsync((int)value, _brightnessDebounce.Token);
        }
    }

    private async Task ApplyBrightnessAsync(int percent, CancellationToken ct)
    {
        try
        {
            await Task.Delay(300, ct); // a drag raises one change per step; send only where it ends
            await _rgbService.SetBrightnessAsync(percent, CancellationToken.None);
            StatusMessage = $"Brightness {percent}%. Effects that cycle colours by themselves ignore it.";
        }
        catch (OperationCanceledException)
        {
            // Superseded by a later step.
        }
        catch (Exception ex)
        {
            StatusMessage = $"Couldn't change the brightness: {ex.Message}";
        }
    }

    public RgbViewModel(IRgbService rgbService, IPeripheralDetectionService peripheralDetection)
    {
        _rgbService = rgbService;
        AuraSyncInstalled = _rgbService.IsAuraSyncInstalled();
        Brightness = _rgbService.Brightness;
        _initialized = true;
        // Detection (what's plugged in) and control (what OpenRGB can drive) are separate problems —
        // this surfaces detected hardware even for devices Aether Control can't yet control natively.
        DetectedPeripherals = peripheralDetection.Detect();
        _ = ScanAsync();
    }

    public IReadOnlyList<DetectedPeripheralInfo> DetectedPeripherals { get; }

    public bool HasDetectedPeripherals => DetectedPeripherals.Count > 0;

    [RelayCommand]
    private async Task ScanAsync()
    {
        IsScanning = true;
        try
        {
            var found = await _rgbService.DiscoverDevicesAsync();
            Devices = found.Count < 2 ? found :
            [
                new RgbDeviceInfo
                {
                    Name = "All devices",
                    IsAllDevices = true,
                    DeviceType = $"Sends the same lighting to all {found.Count} devices below",
                    SupportedModes = found.Select(d => d.SupportedModes.AsEnumerable()).Aggregate((a, b) => a.Intersect(b)).ToList()
                },
                .. found
            ];
        }
        finally
        {
            IsScanning = false;
        }
    }

    [ObservableProperty] private string statusMessage = string.Empty;

    /// <summary>Any colour from the swatch row or picker. Reports the backend's failure instead of
    /// claiming success on an exception — OpenRGB can drop a device between scan and write.</summary>
    public Task SetColorAsync(RgbDeviceInfo device, byte r, byte g, byte b) =>
        SendAsync(device, $"#{r:X2}{g:X2}{b:X2}", id => _rgbService.SetColorAsync(id, r, g, b));

    public Task SetEffectAsync(RgbDeviceInfo device, string effect) =>
        SendAsync(device, effect, id => _rgbService.SetEffectAsync(id, effect));

    /// <summary>One device, or every device for the "All devices" card. A device that fails is named
    /// and doesn't stop the others.</summary>
    private async Task SendAsync(RgbDeviceInfo device, string what, Func<string, Task> send)
    {
        var failures = new List<string>();
        foreach (var target in device.IsAllDevices ? Devices.Where(d => !d.IsAllDevices).ToList() : [device])
        {
            try
            {
                await send(target.Id);
            }
            catch (Exception ex)
            {
                failures.Add($"{target.Name} ({ex.Message})");
            }
        }

        // "Sent", not "set": the backends write without a read-back, so success is the write completing.
        StatusMessage = failures.Count == 0
            ? $"Sent {what} to {(device.IsAllDevices ? "all devices" : device.Name)}."
            : $"Couldn't send {what} to {string.Join(", ", failures)}.";
    }

    /// <summary>Writes the current lighting to the device's flash so it holds after a reboot with
    /// nothing running. A separate button, not automatic: flash has limited write cycles.</summary>
    public async Task SaveToDeviceAsync(RgbDeviceInfo device)
    {
        try
        {
            await _rgbService.SaveToDeviceAsync(device.Id);
            StatusMessage = $"Saved the current lighting to {device.Name}. It will hold after a restart.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Couldn't save to {device.Name}: {ex.Message}";
        }
    }

    [RelayCommand]
    private void LaunchAuraSync() => _rgbService.LaunchAuraSync();
}

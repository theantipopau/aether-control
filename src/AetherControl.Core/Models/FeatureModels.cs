using AetherControl.Core.Lighting;
using AetherControl.Core.Enums;

namespace AetherControl.Core.Models;

public sealed class PortraitLayoutDefinition
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public PortraitLayoutType Type { get; set; }
    public bool AlwaysOnTop { get; set; }
    public bool TransparentBackground { get; set; }
    public bool OledFriendly { get; set; }
    public int RefreshRateMs { get; set; } = 1000;
    public string WidgetLayoutJson { get; set; } = "[]";
    public bool IsBuiltIn { get; set; }
}

public sealed class RgbDeviceInfo
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public RgbBackend Backend { get; set; }
    public string DeviceType { get; set; } = string.Empty;
    /// <summary>Second line of the device card.</summary>
    public string Subtitle => IsAllDevices ? DeviceType : $"{DeviceType}  ·  {Backend}";
    /// <summary>The Lighting page's "All devices" card, which stands for every device rather than one.</summary>
    public bool IsAllDevices { get; set; }
    public int LedCount { get; set; }
    public IReadOnlyList<string> SupportedModes { get; set; } = [];
    /// <summary>Device can commit its current lighting to its own flash (survives reboots, no software).</summary>
    public bool CanSaveToDevice { get; set; }
    /// <summary>Something that will stop control working right now (e.g. vendor software owning the device); empty when none.</summary>
    public string Warning { get; set; } = string.Empty;
}

public sealed class DriverStatus
{
    public string Component { get; set; } = string.Empty;
    public string CurrentVersion { get; set; } = string.Empty;
    public string? RecommendedVersion { get; set; }
    public string? VendorPageUrl { get; set; }
    public bool UpdateAvailable => !string.IsNullOrEmpty(RecommendedVersion)
        && !string.Equals(RecommendedVersion, CurrentVersion, StringComparison.OrdinalIgnoreCase);
}

/// <summary>Result of an opt-in search for pending driver/firmware updates via the local
/// Windows Update agent. Listing only — Aether Control never downloads or installs anything
/// itself; the user reviews and installs through Windows.</summary>
public sealed class DriverUpdateCheck
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public IReadOnlyList<PendingDriverUpdate> Updates { get; set; } = [];
}

public sealed class PendingDriverUpdate
{
    public string Title { get; set; } = string.Empty;
    /// <summary>"Driver" or "Firmware" — whatever Windows Update classified the row as.</summary>
    public string Kind { get; set; } = "Driver";
    public string? SupportUrl { get; set; }
}

public sealed class OptimisationTaskDescriptor
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public OptimisationCategory Category { get; set; }
    public bool RequiresElevation { get; set; }
    public bool IsReversible { get; set; } = true;
}

public sealed class OptimisationResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public long? BytesReclaimed { get; set; }
    public string? RestorePointDescription { get; set; }
    public double? MemoryBeforeGb { get; set; }
    public double? MemoryAfterGb { get; set; }
    public int? ProcessesScanned { get; set; }
    public int? ProcessesTrimmed { get; set; }
}

public sealed class StartupEntry
{
    public string Name { get; set; } = string.Empty;
    public string Command { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public string ImpactEstimate { get; set; } = "Unknown";
    public bool IsEnabled { get; set; } = true;

    // Screen-reader label for the enable toggle. Computed here because the XAML
    // compiler rejects StringFormat on a {Binding} inside AutomationProperties.Name.
    public string ToggleAutomationName => $"Run {Name} at startup";
}

public sealed class SensorSample
{
    public long Id { get; set; }
    public DateTimeOffset TimestampUtc { get; set; }
    public MetricKind Metric { get; set; }
    public double Value { get; set; }
}

public sealed class TrayMetricPreference
{
    public MetricKind Metric { get; set; }
    public bool Enabled { get; set; }
    public int Order { get; set; }
}

public sealed class GameProfile
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string ExecutableName { get; set; } = string.Empty;
    public bool IsEnabled { get; set; } = true;
    public bool IsRunning { get; set; }
    /// <summary>One of <see cref="GameLighting.Names"/>: the colour to show while the game runs.</summary>
    public string Lighting { get; set; } = GameLighting.Unchanged;
    [System.Text.Json.Serialization.JsonIgnore]
    public IReadOnlyList<string> LightingOptions => GameLighting.Names;
    [System.Text.Json.Serialization.JsonIgnore]
    public string LightingAutomationName => $"Lighting while {Name} runs";
    [System.Text.Json.Serialization.JsonIgnore]
    public string EnabledAutomationName => $"Track {Name}";
    [System.Text.Json.Serialization.JsonIgnore]
    public string RemoveAutomationName => $"Remove {Name}";
}

// Record for the same reason as StorageDriveInfo (AetherControl.Core.Models.HardwareModels) — backs
// the Top Processes ItemsControls, same "recreated every poll" exposure via
// ObservableCollectionMergeExtensions.MergeFrom.
public sealed record ProcessUsageInfo
{
    public int Pid { get; init; }
    public string Name { get; init; } = string.Empty;
    public double CpuPercent { get; init; }
    public double GpuPercent { get; init; }
}

public sealed class CleanupLocationPreview
{
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public bool SafeToDeleteWhileRunning { get; set; }
}

public sealed class FanControlChannel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public double CurrentPercent { get; set; }
    public bool IsSoftwareControlled { get; set; }
    /// <summary>What this header does while a curve runs: one of <see cref="CurveOptions"/>.</summary>
    public string CurveChoice { get; set; } = string.Empty;
    public IReadOnlyList<string> CurveOptions { get; set; } = [];
    public string SliderAutomationName => $"{Name} speed percent";
    public string CurveAutomationName => $"{Name} while a curve runs";
    public string AutoAutomationName => $"Return {Name} to automatic control";
    public string RenameAutomationName => $"Rename {Name}";
}

public sealed class DetectedPeripheralInfo
{
    public string VendorName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int VendorId { get; set; }
    public int ProductId { get; set; }
    public string DeviceKind { get; set; } = string.Empty;
    public string IdLabel => $"VID_{VendorId:X4} · PID_{ProductId:X4}";
}

public sealed class AppSettings
{
    public ThemeMode Theme { get; set; } = ThemeMode.Dark;
    public AccentColor Accent { get; set; } = AccentColor.Cyan;
    public int DashboardRefreshMs { get; set; } = 1000;
    public bool StartWithWindows { get; set; }
    /// <summary>Off by default. A first launch must show the window so onboarding is visible;
    /// the old default hid a fresh install behind a tray icon.</summary>
    public bool StartMinimisedToTray { get; set; }
    public bool MinimiseToTrayOnClose { get; set; } = true;
    public int HistoryRetentionDays { get; set; } = 90;
    public bool LoggingEnabled { get; set; } = true;
    public string LogLevel { get; set; } = "Information";
    /// <summary>Opt-in; off by default so the app makes no network call the user didn't ask for.</summary>
    public bool CheckForUpdatesOnStartup { get; set; }
    /// <summary>First-run welcome dialog. Default false so existing installs see it once after upgrade.</summary>
    public bool HasSeenOnboarding { get; set; }
    /// <summary>Portrait Mode skin id ("Default", "OledBlack", "Midnight"). Default keeps the current look.</summary>
    public string PortraitSkin { get; set; } = "Default";
    /// <summary>Send board temperatures and fan RPM to the RTSS on-screen display. Opt-in.</summary>
    public bool RtssOverlayEnabled { get; set; }

    /// <summary>Ask a public service for the machine's public IP. Opt-in and off by default:
    /// it is the only reading that leaves the PC and no sensor needs it.</summary>
    public bool ShowPublicIp { get; set; }
}

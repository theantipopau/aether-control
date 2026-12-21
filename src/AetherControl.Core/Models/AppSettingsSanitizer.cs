using AetherControl.Core.Enums;

namespace AetherControl.Core.Models;

/// <summary>
/// One rule for values that arrive from three different places: the SQLite row, an imported
/// JSON file, and the Settings page. The page clamps its own NumberBoxes, but a hand-edited
/// import bypassed those limits — a negative refresh could throw when the hardware timer was
/// created, and an unknown enum string used to throw during startup. Normalising here means
/// every caller gets the same safe values instead of each UI control remembering its own range.
/// </summary>
public static class AppSettingsSanitizer
{
    public const int MinRefreshMs = 250;
    public const int MaxRefreshMs = 10_000;
    public const int MinRetentionDays = 1;
    public const int MaxRetentionDays = 365;

    // Must stay in step with LoggingSettings.Apply's accepted names. A string is used here so
    // Core stays free of the logging package.
    private static readonly string[] LogLevels = ["Debug", "Information", "Warning", "Error"];

    public static AppSettings Normalize(AppSettings? settings)
    {
        settings ??= new AppSettings();

        var theme = Enum.IsDefined(settings.Theme) ? settings.Theme : ThemeMode.Dark;
        var accent = Enum.IsDefined(settings.Accent) ? settings.Accent : AccentColor.Cyan;
        var logLevel = LogLevels.FirstOrDefault(level =>
            string.Equals(level, settings.LogLevel, StringComparison.OrdinalIgnoreCase)) ?? "Information";
        var portraitSkin = string.IsNullOrWhiteSpace(settings.PortraitSkin) ? "Default" : settings.PortraitSkin.Trim();

        return new AppSettings
        {
            Theme = theme,
            Accent = accent,
            DashboardRefreshMs = Math.Clamp(settings.DashboardRefreshMs, MinRefreshMs, MaxRefreshMs),
            StartWithWindows = settings.StartWithWindows,
            StartMinimisedToTray = settings.StartMinimisedToTray,
            MinimiseToTrayOnClose = settings.MinimiseToTrayOnClose,
            HistoryRetentionDays = Math.Clamp(settings.HistoryRetentionDays, MinRetentionDays, MaxRetentionDays),
            LoggingEnabled = settings.LoggingEnabled,
            LogLevel = logLevel,
            CheckForUpdatesOnStartup = settings.CheckForUpdatesOnStartup,
            HasSeenOnboarding = settings.HasSeenOnboarding,
            PortraitSkin = portraitSkin,
            RtssOverlayEnabled = settings.RtssOverlayEnabled,
            ShowPublicIp = settings.ShowPublicIp
        };
    }

    /// <summary>Drops entries with an undefined metric and keeps the first row per metric.
    /// Order is preserved; an unknown enum number must not become a tray readout.</summary>
    public static IReadOnlyList<TrayMetricPreference> NormalizeTrayPreferences(
        IReadOnlyList<TrayMetricPreference>? preferences)
    {
        if (preferences is null)
        {
            return [];
        }

        var seen = new HashSet<MetricKind>();
        var normalized = new List<TrayMetricPreference>(preferences.Count);
        foreach (var preference in preferences)
        {
            if (!Enum.IsDefined(preference.Metric) || !seen.Add(preference.Metric))
            {
                continue;
            }

            normalized.Add(new TrayMetricPreference
            {
                Metric = preference.Metric,
                Enabled = preference.Enabled,
                Order = preference.Order
            });
        }

        return normalized;
    }
}

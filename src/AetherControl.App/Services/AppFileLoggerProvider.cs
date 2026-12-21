using Microsoft.Extensions.Logging;

namespace AetherControl.App.Services;

/// <summary>
/// Live-updated switches for <see cref="AppFileLoggerProvider"/>, set once from
/// <c>AppSettings.LoggingEnabled</c>/<c>LogLevel</c> after Settings loads (see <c>App.xaml.cs</c>)
/// and again whenever <c>SettingsViewModel.SaveAsync</c> runs — so toggling logging off/on or
/// changing the level takes effect immediately, without a restart.
/// </summary>
public static class LoggingSettings
{
    public static volatile bool Enabled = true;
    public static LogLevel MinLevel = LogLevel.Information;

    public static void Apply(bool enabled, string levelName)
    {
        Enabled = enabled;
        MinLevel = Enum.TryParse<LogLevel>(levelName, ignoreCase: true, out var level) ? level : LogLevel.Information;
    }
}

/// <summary>
/// Writes every <c>ILogger</c> call in the process to a plain daily rolling text file under
/// <c>%APPDATA%\Aether Control\logs\</c>. Genuinely needed, not decorative: <c>Host.CreateDefaultBuilder()</c>
/// sends unhandled log output to the Windows Application Event Log by default, but nothing in this
/// app had ever registered an actual logging provider — meaning every <c>_logger.LogWarning</c>/
/// <c>LogError</c> call throughout the codebase (there are many, e.g. every poll failure in
/// <c>HardwareMonitorService</c>) was effectively going nowhere a user could ever see without
/// attaching a debugger. Also makes real, at last, the <c>LoggingEnabled</c>/<c>LogLevel</c> Settings
/// controls, which were previously saved to the database and never read by anything.
/// </summary>
public sealed class AppFileLoggerProvider : ILoggerProvider
{
    private const int RetainDays = 14;
    // One day at most this size, plus one older .old.log generation of the same size.
    private const long MaxDailyBytes = 5 * 1024 * 1024;
    private readonly string _logDirectory;

    public AppFileLoggerProvider()
    {
        _logDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Aether Control", "logs");
        Directory.CreateDirectory(_logDirectory);
        PruneOldFiles();
    }

    public ILogger CreateLogger(string categoryName) => new AppFileLogger(categoryName, this);

    internal void Write(string categoryName, LogLevel level, string message, Exception? exception)
    {
        var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{level}] {categoryName}: {message}";
        if (exception is not null)
        {
            line += $"\n{exception}";
        }

        var path = Path.Combine(_logDirectory, $"aether-{DateTime.Now:yyyy-MM-dd}.log");
        Core.Diagnostics.BoundedLogFile.Append(path, line + "\n", MaxDailyBytes);
    }

    private void PruneOldFiles()
    {
        try
        {
            var cutoff = DateTime.Now.Date.AddDays(-RetainDays);
            foreach (var file in Directory.EnumerateFiles(_logDirectory, "aether-*.log"))
            {
                if (File.GetLastWriteTime(file) < cutoff)
                {
                    File.Delete(file);
                }
            }
        }
        catch
        {
            // Best-effort housekeeping only.
        }
    }

    public void Dispose()
    {
    }
}

file sealed class AppFileLogger(string categoryName, AppFileLoggerProvider provider) : ILogger
{
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    // Honest, so callers can skip building a message nobody will write.
    public bool IsEnabled(LogLevel logLevel) =>
        LoggingSettings.Enabled && logLevel != LogLevel.None && logLevel >= LoggingSettings.MinLevel;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (IsEnabled(logLevel))
        {
            provider.Write(categoryName, logLevel, formatter(state, exception), exception);
        }
    }
}

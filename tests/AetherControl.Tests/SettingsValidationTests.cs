using AetherControl.Core.Enums;
using AetherControl.Core.Models;
using AetherControl.Data;
using AetherControl.Data.Repositories;
using AetherControl.Services.Settings;
using Microsoft.Data.Sqlite;

namespace AetherControl.Tests;

/// <summary>
/// Settings are written by the app, by an imported file, and by hand. These tests pin the one
/// rule that keeps all three paths safe: values are clamped and invalid enum/log values fall back
/// to defaults instead of throwing during startup or feeding an invalid timer interval.
/// </summary>
public class SettingsValidationTests : IDisposable
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"aethercontrol-settings-{Guid.NewGuid():N}.db");

    [Fact]
    public void Normalize_ClampsRanges_AndFallsBackFromInvalidValues()
    {
        var settings = new AppSettings
        {
            Theme = (ThemeMode)999,
            Accent = (AccentColor)999,
            DashboardRefreshMs = 1,
            HistoryRetentionDays = 9_999,
            LogLevel = "NotALevel",
            PortraitSkin = "  ",
            StartMinimisedToTray = true,
            ShowPublicIp = true
        };

        var safe = AppSettingsSanitizer.Normalize(settings);

        Assert.Equal(ThemeMode.Dark, safe.Theme);
        Assert.Equal(AccentColor.Cyan, safe.Accent);
        Assert.Equal(AppSettingsSanitizer.MinRefreshMs, safe.DashboardRefreshMs);
        Assert.Equal(AppSettingsSanitizer.MaxRetentionDays, safe.HistoryRetentionDays);
        Assert.Equal("Information", safe.LogLevel);
        Assert.Equal("Default", safe.PortraitSkin);
        Assert.True(safe.StartMinimisedToTray);
        Assert.True(safe.ShowPublicIp);
    }

    [Fact]
    public void Normalize_KeepsValidValues_AndCanonicalisesLogLevel()
    {
        var settings = new AppSettings
        {
            Accent = AccentColor.Purple,
            DashboardRefreshMs = 2_000,
            HistoryRetentionDays = 30,
            LogLevel = "warning",
            PortraitSkin = "OledBlack",
            ShowPublicIp = true
        };

        var safe = AppSettingsSanitizer.Normalize(settings);

        Assert.Equal(AccentColor.Purple, safe.Accent);
        Assert.Equal(2_000, safe.DashboardRefreshMs);
        Assert.Equal(30, safe.HistoryRetentionDays);
        Assert.Equal("Warning", safe.LogLevel);
        Assert.Equal("OledBlack", safe.PortraitSkin);
        Assert.True(safe.ShowPublicIp);
    }

    [Fact]
    public async Task Import_ClampsBadValues_AndAppliesTheRest()
    {
        var service = new SettingsService(new SettingsRepository(new SqliteConnectionFactory(_dbPath)));
        await service.InitializeAsync();

        await service.ImportConfigurationAsync("""
            {
              "Version": 1,
              "Settings": {
                "Theme": 999,
                "Accent": 999,
                "DashboardRefreshMs": -500,
                "HistoryRetentionDays": 9999,
                "LogLevel": "nonsense",
                "StartMinimisedToTray": true,
                "ShowPublicIp": true
              }
            }
            """);

        Assert.Equal(ThemeMode.Dark, service.Current.Theme);
        Assert.Equal(AccentColor.Cyan, service.Current.Accent);
        Assert.Equal(AppSettingsSanitizer.MinRefreshMs, service.Current.DashboardRefreshMs);
        Assert.Equal(AppSettingsSanitizer.MaxRetentionDays, service.Current.HistoryRetentionDays);
        Assert.Equal("Information", service.Current.LogLevel);
        Assert.True(service.Current.StartMinimisedToTray);
        Assert.True(service.Current.ShowPublicIp);
    }

    [Fact]
    public async Task Import_AcceptsAnExportWithoutAVersion()
    {
        var service = new SettingsService(new SettingsRepository(new SqliteConnectionFactory(_dbPath)));
        await service.InitializeAsync();

        // Exports written before versioning have no Version property. They are still accepted.
        await service.ImportConfigurationAsync("""{"Settings":{"ShowPublicIp":true}}""");

        Assert.True(service.Current.ShowPublicIp);
    }

    [Fact]
    public async Task Export_ThenImport_RoundTripsSettings()
    {
        var service = new SettingsService(new SettingsRepository(new SqliteConnectionFactory(_dbPath)));
        await service.InitializeAsync();
        await service.SaveAsync(new AppSettings
        {
            Accent = AccentColor.Purple,
            DashboardRefreshMs = 2_000,
            ShowPublicIp = true
        });

        var json = await service.ExportConfigurationAsync();

        Assert.Contains("\"Version\": 1", json);
        await service.SaveAsync(new AppSettings()); // reset before importing the export
        await service.ImportConfigurationAsync(json);

        Assert.Equal(AccentColor.Purple, service.Current.Accent);
        Assert.Equal(2_000, service.Current.DashboardRefreshMs);
        Assert.True(service.Current.ShowPublicIp);
    }

    [Fact]
    public async Task Import_RejectsANewerConfigurationVersion()
    {
        var service = new SettingsService(new SettingsRepository(new SqliteConnectionFactory(_dbPath)));
        await service.InitializeAsync();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ImportConfigurationAsync("""{"Version":99,"Settings":{}}"""));

        Assert.Contains("newer version", error.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Load_UnknownStoredEnum_DoesNotThrow()
    {
        var factory = new SqliteConnectionFactory(_dbPath);
        await using (var connection = await factory.CreateConnectionAsync())
        {
            await using var command = connection.CreateCommand();
            command.CommandText = "UPDATE app_settings SET accent = 'NotAColour', log_level = 'Nonsense' WHERE id = 1;";
            await command.ExecuteNonQueryAsync();
        }

        SqliteConnection.ClearAllPools();
        var service = new SettingsService(new SettingsRepository(factory));
        await service.InitializeAsync();

        Assert.Equal(AccentColor.Cyan, service.Current.Accent);
        Assert.Equal("Information", service.Current.LogLevel);
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        foreach (var path in new[] { _dbPath, _dbPath + "-wal", _dbPath + "-shm" })
        {
            try { File.Delete(path); } catch { /* temp file — best effort */ }
        }
    }
}

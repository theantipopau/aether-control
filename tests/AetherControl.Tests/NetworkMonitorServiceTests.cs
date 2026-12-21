using AetherControl.Core.Interfaces;
using AetherControl.Core.Models;
using AetherControl.Services.Network;
using Microsoft.Extensions.DependencyInjection;

namespace AetherControl.Tests;

/// <summary>
/// The public IP lookup became opt-in by giving NetworkMonitorService a dependency on
/// ISettingsService. A missing registration would only show up as a startup failure on a real
/// machine, so this resolves the same typed-client registration the app uses.
/// </summary>
public class NetworkMonitorServiceTests
{
    [Fact]
    public void Resolves_WithSettings_FromTheContainer()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<ISettingsService>(new StubSettingsService());
        services.AddHttpClient<INetworkMonitorService, NetworkMonitorService>();

        using var provider = services.BuildServiceProvider();
        using var monitor = provider.GetRequiredService<INetworkMonitorService>();

        Assert.NotNull(monitor);
    }

    private sealed class StubSettingsService : ISettingsService
    {
        public AppSettings Current { get; } = new();

        public event EventHandler<AppSettings>? SettingsChanged
        {
            add { }
            remove { }
        }

        public Task InitializeAsync(CancellationToken ct = default) => Task.CompletedTask;

        public Task SaveAsync(AppSettings settings, CancellationToken ct = default) => Task.CompletedTask;

        public Task<IReadOnlyList<TrayMetricPreference>> GetTrayMetricPreferencesAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<TrayMetricPreference>>([]);

        public Task SaveTrayMetricPreferencesAsync(IReadOnlyList<TrayMetricPreference> preferences, CancellationToken ct = default) =>
            Task.CompletedTask;

        public Task<string> ExportConfigurationAsync(CancellationToken ct = default) =>
            Task.FromResult("{}");

        public Task ImportConfigurationAsync(string json, CancellationToken ct = default) => Task.CompletedTask;
    }
}

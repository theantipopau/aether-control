using System.Diagnostics;
using AetherControl.Core.Interfaces;
using AetherControl.Core.Lighting;
using AetherControl.Core.Models;
using AetherControl.Services.Infrastructure;
using Microsoft.Extensions.Logging;

namespace AetherControl.Services.Optimisation;

/// <summary>Ported in spirit from OmenCore's <c>GameProfileService</c>, but not its exact
/// mechanism — OmenCore uses a WMI process-start trace via a dedicated <c>ProcessMonitoringService</c>;
/// this uses a simple periodic <see cref="Process.GetProcesses"/> diff instead, matching the
/// technique <see cref="Processes.ProcessRankerService"/> already uses elsewhere in this codebase,
/// since a 3-second detection latency is more than good enough for "apply gaming profile" and
/// avoids a second process-watching mechanism in the same app.</summary>
public sealed class GameProfileService : IGameProfileService
{
    private static readonly TimeSpan ScanInterval = TimeSpan.FromSeconds(3);

    private readonly IOptimisationService _optimisationService;
    private readonly IRgbService _rgb;
    private readonly ILogger<GameProfileService> _logger;
    private readonly string _path;
    private readonly object _lock = new(); // the UI edits the list while the scan timer reads it
    private readonly List<GameProfile> _profiles;
    private readonly HashSet<string> _runningProfileIds = [];
    private Timer? _timer;
    private string? _shownLighting; // null: nothing of ours is showing
    private Task _lightingWork = Task.CompletedTask;

    public event EventHandler? ProfilesChanged;

    public GameProfileService(IOptimisationService optimisationService, IRgbService rgb, ILogger<GameProfileService> logger, string? path = null)
    {
        _optimisationService = optimisationService;
        _rgb = rgb;
        _logger = logger;
        _path = path ?? JsonFile.InAppData("game-profiles.json");
        _profiles = JsonFile.Load<List<GameProfile>>(_path) ?? [];
    }

    public void Start() => _timer ??= new Timer(_ => SafeScan(), null, TimeSpan.Zero, ScanInterval);

    public IReadOnlyList<GameProfile> GetProfiles()
    {
        lock (_lock)
        {
            return [.. _profiles];
        }
    }

    public Task AddProfileAsync(string name, string executableName, CancellationToken ct = default) =>
        Edit(() => _profiles.Add(new GameProfile { Name = name, ExecutableName = NormalizeExecutableName(executableName) }));

    public Task RemoveProfileAsync(string id, CancellationToken ct = default) =>
        Edit(() => _profiles.RemoveAll(p => p.Id == id));

    public Task SetEnabledAsync(string id, bool enabled, CancellationToken ct = default) =>
        Edit(() =>
        {
            if (_profiles.FirstOrDefault(p => p.Id == id) is { } profile)
            {
                profile.IsEnabled = enabled;
            }
        });

    public Task SetLightingAsync(string id, string lighting, CancellationToken ct = default) =>
        Edit(() =>
        {
            if (_profiles.FirstOrDefault(p => p.Id == id) is { } profile)
            {
                profile.Lighting = lighting;
            }
        });

    private Task Edit(Action change)
    {
        lock (_lock)
        {
            change();
            if (!JsonFile.Save(_path, _profiles))
            {
                _logger.LogWarning("Failed to save game profiles to {Path}", _path);
            }
        }

        ProfilesChanged?.Invoke(this, EventArgs.Empty);
        return Task.CompletedTask;
    }

    private void SafeScan()
    {
        try
        {
            Scan();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Game profile scan failed");
        }
    }

    private void Scan()
    {
        lock (_lock)
        {
            // Nothing to look for and nothing to revert: skip the process walk.
            if (_runningProfileIds.Count == 0 && !_profiles.Any(IsTracked))
            {
                return;
            }
        }

        var runningNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var process in Process.GetProcesses())
        {
            using (process)
            {
                try
                {
                    runningNames.Add(process.ProcessName);
                }
                catch
                {
                    // Access denied (protected system process) or already exited — skip.
                }
            }
        }

        Apply(runningNames);
    }

    private static bool IsTracked(GameProfile profile) => profile.IsEnabled && !string.IsNullOrWhiteSpace(profile.ExecutableName);

    /// <summary>Compares the running processes with the tracked games and switches the gaming profile.
    /// Disabling or removing a game's entry while it runs counts as that game closing: the scan used
    /// to stop once no entry was enabled, which left High Performance mode on for good.</summary>
    internal void Apply(IReadOnlySet<string> runningNames)
    {
        var nowRunning = new HashSet<string>();
        string? lighting = null;
        lock (_lock)
        {
            foreach (var profile in _profiles)
            {
                profile.IsRunning = IsTracked(profile) && runningNames.Contains(profile.ExecutableName);
                if (profile.IsRunning)
                {
                    nowRunning.Add(profile.Id);
                    // Two games at once: the first in the list that asks for a colour wins.
                    lighting ??= GameLighting.Find(profile.Lighting) is null ? null : profile.Lighting;
                }
            }
        }

        var wasAnyRunning = _runningProfileIds.Count > 0;
        var isAnyRunningNow = nowRunning.Count > 0;
        var changed = !nowRunning.SetEquals(_runningProfileIds);

        // Gaming Profile is a single on/off switch, not per-profile — apply it the moment the
        // *first* tracked game launches, revert it only once *every* tracked game has exited, so
        // two tracked games launched together don't fight over toggling it back off prematurely.
        if (!wasAnyRunning && isAnyRunningNow)
        {
            _ = _optimisationService.ApplyGamingProfileAsync(true);
            _logger.LogInformation("Game launch detected — Gaming Profile applied automatically");
        }
        else if (wasAnyRunning && !isAnyRunningNow)
        {
            _ = _optimisationService.ApplyGamingProfileAsync(false);
            _logger.LogInformation("All tracked games exited — Gaming Profile reverted automatically");
        }

        ShowLighting(lighting);

        _runningProfileIds.Clear();
        foreach (var id in nowRunning)
        {
            _runningProfileIds.Add(id);
        }

        if (changed)
        {
            ProfilesChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void ShowLighting(string? lighting)
    {
        if (lighting == _shownLighting)
        {
            return;
        }

        _shownLighting = lighting;
        // Queued behind the previous change, so a quick start and exit can't finish out of order.
        var previous = _lightingWork;
        _lightingWork = Task.Run(async () =>
        {
            await previous.ConfigureAwait(false);
            try
            {
                await (GameLighting.Find(lighting) is { } c ? _rgb.ShowTemporaryColorAsync(c.R, c.G, c.B) : _rgb.EndTemporaryColorAsync()).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Game lighting change failed");
            }
        });
    }

    private static string NormalizeExecutableName(string name)
    {
        var trimmed = name.Trim();
        return trimmed.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? trimmed[..^4] : trimmed;
    }

    public void Dispose()
    {
        _timer?.Dispose();
        ShowLighting(null);
        _lightingWork.Wait(TimeSpan.FromSeconds(2)); // the app is closing; a stuck device must not hold it
        if (_optimisationService.IsGamingProfileActive)
        {
            // The settings to go back to are only known to this process, so closing the app
            // without reverting would leave the power plan and Game Mode changed for good.
            _ = _optimisationService.ApplyGamingProfileAsync(false);
        }
    }
}

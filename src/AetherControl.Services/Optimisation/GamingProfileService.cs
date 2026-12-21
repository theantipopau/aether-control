using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;

namespace AetherControl.Services.Optimisation;

/// <summary>
/// The reversible half of "Gaming Optimisation": flips Windows' own Game Mode
/// toggle, switches to the High Performance power plan (remembering the prior
/// scheme so it can be restored), and raises the current foreground
/// application's process priority for the session. Nothing here is
/// permanent — disabling the profile puts every setting back exactly where
/// it was found.
/// </summary>
public sealed class GamingProfileService(ILogger<GamingProfileService> logger)
{
    private const string GameModeValue = "AutoGameModeEnabled";
    private const string GameBarKey = @"Software\Microsoft\GameBar";
    private static readonly Guid HighPerformancePlan = new("8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c");

    private Guid? _previousPowerPlan;
    private object? _previousGameMode; // null: the value didn't exist (Windows' default)
    private bool _applied;
    private int? _boostedProcessId;
    private ProcessPriorityClass? _previousPriority;

    /// <summary>True while there is something to put back, including after a partly failed
    /// <see cref="Enable"/>. Success alone used to decide this, so closing the app after a partial
    /// failure left the High Performance plan on.</summary>
    public bool IsApplied => _applied;

    public bool Enable()
    {
        try
        {
            // Already applied (switched on by hand, then a tracked game launched): re-reading the
            // "previous" state now would record our own High Performance plan as the one to restore.
            if (!_applied)
            {
                _previousPowerPlan = GetActivePowerPlan();
                _previousGameMode = Registry.GetValue($@"HKEY_CURRENT_USER\{GameBarKey}", GameModeValue, null);
                _applied = true;
            }

            SetGameMode(1);
            SetActivePowerPlan(HighPerformancePlan);
            RestoreForegroundProcessPriority();
            BoostForegroundProcess();
            return true;
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException)
        {
            logger.LogWarning(ex, "Failed to fully apply gaming profile");
            return false;
        }
    }

    public bool Disable()
    {
        try
        {
            if (!_applied)
            {
                return true; // nothing of ours to undo
            }

            // Back to what it was, not "off": reverting used to leave Windows Game Mode disabled.
            SetGameMode(_previousGameMode);
            if (_previousPowerPlan is { } previousPlan)
            {
                SetActivePowerPlan(previousPlan);
                _previousPowerPlan = null;
            }

            RestoreForegroundProcessPriority();
            _applied = false;
            return true;
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException)
        {
            logger.LogWarning(ex, "Failed to fully revert gaming profile");
            return false;
        }
    }

    private static void SetGameMode(object? value)
    {
        using var key = Registry.CurrentUser.CreateSubKey(GameBarKey, writable: true);
        if (value is null)
        {
            key.DeleteValue(GameModeValue, throwOnMissingValue: false);
        }
        else
        {
            key.SetValue(GameModeValue, value, RegistryValueKind.DWord);
        }
    }

    private void BoostForegroundProcess()
    {
        var handle = GetForegroundWindow();
        if (handle == IntPtr.Zero)
        {
            return;
        }

        GetWindowThreadProcessId(handle, out var processId);
        try
        {
            using var process = Process.GetProcessById((int)processId);
            _boostedProcessId = process.Id;
            _previousPriority = process.PriorityClass;
            process.PriorityClass = ProcessPriorityClass.High;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or Win32Exception)
        {
            // It exited, or it is protected: anti-cheat refuses the change with "access denied"
            // (Win32Exception). The priority boost is a bonus, so the rest of the profile still counts.
            _boostedProcessId = null;
            _previousPriority = null;
        }
    }

    private void RestoreForegroundProcessPriority()
    {
        if (_boostedProcessId is not { } processId || _previousPriority is not { } priority)
        {
            return;
        }

        try
        {
            using var process = Process.GetProcessById(processId);
            process.PriorityClass = priority;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or Win32Exception)
        {
        }
        finally
        {
            _boostedProcessId = null;
            _previousPriority = null;
        }
    }

    private static Guid GetActivePowerPlan()
    {
        using var process = RunPowerCfg("/getactivescheme");
        var output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();

        var start = output.IndexOf(':') + 1;
        var end = output.IndexOf('(');
        if (start <= 0 || end <= start)
        {
            throw new InvalidOperationException("Could not parse the active power scheme.");
        }

        return Guid.Parse(output[start..end].Trim());
    }

    private static void SetActivePowerPlan(Guid schemeGuid)
    {
        using var process = RunPowerCfg($"/setactive {schemeGuid:D}");
        process.WaitForExit();
        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"powercfg could not switch to power plan {schemeGuid:D}.");
        }
    }

    private static Process RunPowerCfg(string arguments)
    {
        var startInfo = new ProcessStartInfo("powercfg.exe", arguments)
        {
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        return Process.Start(startInfo) ?? throw new InvalidOperationException("Failed to start powercfg.exe");
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
}

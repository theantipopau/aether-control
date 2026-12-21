using System.Diagnostics;
using System.Management;
using AetherControl.Core.Models;
using Microsoft.Win32;

namespace AetherControl.Services.Optimisation;

/// <summary>
/// Enumerates startup entries via WMI's <c>Win32_StartupCommand</c> (which
/// already unions the HKCU/HKLM Run keys and the Startup folders) and toggles
/// them the same way Task Manager does — by flipping the enable/disable byte
/// in the <c>StartupApproved</c> registry keys rather than deleting the
/// underlying Run value, which keeps the action reversible.
///
/// Impact is estimated from the target executable's on-disk size, since the
/// boot-trace data Task Manager uses for its own impact column isn't exposed
/// through a public API — a simplification, not a claim of parity.
/// </summary>
public sealed class StartupAnalysisService
{
    private const string ApprovedKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\";

    // WMI, and reading a version resource per entry, takes long enough to freeze the page.
    public Task<IReadOnlyList<StartupEntry>> GetEntriesAsync(CancellationToken ct = default) => Task.Run(GetEntries, ct);

    private static IReadOnlyList<StartupEntry> GetEntries()
    {
        var entries = new List<StartupEntry>();

        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT Name, Command, Location FROM Win32_StartupCommand");
            foreach (ManagementObject item in searcher.Get())
            {
                var name = item["Name"]?.ToString() ?? "Unknown";
                var command = item["Command"]?.ToString() ?? string.Empty;
                var location = item["Location"]?.ToString() ?? string.Empty;
                var executablePath = ExtractExecutablePath(command);

                entries.Add(new StartupEntry
                {
                    Name = name,
                    Command = command,
                    Location = location,
                    Publisher = GetPublisher(executablePath),
                    ImpactEstimate = EstimateImpact(executablePath),
                    IsEnabled = IsApproved(name, location)
                });
            }
        }
        catch (ManagementException)
        {
            // Falls through with whatever entries were collected before the failure.
        }

        return entries;
    }

    public Task SetEnabledAsync(StartupEntry entry, bool enabled, CancellationToken ct = default) => Task.Run(() =>
    {
        var (hive, keyPath, isFolder) = ApprovalLocation(entry.Location);
        using var key = hive.CreateSubKey(keyPath, writable: true);
        key.SetValue(ValueName(key, entry.Name, isFolder), ApprovalValue(enabled, DateTime.UtcNow), RegistryValueKind.Binary);
    }, ct);

    private static bool IsApproved(string name, string location)
    {
        var (hive, keyPath, isFolder) = ApprovalLocation(location);
        try
        {
            using var key = hive.OpenSubKey(keyPath);
            // No override recorded yet — Windows treats unmanaged entries as enabled.
            return key?.GetValue(ValueName(key, name, isFolder)) is not byte[] { Length: > 0 } bytes || IsEnabledFlag(bytes[0]);
        }
        catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException)
        {
            return true; // another account's hive we may not read
        }
    }

    /// <summary>Where Windows keeps the on/off flag for an entry WMI reports at <paramref name="location"/>.
    /// It has to be the hive the entry itself lives in. Everything used to be read from and written to
    /// HKCU, so switching off a machine-wide entry changed nothing: on the test rig (2026-12-21) HKCU
    /// says Corsair iCUE5 is disabled while HKLM, the one Windows reads, still says enabled.</summary>
    internal static (RegistryKey Hive, string KeyPath, bool IsFolder) ApprovalLocation(string location)
    {
        var parts = location.Split('\\', 3);
        if (parts[0].Equals("HKU", StringComparison.OrdinalIgnoreCase) && parts.Length == 3)
        {
            return (Registry.Users, $@"{parts[1]}\{ApprovedKey}Run", false);
        }

        if (parts[0].Equals("HKLM", StringComparison.OrdinalIgnoreCase))
        {
            var is32Bit = location.Contains("WOW6432Node", StringComparison.OrdinalIgnoreCase);
            return (Registry.LocalMachine, ApprovedKey + (is32Bit ? "Run32" : "Run"), false);
        }

        // Startup folders: "Startup" is the signed-in user's, "Common Startup" everyone's.
        var isFolder = location.Contains("Startup", StringComparison.OrdinalIgnoreCase);
        var hive = isFolder && location.Contains("Common", StringComparison.OrdinalIgnoreCase) ? Registry.LocalMachine : Registry.CurrentUser;
        return (hive, ApprovedKey + (isFolder ? "StartupFolder" : "Run"), isFolder);
    }

    /// <summary>WMI drops a shortcut's extension; Windows keys the flag on the full file name.</summary>
    private static string ValueName(RegistryKey key, string entryName, bool isFolder) =>
        !isFolder || Path.HasExtension(entryName)
            ? entryName
            : key.GetValueNames().FirstOrDefault(v => Path.HasExtension(v)
                && Path.GetFileNameWithoutExtension(v).Equals(entryName, StringComparison.OrdinalIgnoreCase)) ?? entryName + ".lnk";

    /// <summary>The low bit is the off switch: 02 and 06 are enabled, 03 and 07 disabled. Windows Security
    /// is stored as 06 on the test rig, which the old "== 02" check showed as switched off.</summary>
    internal static bool IsEnabledFlag(byte flag) => (flag & 1) == 0;

    /// <summary>Same 12 bytes Task Manager writes: the flag, then when it was disabled.</summary>
    internal static byte[] ApprovalValue(bool enabled, DateTime utcNow)
    {
        var value = new byte[12];
        value[0] = enabled ? (byte)0x02 : (byte)0x03;
        if (!enabled)
        {
            BitConverter.GetBytes(utcNow.ToFileTimeUtc()).CopyTo(value, 4);
        }

        return value;
    }

    private static string EstimateImpact(string? executablePath)
    {
        if (executablePath is null || !File.Exists(executablePath))
        {
            return "Unknown";
        }

        var sizeMb = new FileInfo(executablePath).Length / 1024.0 / 1024.0;
        return sizeMb switch
        {
            > 5 => "High",
            > 1 => "Medium",
            _ => "Low"
        };
    }

    private static string GetPublisher(string? executablePath)
    {
        if (executablePath is null || !File.Exists(executablePath))
        {
            return string.Empty;
        }

        try
        {
            return FileVersionInfo.GetVersionInfo(executablePath).CompanyName?.Trim() ?? string.Empty;
        }
        catch (Exception ex) when (ex is FileNotFoundException or System.ComponentModel.Win32Exception)
        {
            return string.Empty;
        }
    }

    private static string? ExtractExecutablePath(string command)
    {
        var trimmed = command.Trim();
        if (trimmed.StartsWith('"'))
        {
            var closingQuote = trimmed.IndexOf('"', 1);
            return closingQuote > 0 ? trimmed[1..closingQuote] : null;
        }

        var firstSpace = trimmed.IndexOf(' ');
        return firstSpace > 0 ? trimmed[..firstSpace] : trimmed;
    }
}

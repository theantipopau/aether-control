using System.Text.Json;

namespace AetherControl.Services.Infrastructure;

/// <summary>
/// The one way the small JSON settings stores touch disk. Saves go to a temporary file that then
/// replaces the real one, so a crash or power cut mid-write can't leave a half-written file. A file
/// that can't be parsed is kept as <c>&lt;name&gt;.corrupt</c> instead of being overwritten by the next
/// save. Both are best-effort: a settings file must never take the app down.
/// </summary>
public static class JsonFile
{
    private static readonly object Gate = new();

    public static string InAppData(string fileName) => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Aether Control", fileName);

    /// <summary>The stored value, or null when the file is missing, unreadable or not valid JSON.</summary>
    public static T? Load<T>(string path) where T : class
    {
        try
        {
            lock (Gate)
            {
                return File.Exists(path) ? JsonSerializer.Deserialize<T>(File.ReadAllText(path)) : null;
            }
        }
        catch (JsonException)
        {
            try
            {
                File.Copy(path, path + ".corrupt", overwrite: true);
            }
            catch
            {
                // Best-effort copy only.
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>False when the value didn't reach disk; it then lasts only for this session.</summary>
    public static bool Save<T>(string path, T value)
    {
        try
        {
            lock (Gate)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                var temp = path + ".tmp";
                using (var stream = File.Create(temp))
                {
                    JsonSerializer.Serialize(stream, value);
                    stream.Flush(flushToDisk: true);
                }

                File.Move(temp, path, overwrite: true);
                return true;
            }
        }
        catch
        {
            return false;
        }
    }
}

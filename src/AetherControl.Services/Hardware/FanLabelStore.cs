using AetherControl.Services.Infrastructure;

namespace AetherControl.Services.Hardware;

/// <summary>
/// Persists user-assigned display names for fan headers (e.g. "Fan #2" -> "Front Intake").
/// Ported from Portrait Stats' <c>FanLabelStore</c> — the Super I/O chip has no concept of header
/// naming, so there's nothing to auto-detect; the user assigns it once and this remembers it.
/// </summary>
public sealed class FanLabelStore
{
    private readonly string _path = JsonFile.InAppData("fan-labels.json");
    private readonly Dictionary<string, string> _labels;

    public FanLabelStore() => _labels = JsonFile.Load<Dictionary<string, string>>(_path) ?? [];

    public string GetLabel(string id, string fallback) => _labels.GetValueOrDefault(id, fallback);

    public void SetLabel(string id, string label)
    {
        if (string.IsNullOrWhiteSpace(label))
        {
            _labels.Remove(id);
        }
        else
        {
            _labels[id] = label;
        }

        JsonFile.Save(_path, _labels);
    }
}

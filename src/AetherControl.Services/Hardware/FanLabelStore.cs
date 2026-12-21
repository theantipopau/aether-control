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
    // Replaced, not edited: the fan curve reads labels on the poll thread.
    private Dictionary<string, string> _labels;

    public FanLabelStore() => _labels = JsonFile.Load<Dictionary<string, string>>(_path) ?? [];

    public string GetLabel(string id, string fallback) => _labels.GetValueOrDefault(id, fallback);

    public void SetLabel(string id, string label)
    {
        var labels = new Dictionary<string, string>(_labels);
        if (string.IsNullOrWhiteSpace(label))
        {
            labels.Remove(id);
        }
        else
        {
            labels[id] = label;
        }

        _labels = labels;
        JsonFile.Save(_path, _labels);
    }
}

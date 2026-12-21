namespace AetherControl.Core.Lighting;

/// <summary>Effects drawn by Aether Control for devices that only accept plain colours. Pure, so the
/// frames can be tested without a device.</summary>
public static class LightingEffects
{
    public const string Static = "Static", Breathing = "Breathing", Spectrum = "Spectrum", Wave = "Wave";

    public static IReadOnlyList<string> All { get; } = [Static, Breathing, Spectrum, Wave];

    public static bool IsAnimated(string effect) => effect is Breathing or Spectrum or Wave;

    public static IReadOnlyList<(byte R, byte G, byte B)> Frame(
        string effect, (byte R, byte G, byte B) color, int ledCount, double seconds, int brightnessPercent)
    {
        var brightness = Math.Clamp(brightnessPercent, 0, 100) / 100.0;
        var frame = new (byte, byte, byte)[ledCount];
        for (var i = 0; i < ledCount; i++)
        {
            frame[i] = effect switch
            {
                Breathing => Scale(color, brightness * (1 + Math.Cos(seconds * Math.Tau / 4)) / 2),
                Spectrum => Scale(Hue(seconds / 10), brightness),
                Wave => Scale(Hue(seconds / 5 + (double)i / ledCount), brightness),
                _ => Scale(color, brightness)
            };
        }

        return frame;
    }

    private static (byte, byte, byte) Scale((byte R, byte G, byte B) c, double factor) =>
        ((byte)Math.Round(c.R * factor), (byte)Math.Round(c.G * factor), (byte)Math.Round(c.B * factor));

    /// <summary>A fully saturated colour; <paramref name="turn"/> goes once round the wheel per 1.0.</summary>
    private static (byte R, byte G, byte B) Hue(double turn)
    {
        var h = (turn - Math.Floor(turn)) * 6;
        var x = (byte)Math.Round(255 * (1 - Math.Abs(h % 2 - 1)));
        return (int)h switch
        {
            0 => (255, x, 0),
            1 => (x, 255, 0),
            2 => (0, 255, x),
            3 => (0, x, 255),
            4 => (x, 0, 255),
            _ => (255, 0, x)
        };
    }
}

/// <summary>The colours a game profile can switch to while its game runs.</summary>
public static class GameLighting
{
    public const string Unchanged = "Keep lighting";

    private static readonly (string Name, (byte R, byte G, byte B) Color)[] Choices =
    [
        ("Cyan", (0x00, 0xE5, 0xFF)), ("White", (0xFF, 0xFF, 0xFF)), ("Red", (0xFF, 0x2D, 0x2D)), ("Amber", (0xFF, 0x9F, 0x1C)),
        ("Green", (0x2D, 0xFF, 0x7A)), ("Violet", (0x8A, 0x5C, 0xFF)), ("Off", (0, 0, 0))
    ];

    public static IReadOnlyList<string> Names { get; } = [Unchanged, .. Choices.Select(c => c.Name)];

    /// <summary>Null for <see cref="Unchanged"/> and for a name this version doesn't know.</summary>
    public static (byte R, byte G, byte B)? Find(string? name)
    {
        foreach (var choice in Choices)
        {
            if (choice.Name == name)
            {
                return choice.Color;
            }
        }

        return null;
    }
}

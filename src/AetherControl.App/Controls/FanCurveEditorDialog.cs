using AetherControl.Core.Fans;
using AetherControl.Services.Optimisation;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;

namespace AetherControl.App.Controls;

/// <summary>
/// Custom fan curve editor: one vertical slider per temperature, so the row of thumbs is the curve.
/// Fans never slow down as it gets hotter: raising a point lifts the hotter ones with it, lowering
/// one brings the cooler ones down.
/// </summary>
public static class FanCurveEditorDialog
{
    /// <summary>The edited points, or null when cancelled.</summary>
    public static async Task<IReadOnlyList<FanCurvePoint>?> ShowAsync(XamlRoot xamlRoot, FanCurve current)
    {
        var temperatures = FanCurveSettingsStore.EditorTemperatures;
        var row = new Grid { ColumnSpacing = 4 };
        var sliders = new List<Slider>();
        foreach (var temperature in temperatures)
        {
            var slider = new Slider
            {
                Orientation = Orientation.Vertical,
                Minimum = 20, // the software fan floor
                Maximum = 100,
                Height = 200,
                HorizontalAlignment = HorizontalAlignment.Center,
                Value = current.Evaluate(temperature)
            };
            AutomationProperties.SetName(slider, $"Fan speed at {temperature} degrees");
            var percent = new TextBlock { Text = $"{slider.Value:F0}%", HorizontalAlignment = HorizontalAlignment.Center };
            slider.ValueChanged += (_, e) =>
            {
                percent.Text = $"{e.NewValue:F0}%";
                var index = sliders.IndexOf(slider);
                if (index + 1 < sliders.Count && sliders[index + 1].Value < e.NewValue)
                {
                    sliders[index + 1].Value = e.NewValue; // its own handler carries on to the next
                }

                if (index > 0 && sliders[index - 1].Value > e.NewValue)
                {
                    sliders[index - 1].Value = e.NewValue;
                }
            };

            var column = new StackPanel { Spacing = 6 };
            column.Children.Add(percent);
            column.Children.Add(slider);
            column.Children.Add(new TextBlock { Text = $"{temperature}°C", HorizontalAlignment = HorizontalAlignment.Center, Opacity = 0.7 });
            Grid.SetColumn(column, row.ColumnDefinitions.Count);
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.Children.Add(column);
            sliders.Add(slider);
        }

        var dialog = new ContentDialog
        {
            Title = "Custom fan curve",
            Content = new StackPanel
            {
                Spacing = 16,
                Children =
                {
                    new TextBlock
                    {
                        Text = "Set the fan speed for each temperature. Speeds between points are filled in evenly, and never go below 20%.",
                        TextWrapping = TextWrapping.Wrap
                    },
                    row
                }
            },
            PrimaryButtonText = "Save",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = xamlRoot
        };

        return await dialog.ShowAsync() == ContentDialogResult.Primary
            ? temperatures.Select((t, i) => new FanCurvePoint(t, (int)Math.Round(sliders[i].Value))).ToList()
            : null;
    }
}

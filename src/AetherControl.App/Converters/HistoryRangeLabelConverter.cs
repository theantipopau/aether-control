using AetherControl.Core.Enums;
using Microsoft.UI.Xaml.Data;

namespace AetherControl.App.Converters;

/// <summary>Shows the time span a History range actually covers. The enum names are the page's
/// three views, not the bucket size: Daily is one day in hourly points, Weekly is seven days in
/// daily points, Monthly is thirty days in daily points.</summary>
public sealed class HistoryRangeLabelConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language) => value switch
    {
        HistoryResolution.Daily => "Last 24 hours",
        HistoryResolution.Weekly => "Last 7 days",
        HistoryResolution.Monthly => "Last 30 days",
        _ => value?.ToString() ?? string.Empty
    };

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotSupportedException();
}

using System.Globalization;

namespace DashCamApp.Converters;

/// <summary>
/// Returns <c>true</c> when the bound string is non-null and non-empty;
/// used to show/hide elements that depend on whether a string has content.
/// </summary>
public class StringNotEmptyConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is string s && !string.IsNullOrEmpty(s);

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

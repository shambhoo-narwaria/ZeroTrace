using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using UninstallTools.Junk.Confidence;
using UninstallTools.Uninstaller;

namespace BulkCrapUninstaller.ModernUI.Converters;

public sealed class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is Visibility.Visible;
}

public sealed class InverseBoolToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is not Visibility.Visible;
}

public sealed class NullToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var hasValue = value is not null && (value is not string s || !string.IsNullOrWhiteSpace(s));
        var invert = string.Equals(parameter as string, "Invert", StringComparison.OrdinalIgnoreCase);
        return (invert ? !hasValue : hasValue) ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class CountToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is int count && count > 0 ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class InverseBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;
}

public sealed class ConfidenceToBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var color = value is ConfidenceLevel level
            ? level switch
            {
                ConfidenceLevel.VeryGood => Color.FromRgb(16, 185, 129),    // Emerald
                ConfidenceLevel.Good => Color.FromRgb(59, 130, 246),        // Blue
                ConfidenceLevel.Questionable => Color.FromRgb(245, 158, 11),// Amber
                ConfidenceLevel.Bad => Color.FromRgb(239, 68, 68),          // Red
                _ => Color.FromRgb(148, 163, 184)                           // Slate
            }
            : Color.FromRgb(148, 163, 184);

        return new SolidColorBrush(color);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class UninstallStatusToBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var color = value is UninstallStatus status
            ? status switch
            {
                UninstallStatus.Completed => Color.FromRgb(16, 185, 129),
                UninstallStatus.Uninstalling => Color.FromRgb(59, 130, 246),
                UninstallStatus.Waiting => Color.FromRgb(148, 163, 184),
                UninstallStatus.Skipped => Color.FromRgb(245, 158, 11),
                UninstallStatus.Protected => Color.FromRgb(245, 158, 11),
                UninstallStatus.Failed or UninstallStatus.Invalid => Color.FromRgb(239, 68, 68),
                _ => Color.FromRgb(148, 163, 184)
            }
            : Color.FromRgb(148, 163, 184);

        return new SolidColorBrush(color);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

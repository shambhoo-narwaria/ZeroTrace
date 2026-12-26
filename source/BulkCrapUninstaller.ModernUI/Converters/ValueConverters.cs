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

internal static class ThemeBrushHelper
{
    public static Brush Resolve(string key, Color fallback)
    {
        if (Application.Current?.TryFindResource(key) is Brush brush)
            return brush;
        var b = new SolidColorBrush(fallback);
        b.Freeze();
        return b;
    }
}

public sealed class ConfidenceToFgBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is ConfidenceLevel level
            ? level switch
            {
                ConfidenceLevel.VeryGood => ThemeBrushHelper.Resolve("BcuStatusVerySafeFgBrush", Color.FromRgb(0x4C, 0xE3, 0xA0)),
                ConfidenceLevel.Good => ThemeBrushHelper.Resolve("BcuStatusSafeFgBrush", Color.FromRgb(0x5A, 0xC8, 0xFA)),
                ConfidenceLevel.Questionable => ThemeBrushHelper.Resolve("BcuStatusCautionFgBrush", Color.FromRgb(0xF6, 0xC4, 0x45)),
                ConfidenceLevel.Bad => ThemeBrushHelper.Resolve("BcuStatusDangerFgBrush", Color.FromRgb(0xFF, 0x82, 0x91)),
                _ => ThemeBrushHelper.Resolve("BcuTextSecondaryBrush", Color.FromRgb(0xAC, 0xB7, 0xC8))
            }
            : ThemeBrushHelper.Resolve("BcuTextSecondaryBrush", Color.FromRgb(0xAC, 0xB7, 0xC8));
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class ConfidenceToBgBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is ConfidenceLevel level
            ? level switch
            {
                ConfidenceLevel.VeryGood => ThemeBrushHelper.Resolve("BcuStatusVerySafeBgBrush", Color.FromRgb(0x0E, 0x29, 0x1F)),
                ConfidenceLevel.Good => ThemeBrushHelper.Resolve("BcuStatusSafeBgBrush", Color.FromRgb(0x0E, 0x25, 0x34)),
                ConfidenceLevel.Questionable => ThemeBrushHelper.Resolve("BcuStatusCautionBgBrush", Color.FromRgb(0x2C, 0x22, 0x0D)),
                ConfidenceLevel.Bad => ThemeBrushHelper.Resolve("BcuStatusDangerBgBrush", Color.FromRgb(0x2F, 0x14, 0x1A)),
                _ => ThemeBrushHelper.Resolve("BcuSurfaceHoverBrush", Color.FromRgb(0x24, 0x2A, 0x35))
            }
            : ThemeBrushHelper.Resolve("BcuSurfaceHoverBrush", Color.FromRgb(0x24, 0x2A, 0x35));
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class ConfidenceToBorderBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is ConfidenceLevel level
            ? level switch
            {
                ConfidenceLevel.VeryGood => ThemeBrushHelper.Resolve("BcuStatusVerySafeBorderBrush", Color.FromRgb(0x1C, 0x52, 0x3E)),
                ConfidenceLevel.Good => ThemeBrushHelper.Resolve("BcuStatusSafeBorderBrush", Color.FromRgb(0x1C, 0x49, 0x66)),
                ConfidenceLevel.Questionable => ThemeBrushHelper.Resolve("BcuStatusCautionBorderBrush", Color.FromRgb(0x59, 0x42, 0x14)),
                ConfidenceLevel.Bad => ThemeBrushHelper.Resolve("BcuStatusDangerBorderBrush", Color.FromRgb(0x66, 0x25, 0x33)),
                _ => ThemeBrushHelper.Resolve("BcuBorderHairlineBrush", Color.FromRgb(0x2E, 0x36, 0x46))
            }
            : ThemeBrushHelper.Resolve("BcuBorderHairlineBrush", Color.FromRgb(0x2E, 0x36, 0x46));
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class UninstallStatusToBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is UninstallStatus status
            ? status switch
            {
                UninstallStatus.Completed => ThemeBrushHelper.Resolve("BcuStatusVerySafeFgBrush", Color.FromRgb(0x4C, 0xE3, 0xA0)),
                UninstallStatus.Uninstalling => ThemeBrushHelper.Resolve("BcuAccentPrimaryBrush", Color.FromRgb(0x65, 0xA3, 0xFF)),
                UninstallStatus.Waiting => ThemeBrushHelper.Resolve("BcuTextMutedBrush", Color.FromRgb(0x8A, 0x96, 0xAA)),
                UninstallStatus.Skipped or UninstallStatus.Protected => ThemeBrushHelper.Resolve("BcuStatusCautionFgBrush", Color.FromRgb(0xF6, 0xC4, 0x45)),
                UninstallStatus.Failed or UninstallStatus.Invalid => ThemeBrushHelper.Resolve("BcuStatusDangerFgBrush", Color.FromRgb(0xFF, 0x82, 0x91)),
                _ => ThemeBrushHelper.Resolve("BcuTextMutedBrush", Color.FromRgb(0x8A, 0x96, 0xAA))
            }
            : ThemeBrushHelper.Resolve("BcuTextMutedBrush", Color.FromRgb(0x8A, 0x96, 0xAA));
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

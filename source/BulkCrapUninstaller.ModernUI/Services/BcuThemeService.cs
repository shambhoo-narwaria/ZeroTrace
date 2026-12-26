using System.Collections.ObjectModel;
using System.Windows;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;

namespace BulkCrapUninstaller.ModernUI.Services;

/// <summary>
/// Instant, contrast-safe runtime theme switcher for WPF-UI (.NET 8).
/// Protects audited Vault Cobalt tokens (updateAccent: false) and defers to Windows High Contrast when active.
/// </summary>
public static class BcuThemeService
{
    private const string DarkUri = "pack://application:,,,/Themes/BcuDark.xaml";
    private const string LightUri = "pack://application:,,,/Themes/BcuLight.xaml";

    public static void ApplyTheme(bool isDark)
    {
        ApplyTheme(isDark ? ApplicationTheme.Dark : ApplicationTheme.Light);
    }

    public static void ApplyTheme(ApplicationTheme targetTheme)
    {
        var merged = Application.Current?.Resources?.MergedDictionaries;
        if (merged is null)
            return;

        // 1. Respect Windows High Contrast modes without forcing custom hex overrides
        if (ApplicationThemeManager.IsSystemHighContrast())
        {
            RemoveBcuThemeDictionaries(merged);
            ApplicationThemeManager.Apply(
                ApplicationTheme.HighContrast,
                WindowBackdropType.None,
                updateAccent: true);
            AppLogger.Info("Theme", "Windows High Contrast detected — deferred to system High Contrast dictionary");
            return;
        }

        // 2. Apply base WPF-UI theme with updateAccent:false to protect Vault Cobalt contrast
        ApplicationThemeManager.Apply(
            targetTheme,
            WindowBackdropType.None,
            updateAccent: false);

        // 3. Swap BCU semantic dictionary atomically after WPF-UI's theme dictionary
        RemoveBcuThemeDictionaries(merged);
        var nextSource = targetTheme == ApplicationTheme.Light ? LightUri : DarkUri;
        merged.Add(new ResourceDictionary { Source = new Uri(nextSource, UriKind.Absolute) });
        AppLogger.Info("Theme", $"Applied {targetTheme} ({nextSource})");
    }

    private static void RemoveBcuThemeDictionaries(Collection<ResourceDictionary> merged)
    {
        var existing = merged
            .Where(d => d.Source is not null &&
                        (d.Source.OriginalString.EndsWith("BcuDark.xaml", StringComparison.OrdinalIgnoreCase) ||
                         d.Source.OriginalString.EndsWith("BcuLight.xaml", StringComparison.OrdinalIgnoreCase)))
            .ToList();

        foreach (var dict in existing)
            merged.Remove(dict);
    }
}

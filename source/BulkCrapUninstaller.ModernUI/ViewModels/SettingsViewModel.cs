using System.Windows;
using BulkCrapUninstaller.ModernUI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UninstallTools;

namespace BulkCrapUninstaller.ModernUI.ViewModels;

public sealed partial class SettingsViewModel : ObservableObject
{
    private readonly MainWindowViewModel _mainVm;

    public bool IsDarkTheme
    {
        get => App.Settings.Current.IsDarkTheme;
        set { if (App.Settings.Current.IsDarkTheme != value) { _mainVm.SetTheme(value); OnPropertyChanged(); } }
    }

    public bool UseCompactDensity
    {
        get => App.Settings.Current.UseCompactDensity;
        set
        {
            if (App.Settings.Current.UseCompactDensity == value) return;
            App.Settings.Current.UseCompactDensity = value;
            App.Settings.Save();
            _mainVm.AppsVm.RefreshDensity();
            OnPropertyChanged();
        }
    }

    public bool ShowSystemComponents
    {
        get => App.Settings.Current.ShowSystemComponents;
        set { if (App.Settings.Current.ShowSystemComponents != value) { App.Settings.Current.ShowSystemComponents = value; SaveAndRefreshFilter(); OnPropertyChanged(); } }
    }

    public bool ShowProtectedApps
    {
        get => App.Settings.Current.ShowProtectedApps;
        set { if (App.Settings.Current.ShowProtectedApps != value) { App.Settings.Current.ShowProtectedApps = value; SaveAndRefreshFilter(); OnPropertyChanged(); } }
    }

    public bool ShowUpdates
    {
        get => App.Settings.Current.ShowUpdates;
        set { if (App.Settings.Current.ShowUpdates != value) { App.Settings.Current.ShowUpdates = value; SaveAndRefreshFilter(); OnPropertyChanged(); } }
    }

    // Detection Sources
    public bool ScanStoreApps
    {
        get => App.Settings.Current.ScanStoreApps;
        set { if (App.Settings.Current.ScanStoreApps != value) { App.Settings.Current.ScanStoreApps = value; SaveAndConfigureEngine(); OnPropertyChanged(); } }
    }

    public bool ScanSteamApps
    {
        get => App.Settings.Current.ScanSteamApps;
        set { if (App.Settings.Current.ScanSteamApps != value) { App.Settings.Current.ScanSteamApps = value; SaveAndConfigureEngine(); OnPropertyChanged(); } }
    }

    public bool ScanChocolatey
    {
        get => App.Settings.Current.ScanChocolatey;
        set { if (App.Settings.Current.ScanChocolatey != value) { App.Settings.Current.ScanChocolatey = value; SaveAndConfigureEngine(); OnPropertyChanged(); } }
    }

    public bool ScanScoop
    {
        get => App.Settings.Current.ScanScoop;
        set { if (App.Settings.Current.ScanScoop != value) { App.Settings.Current.ScanScoop = value; SaveAndConfigureEngine(); OnPropertyChanged(); } }
    }

    public bool ScanOculus
    {
        get => App.Settings.Current.ScanOculus;
        set { if (App.Settings.Current.ScanOculus != value) { App.Settings.Current.ScanOculus = value; SaveAndConfigureEngine(); OnPropertyChanged(); } }
    }

    public bool ScanWindowsFeatures
    {
        get => App.Settings.Current.ScanWindowsFeatures;
        set { if (App.Settings.Current.ScanWindowsFeatures != value) { App.Settings.Current.ScanWindowsFeatures = value; SaveAndConfigureEngine(); OnPropertyChanged(); } }
    }

    public bool ScanWindowsUpdates
    {
        get => App.Settings.Current.ScanWindowsUpdates;
        set { if (App.Settings.Current.ScanWindowsUpdates != value) { App.Settings.Current.ScanWindowsUpdates = value; SaveAndConfigureEngine(); OnPropertyChanged(); } }
    }

    public bool ScanDrives
    {
        get => App.Settings.Current.ScanDrives;
        set { if (App.Settings.Current.ScanDrives != value) { App.Settings.Current.ScanDrives = value; SaveAndConfigureEngine(); OnPropertyChanged(); } }
    }

    public bool AutoDetectScanRemovable
    {
        get => App.Settings.Current.AutoDetectScanRemovable;
        set { if (App.Settings.Current.AutoDetectScanRemovable != value) { App.Settings.Current.AutoDetectScanRemovable = value; SaveAndConfigureEngine(); OnPropertyChanged(); } }
    }

    public bool EnableAppInfoCache
    {
        get => App.Settings.Current.EnableAppInfoCache;
        set { if (App.Settings.Current.EnableAppInfoCache != value) { App.Settings.Current.EnableAppInfoCache = value; SaveAndConfigureEngine(); OnPropertyChanged(); } }
    }

    // Uninstall Engine
    public bool PreferQuietUninstall
    {
        get => App.Settings.Current.PreferQuietUninstall;
        set { if (App.Settings.Current.PreferQuietUninstall != value) { App.Settings.Current.PreferQuietUninstall = value; App.Settings.Save(); OnPropertyChanged(); } }
    }

    public bool CreateRestorePointByDefault
    {
        get => App.Settings.Current.CreateRestorePointByDefault;
        set { if (App.Settings.Current.CreateRestorePointByDefault != value) { App.Settings.Current.CreateRestorePointByDefault = value; App.Settings.Save(); OnPropertyChanged(); } }
    }

    public bool AutoScanLeftoversAfterUninstall
    {
        get => App.Settings.Current.AutoScanLeftoversAfterUninstall;
        set { if (App.Settings.Current.AutoScanLeftoversAfterUninstall != value) { App.Settings.Current.AutoScanLeftoversAfterUninstall = value; App.Settings.Save(); OnPropertyChanged(); } }
    }

    public bool UseQuietAutomatization
    {
        get => App.Settings.Current.UseQuietAutomatization;
        set { if (App.Settings.Current.UseQuietAutomatization != value) { App.Settings.Current.UseQuietAutomatization = value; SaveAndConfigureEngine(); OnPropertyChanged(); } }
    }

    public bool KillStuckQuietUninstallers
    {
        get => App.Settings.Current.KillStuckQuietUninstallers;
        set { if (App.Settings.Current.KillStuckQuietUninstallers != value) { App.Settings.Current.KillStuckQuietUninstallers = value; SaveAndConfigureEngine(); OnPropertyChanged(); } }
    }

    public SettingsViewModel(MainWindowViewModel mainVm)
    {
        _mainVm = mainVm;
        _mainVm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(MainWindowViewModel.IsDarkTheme))
                OnPropertyChanged(nameof(IsDarkTheme));
        };
    }

    [RelayCommand]
    private void ResetToSafeDefaults()
    {
        var confirm = MessageBox.Show(
            "Reset all ZeroTrace settings to recommended safe defaults?\n\nThis enables System Restore Point and Leftover Backup by default, hides system components, and restores standard detection sources.",
            "Reset to Safe Defaults",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (confirm != MessageBoxResult.Yes)
            return;

        App.Settings.ResetToSafeDefaults();
        App.ConfigureUninstallTools();
        _mainVm.SetTheme(App.Settings.Current.IsDarkTheme);
        _mainVm.AppsVm.RefreshDensity();
        _mainVm.AppsVm.ApplyFilters();
        _mainVm.LeftoversVm.BackupBeforeDelete = App.Settings.Current.BackupLeftoversBeforeDelete;

        // Notify all bound settings toggles in SettingsPage to update immediately
        OnPropertyChanged(string.Empty);
        AppLogger.Info("Settings", "User reset all settings to safe defaults");
    }

    [RelayCommand]
    private void ClearCache()
    {
        try
        {
            UninstallToolsGlobalConfig.ClearChache();
            MessageBox.Show("Application info cache cleared. Refresh the apps list to rebuild it.", "Cache Cleared", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not clear cache: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void SaveAndRefreshFilter()
    {
        App.Settings.Save();
        _mainVm.AppsVm.ApplyFilters();
    }

    private static void SaveAndConfigureEngine()
    {
        App.Settings.Save();
        App.ConfigureUninstallTools();
    }
}

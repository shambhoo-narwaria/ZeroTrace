using System.IO;
using System.Text.Json;

namespace BulkCrapUninstaller.ModernUI.Services;

public sealed class AppSettings
{
    public bool IsDarkTheme { get; set; } = true;
    public bool UseCompactDensity { get; set; } = false;

    // List visibility
    public bool ShowSystemComponents { get; set; } = false;
    public bool ShowProtectedApps { get; set; } = true;
    public bool ShowUpdates { get; set; } = false;

    // Detection sources (all UninstallToolsGlobalConfig flags)
    public bool ScanRegistry { get; set; } = true;
    public bool ScanDrives { get; set; } = true;
    public bool ScanPreDefined { get; set; } = true;
    public bool ScanStoreApps { get; set; } = true;
    public bool ScanSteamApps { get; set; } = true;
    public bool ScanOculus { get; set; } = true;
    public bool ScanChocolatey { get; set; } = true;
    public bool ScanScoop { get; set; } = true;
    public bool ScanWindowsFeatures { get; set; } = false;
    public bool ScanWindowsUpdates { get; set; } = false;
    public bool AutoDetectScanRemovable { get; set; } = false;
    public bool EnableAppInfoCache { get; set; } = true;

    // Uninstall engine defaults
    public bool PreferQuietUninstall { get; set; } = true;
    public bool UseQuietAutomatization { get; set; } = true;
    public bool KillStuckQuietUninstallers { get; set; } = true;
    public bool AutoScanLeftoversAfterUninstall { get; set; } = true;
    public bool CreateRestorePointByDefault { get; set; } = true;
    public bool BackupLeftoversBeforeDelete { get; set; } = true;
}

public sealed class AppSettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly string _settingsPath;

    public AppSettings Current { get; private set; } = new();

    public AppSettingsService()
    {
        var appData = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BulkCrapUninstaller.ModernUI");
        Directory.CreateDirectory(appData);
        _settingsPath = Path.Combine(appData, "settings.json");
    }

    public void Load()
    {
        try
        {
            if (File.Exists(_settingsPath))
            {
                var json = File.ReadAllText(_settingsPath);
                Current = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
        }
        catch
        {
            Current = new AppSettings();
        }
    }

    public void ResetToSafeDefaults()
    {
        Current = new AppSettings();
        Save();
    }

    public void Save()
    {
        try
        {
            var json = JsonSerializer.Serialize(Current, JsonOptions);
            File.WriteAllText(_settingsPath, json);
        }
        catch
        {
            // Ignore settings write failure
        }
    }
}

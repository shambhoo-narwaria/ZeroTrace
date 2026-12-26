using System.Windows;
using BulkCrapUninstaller.ModernUI.Services;
using UninstallTools;
using Wpf.Ui.Appearance;

namespace BulkCrapUninstaller.ModernUI;

public partial class App : Application
{
    public static AppSettingsService Settings { get; } = new();

    protected override void OnStartup(StartupEventArgs e)
    {
        AppLogger.Info("Startup", $"Launching ZeroTrace (PID {Environment.ProcessId}, Log: {AppLogger.LogFilePath})");

        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            var ex = args.ExceptionObject as Exception;
            AppLogger.Fatal("AppDomain", "Unhandled non-UI exception", ex);
        };

        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            AppLogger.Error("TaskScheduler", "Unobserved task exception", args.Exception);
            args.SetObserved();
        };

        DispatcherUnhandledException += (_, args) =>
        {
            AppLogger.Fatal("Dispatcher", "Unhandled UI exception", args.Exception);

            var detail = args.Exception.InnerException is not null
                ? $"{args.Exception.Message}\n\nInner: {args.Exception.InnerException.Message}"
                : args.Exception.Message;

            MessageBox.Show(
                $"An unexpected error occurred:\n\n{detail}\n\nFull details saved to:\n{AppLogger.LogFilePath}",
                "ZeroTrace",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            args.Handled = true;
        };

        base.OnStartup(e);

        Settings.Load();
        AppLogger.Info("Startup", $"Settings loaded (DarkTheme={Settings.Current.IsDarkTheme})");
        ApplyTheme(Settings.Current.IsDarkTheme);
        ConfigureUninstallTools();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        AppLogger.Info("Shutdown", $"Application exiting with code {e.ApplicationExitCode}");
        base.OnExit(e);
    }

    public static void ApplyTheme(bool isDark)
    {
        BcuThemeService.ApplyTheme(isDark);
    }

    public static void ConfigureUninstallTools()
    {
        var s = Settings.Current;
        UninstallToolsGlobalConfig.ScanRegistry = s.ScanRegistry;
        UninstallToolsGlobalConfig.ScanDrives = s.ScanDrives;
        UninstallToolsGlobalConfig.ScanPreDefined = s.ScanPreDefined;
        UninstallToolsGlobalConfig.ScanStoreApps = s.ScanStoreApps;
        UninstallToolsGlobalConfig.ScanSteam = s.ScanSteamApps;
        UninstallToolsGlobalConfig.ScanOculus = s.ScanOculus;
        UninstallToolsGlobalConfig.ScanChocolatey = s.ScanChocolatey;
        UninstallToolsGlobalConfig.ScanScoop = s.ScanScoop;
        UninstallToolsGlobalConfig.ScanWinFeatures = s.ScanWindowsFeatures;
        UninstallToolsGlobalConfig.ScanWinUpdates = s.ScanWindowsUpdates;
        UninstallToolsGlobalConfig.AutoDetectScanRemovable = s.AutoDetectScanRemovable;
        UninstallToolsGlobalConfig.QuietAutomatization = s.UseQuietAutomatization;
        UninstallToolsGlobalConfig.QuietAutomatizationKillStuck = s.KillStuckQuietUninstallers;
        UninstallToolsGlobalConfig.UseQuietUninstallDaemon = true;
        UninstallToolsGlobalConfig.AutoDetectCustomProgramFiles = true;
        UninstallToolsGlobalConfig.EnableAppInfoCache = s.EnableAppInfoCache;
    }
}

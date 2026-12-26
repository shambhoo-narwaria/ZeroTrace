using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using BulkCrapUninstaller.ModernUI.Services;
using BulkCrapUninstaller.ModernUI.ViewModels;
using Klocman.IO;
using Microsoft.Win32;
using UninstallTools.Factory;

namespace BulkCrapUninstaller.ModernUI.Views.Pages;

public partial class ToolsPage : UserControl
{
    private readonly MainWindowViewModel _mainVm;
    private readonly AppsPage _appsPage;
    private readonly Action _navigateToLeftovers;

    public ToolsPage(MainWindowViewModel mainVm, AppsPage appsPage, Action navigateToLeftovers)
    {
        InitializeComponent();
        _mainVm = mainVm;
        _appsPage = appsPage;
        _navigateToLeftovers = navigateToLeftovers;
    }

    private async void UninstallFromFolder_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Select Application Folder to Uninstall"
        };

        if (dialog.ShowDialog() != true || string.IsNullOrWhiteSpace(dialog.FolderName))
            return;

        try
        {
            var dirInfo = new DirectoryInfo(dialog.FolderName);
            var existing = _mainVm.AppsVm.AllRawEntries;
            var detected = await Task.Run(() =>
                DirectoryFactory.TryCreateFromDirectory(dirInfo, existing).ToList());

            if (detected.Count == 0)
            {
                MessageBox.Show(
                    "No uninstallable application was detected in the selected folder.",
                    "Uninstall from Folder",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            await _appsPage.RunUninstallFlowAsync(detected, App.Settings.Current.PreferQuietUninstall, simulate: false);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to inspect folder: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void ScanOrphans_Click(object sender, RoutedEventArgs e)
    {
        _navigateToLeftovers();
        await _mainVm.LeftoversVm.ScanProgramFilesOrphansAsync();
    }

    private async void CreateRestorePoint_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var status = await Task.Run(() =>
            {
                var startCode = SysRestore.StartRestore("BCUninstaller Manual Restore Point", out var seqNum, 0);
                if (startCode == 0 && seqNum != 0)
                    SysRestore.EndRestore(seqNum);
                return startCode;
            });

            if (status == 0)
            {
                MessageBox.Show("Windows System Restore Point created successfully.", "Restore Point Created", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(
                    "Could not create a System Restore Point. Make sure System Protection is enabled on C: and run as Administrator.",
                    "Restore Point Unavailable",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to create restore point: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void OpenBackups_Click(object sender, RoutedEventArgs e)
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BulkCrapUninstaller.ModernUI",
            "Backups");
        Directory.CreateDirectory(dir);
        LaunchProcess(dir);
    }

    private void OpenWindowsFeatures_Click(object sender, RoutedEventArgs e) => LaunchProcess("optionalfeatures.exe");
    private void OpenSystemRestore_Click(object sender, RoutedEventArgs e) => LaunchProcess("rstrui.exe");
    private void OpenDiskCleanup_Click(object sender, RoutedEventArgs e) => LaunchProcess("cleanmgr.exe");
    private void OpenMicrosoftStore_Click(object sender, RoutedEventArgs e) => LaunchProcess("ms-windows-store://");

    private void OpenLogs_Click(object sender, RoutedEventArgs e) => LaunchProcess(AppLogger.LogDirectory);

    private void LaunchClassicBcu_Click(object sender, RoutedEventArgs e)
    {
        var exePath = Path.Combine(AppContext.BaseDirectory, "BCUninstaller.exe");
        if (!File.Exists(exePath))
        {
            MessageBox.Show(
                $"Classic BCUninstaller.exe was not found in:\n{AppContext.BaseDirectory}\n\nBuild the BulkCrapUninstaller project in the solution to enable launching it here.",
                "Classic BCU Not Found",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        LaunchProcess(exePath);
    }

    private static void LaunchProcess(string target)
    {
        try
        {
            Process.Start(new ProcessStartInfo { FileName = target, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not launch \"{target}\": {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}

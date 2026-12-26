using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using BulkCrapUninstaller.ModernUI.Models;
using BulkCrapUninstaller.ModernUI.Services;
using Klocman.IO;
using UninstallTools;
using UninstallTools.Uninstaller;
using Wpf.Ui.Controls;

namespace BulkCrapUninstaller.ModernUI.Views.Dialogs;

public partial class UninstallProgressWindow : FluentWindow
{
    private readonly IReadOnlyList<ApplicationUninstallerEntry> _targets;
    private readonly bool _simulate;
    private readonly ObservableCollection<UninstallQueueItem> _queueItems = new();
    private BulkUninstallTask? _task;
    private long _restoreSeqNum;
    private bool _hasStarted;

    public bool ScanLeftoversRequested { get; private set; }

    public UninstallProgressWindow(IReadOnlyList<ApplicationUninstallerEntry> targets, bool preferQuiet, bool simulate = false)
    {
        InitializeComponent();
        _targets = targets;
        _simulate = simulate;

        QuietModeCheck.IsChecked = preferQuiet;
        RestorePointCheck.IsChecked = !simulate && App.Settings.Current.CreateRestorePointByDefault;
        RestorePointCheck.IsEnabled = !simulate;
        ScanLeftoversCheck.IsChecked = !simulate && App.Settings.Current.AutoScanLeftoversAfterUninstall;

        if (simulate)
        {
            DryRunBanner.Visibility = Visibility.Visible;
            StartButton.Content = $"Simulate Uninstall ({targets.Count})";
            if (Application.Current?.TryFindResource("BcuInfoSoftBgBrush") is System.Windows.Media.Brush infoBg)
                StartButton.Background = infoBg;
            if (Application.Current?.TryFindResource("BcuInfoPrimaryBrush") is System.Windows.Media.Brush infoFg)
                StartButton.Foreground = infoFg;
            if (Application.Current?.TryFindResource("BcuInfoSoftBorderBrush") is System.Windows.Media.Brush infoBorder)
            {
                StartButton.BorderBrush = infoBorder;
                StartButton.BorderThickness = new Thickness(1);
            }
            CloseButton.Content = "Close";
        }
        else
        {
            StartButton.Content = targets.Count == 1 ? "Uninstall 1 App" : $"Uninstall {targets.Count} Apps";
        }

        QueueList.ItemsSource = _queueItems;
    }

    private void Window_OnLoaded(object sender, RoutedEventArgs e)
    {
        var preferQuiet = QuietModeCheck.IsChecked == true;
        foreach (var target in _targets)
        {
            var entry = new BulkUninstallEntry(target, preferQuiet && target.QuietUninstallPossible, UninstallStatus.Waiting);
            _queueItems.Add(new UninstallQueueItem(entry));
        }

        ProgressSummary.Text = $"0 / {_queueItems.Count} ready";
    }

    private async void StartButton_Click(object sender, RoutedEventArgs e)
    {
        if (_hasStarted)
            return;

        _hasStarted = true;
        StartButton.IsEnabled = false;
        OptionsBar.IsEnabled = false;
        CloseButton.IsEnabled = false;
        AbortButton.IsEnabled = true;

        var preferQuiet = QuietModeCheck.IsChecked == true;
        var ignoreProtection = IgnoreProtectionCheck.IsChecked == true;
        var createRestorePoint = !_simulate && RestorePointCheck.IsChecked == true;

        if (createRestorePoint)
        {
            StatusHeadline.Text = "Creating Windows System Restore Point...";
            await Task.Run(() =>
            {
                try
                {
                    SysRestore.StartRestore($"ZeroTrace: Removing {_targets.Count} app(s)", out _restoreSeqNum, 0);
                }
                catch
                {
                    _restoreSeqNum = 0;
                }
            });
        }

        var entries = _targets
            .Select(a => new BulkUninstallEntry(a, preferQuiet && a.QuietUninstallPossible, UninstallStatus.Waiting))
            .ToList();

        _queueItems.Clear();
        foreach (var entry in entries)
            _queueItems.Add(new UninstallQueueItem(entry));

        var config = new BulkUninstallConfiguration(
            ignoreProtection: ignoreProtection,
            preferQuiet: preferQuiet,
            simulate: _simulate,
            autoKillStuckQuiet: App.Settings.Current.KillStuckQuietUninstallers,
            retryFailedQuiet: true);

        _task = UninstallManager.CreateBulkUninstallTask(entries, config);
        _task.OnStatusChanged += Task_OnStatusChanged;
        AppLogger.Info("Uninstall", $"Started queue: {_targets.Count} app(s), Quiet={preferQuiet}, Simulate={_simulate}, RestorePoint={createRestorePoint}");
        UpdateProgressUi();
        _task.Start();
    }

    private void Task_OnStatusChanged(object? sender, EventArgs e)
    {
        Dispatcher.BeginInvoke(UpdateProgressUi);
    }

    private void UpdateProgressUi()
    {
        if (_task is null)
            return;

        foreach (var item in _queueItems)
            item.Sync();

        var total = _queueItems.Count;
        var finished = _task.AllUninstallersList.Count(x => x.Finished);
        var failed = _task.AllUninstallersList.Count(x =>
            x.CurrentStatus is UninstallStatus.Failed or UninstallStatus.Invalid);

        OverallProgress.Value = total > 0 ? (double)finished / total * 100.0 : 100.0;
        ProgressSummary.Text = failed > 0
            ? $"{finished} / {total} processed ({failed} failed)"
            : $"{finished} / {total} completed";

        if (_task.Finished)
        {
            AppLogger.Info("Uninstall", $"Queue finished: {finished}/{total} processed, {failed} failed, Aborted={_task.Aborted}");
            if (_restoreSeqNum != 0)
            {
                try { SysRestore.EndRestore(_restoreSeqNum); } catch { }
                _restoreSeqNum = 0;
            }

            StatusHeadline.Text = _task.Aborted
                ? "Uninstall queue aborted"
                : (_simulate ? "Dry-run simulation finished" : "Uninstallation finished");
            AbortButton.IsEnabled = false;
            CloseButton.IsEnabled = true;
            CloseButton.Content = "Done";
        }
        else
        {
            var current = _task.AllUninstallersList.FirstOrDefault(x => x.IsRunning);
            StatusHeadline.Text = current is not null
                ? (_simulate ? $"Simulating {current.UninstallerEntry.DisplayName}..." : $"Uninstalling {current.UninstallerEntry.DisplayName}...")
                : "Running uninstall queue...";
        }
    }

    private void AbortButton_Click(object sender, RoutedEventArgs e)
    {
        if (_task is not null && !_task.Finished)
        {
            _task.Aborted = true;
            AbortButton.IsEnabled = false;
            StatusHeadline.Text = "Aborting after current item...";
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        ScanLeftoversRequested = _hasStarted && !_simulate && ScanLeftoversCheck.IsChecked == true;
        DialogResult = _hasStarted;
        Close();
    }

    private void Window_OnClosing(object? sender, CancelEventArgs e)
    {
        if (_task is not null && !_task.Finished)
        {
            e.Cancel = true;
            return;
        }

        if (_task is not null)
        {
            _task.OnStatusChanged -= Task_OnStatusChanged;
            _task.Dispose();
        }
    }
}

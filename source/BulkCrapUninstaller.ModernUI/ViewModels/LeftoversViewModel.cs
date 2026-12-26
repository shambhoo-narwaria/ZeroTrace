using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using BulkCrapUninstaller.ModernUI.Models;
using BulkCrapUninstaller.ModernUI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UninstallTools;
using UninstallTools.Junk;
using UninstallTools.Junk.Confidence;

namespace BulkCrapUninstaller.ModernUI.ViewModels;

public sealed partial class LeftoversViewModel : ObservableObject
{
    private ICollection<ApplicationUninstallerEntry> _knownApplications = Array.Empty<ApplicationUninstallerEntry>();
    private readonly List<JunkItemViewModel> _allItems = new();

    public ObservableCollection<JunkItemViewModel> Items { get; } = new();

    [ObservableProperty]
    private bool _isScanning;

    [ObservableProperty]
    private string _statusMessage = "Run an orphan scan or uninstall an app to detect leftover files and registry entries.";

    [ObservableProperty]
    private int _selectedCount;

    [ObservableProperty]
    private int _selectedReviewCount;

    [ObservableProperty]
    private int _selectedRiskyCount;

    [ObservableProperty]
    private bool _hasSelectedReview;

    [ObservableProperty]
    private bool _hasSelectedRisky;

    [ObservableProperty]
    private bool _riskyAcknowledged;

    [ObservableProperty]
    private bool _canDeleteSelected;

    [ObservableProperty]
    private string _confidenceFilter = "All";

    [ObservableProperty]
    private bool _backupBeforeDelete = App.Settings.Current.BackupLeftoversBeforeDelete;

    public void UpdateKnownApplications(ICollection<ApplicationUninstallerEntry> apps)
    {
        _knownApplications = apps;
    }

    partial void OnConfidenceFilterChanged(string value) => ApplyFilter();

    partial void OnBackupBeforeDeleteChanged(bool value)
    {
        App.Settings.Current.BackupLeftoversBeforeDelete = value;
        App.Settings.Save();
    }

    partial void OnRiskyAcknowledgedChanged(bool value) => UpdateDeleteGate();

    [RelayCommand]
    private void SetConfidenceFilter(string filter) => ConfidenceFilter = filter;

    [RelayCommand]
    public async Task ScanProgramFilesOrphansAsync()
    {
        if (IsScanning)
            return;

        IsScanning = true;
        StatusMessage = "Scanning Program Files for orphaned folders...";
        AppLogger.Info("Leftovers", "Starting Program Files orphan scan");
        ClearItems();

        try
        {
            var results = await Task.Run(() =>
                JunkManager.FindProgramFilesJunk(_knownApplications).ToList());

            PopulateResults(results);
            StatusMessage = results.Count == 0
                ? "No orphaned Program Files leftovers found."
                : $"Found {results.Count} potential leftover item(s). Very Safe and Safe items are pre-selected.";
            AppLogger.Info("Leftovers", $"Program Files orphan scan found {results.Count} items");
        }
        catch (Exception ex)
        {
            AppLogger.Error("Leftovers", "Program Files orphan scan failed", ex);
            StatusMessage = $"Scan error: {ex.Message}";
        }
        finally
        {
            IsScanning = false;
        }
    }

    public async Task ScanAfterUninstallAsync(IReadOnlyList<ApplicationUninstallerEntry> uninstalledApps)
    {
        if (IsScanning || uninstalledApps.Count == 0)
            return;

        IsScanning = true;
        StatusMessage = $"Scanning leftovers for {uninstalledApps.Count} uninstalled app(s)...";
        AppLogger.Info("Leftovers", $"Starting post-uninstall leftover scan for {uninstalledApps.Count} app(s)");
        ClearItems();

        try
        {
            var results = await Task.Run(() =>
                JunkManager.FindJunk(uninstalledApps, _knownApplications, progress =>
                {
                    if (!string.IsNullOrWhiteSpace(progress.Message))
                    {
                        Application.Current?.Dispatcher.BeginInvoke(() =>
                            StatusMessage = $"Scanning: {progress.Message}");
                    }
                }).ToList());

            PopulateResults(results);
            StatusMessage = results.Count == 0
                ? "Clean! No leftovers were detected."
                : $"Found {results.Count} leftover item(s). Review carefully before deleting.";
            AppLogger.Info("Leftovers", $"Post-uninstall scan found {results.Count} items");
        }
        catch (Exception ex)
        {
            AppLogger.Error("Leftovers", "Post-uninstall leftover scan failed", ex);
            StatusMessage = $"Leftover scan failed: {ex.Message}";
        }
        finally
        {
            IsScanning = false;
        }
    }

    [RelayCommand]
    private void SelectSafeOnly()
    {
        foreach (var item in _allItems)
            item.IsSelected = item.Confidence is ConfidenceLevel.VeryGood or ConfidenceLevel.Good;
        UpdateSelectedStats();
    }

    [RelayCommand]
    private void ClearSelection()
    {
        foreach (var item in _allItems)
            item.IsSelected = false;
        UpdateSelectedStats();
    }

    [RelayCommand]
    private void OpenItem(JunkItemViewModel? item)
    {
        if (item is null)
            return;

        try { item.Junk.Open(); }
        catch { }
    }

    [RelayCommand]
    private async Task DeleteSelectedAsync()
    {
        if (!CanDeleteSelected)
            return;

        var selected = _allItems.Where(x => x.IsSelected).ToList();
        if (selected.Count == 0)
            return;

        var backupNote = BackupBeforeDelete
            ? "\n\nA backup of selected items will be created before deletion."
            : string.Empty;

        var confirm = MessageBox.Show(
            $"Permanently delete {selected.Count} selected leftover item(s)?{backupNote}",
            "Confirm Leftover Cleanup",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (confirm != MessageBoxResult.Yes)
            return;

        string? backupDir = null;
        if (BackupBeforeDelete)
        {
            backupDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BulkCrapUninstaller.ModernUI",
                "Backups",
                $"Leftovers_{DateTime.Now:yyyy-MM-dd_HHmmss}");
            Directory.CreateDirectory(backupDir);
        }

        IsScanning = true;
        StatusMessage = BackupBeforeDelete
            ? $"Backing up and deleting {selected.Count} item(s)..."
            : $"Deleting {selected.Count} item(s)...";

        var deleted = 0;
        var failed = 0;
        var removed = new List<JunkItemViewModel>();

        await Task.Run(() =>
        {
            foreach (var item in selected)
            {
                try
                {
                    if (backupDir is not null)
                    {
                        try { item.Junk.Backup(backupDir); } catch { }
                    }

                    item.Junk.Delete();
                    deleted++;
                    removed.Add(item);
                }
                catch
                {
                    failed++;
                }
            }
        });

        foreach (var r in removed)
        {
            r.PropertyChanged -= Item_PropertyChanged;
            _allItems.Remove(r);
            Items.Remove(r);
        }

        UpdateSelectedStats();
        var backupSummary = backupDir is not null ? $" Backup saved to {backupDir}." : string.Empty;
        StatusMessage = failed == 0
            ? $"Deleted {deleted} leftover item(s) successfully.{backupSummary}"
            : $"Deleted {deleted} item(s); {failed} could not be removed.{backupSummary}";
        AppLogger.Info("Leftovers", $"Cleanup complete: {deleted} deleted, {failed} failed");
        IsScanning = false;
    }

    private void PopulateResults(IEnumerable<UninstallTools.Junk.Containers.IJunkResult> results)
    {
        foreach (var r in results.OrderByDescending(x => x.Confidence.GetConfidence()))
        {
            var vm = new JunkItemViewModel(r);
            vm.PropertyChanged += Item_PropertyChanged;
            _allItems.Add(vm);
        }
        ApplyFilter();
        UpdateSelectedStats();
    }

    private void ApplyFilter()
    {
        IEnumerable<JunkItemViewModel> query = _allItems;
        query = ConfidenceFilter switch
        {
            "VeryGood" => query.Where(x => x.Confidence == ConfidenceLevel.VeryGood),
            "Good" => query.Where(x => x.Confidence == ConfidenceLevel.Good),
            "Questionable" => query.Where(x => x.Confidence == ConfidenceLevel.Questionable),
            "Bad" => query.Where(x => x.Confidence == ConfidenceLevel.Bad),
            _ => query
        };

        Items.Clear();
        foreach (var item in query)
            Items.Add(item);
    }

    private void ClearItems()
    {
        foreach (var old in _allItems)
            old.PropertyChanged -= Item_PropertyChanged;
        _allItems.Clear();
        Items.Clear();
        UpdateSelectedStats();
    }

    private void Item_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(JunkItemViewModel.IsSelected))
            UpdateSelectedStats();
    }

    private void UpdateSelectedStats()
    {
        var selected = _allItems.Where(x => x.IsSelected).ToList();
        SelectedCount = selected.Count;
        SelectedReviewCount = selected.Count(x => x.Confidence == ConfidenceLevel.Questionable);
        var nextRiskyCount = selected.Count(x => x.Confidence == ConfidenceLevel.Bad);

        if (nextRiskyCount != SelectedRiskyCount)
            RiskyAcknowledged = false;

        SelectedRiskyCount = nextRiskyCount;
        HasSelectedReview = SelectedReviewCount > 0;
        HasSelectedRisky = SelectedRiskyCount > 0;
        UpdateDeleteGate();
    }

    private void UpdateDeleteGate()
    {
        CanDeleteSelected = SelectedCount > 0 && (!HasSelectedRisky || RiskyAcknowledged);
    }
}

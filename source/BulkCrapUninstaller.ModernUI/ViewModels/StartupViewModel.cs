using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using BulkCrapUninstaller.ModernUI.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UninstallTools.Startup;

namespace BulkCrapUninstaller.ModernUI.ViewModels;

public sealed partial class StartupViewModel : ObservableObject
{
    private readonly List<StartupItemViewModel> _allItems = new();

    public ObservableCollection<StartupItemViewModel> Items { get; } = new();

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private string _statusFilter = "All";

    [ObservableProperty]
    private int _enabledCount;

    [ObservableProperty]
    private int _totalCount;

    [RelayCommand]
    public async Task LoadStartupItemsAsync()
    {
        if (IsLoading)
            return;

        IsLoading = true;
        try
        {
            var entries = await Task.Run(() => StartupManager.GetAllStartupItems().ToList());
            _allItems.Clear();
            foreach (var e in entries.OrderBy(x => x.ProgramName))
                _allItems.Add(new StartupItemViewModel(e));

            ApplyFilter();
        }
        finally
        {
            IsLoading = false;
        }
    }

    partial void OnSearchQueryChanged(string value) => ApplyFilter();
    partial void OnStatusFilterChanged(string value) => ApplyFilter();

    [RelayCommand]
    private void SetStatusFilter(string filter) => StatusFilter = filter;

    private void ApplyFilter()
    {
        IEnumerable<StartupItemViewModel> query = _allItems;

        query = StatusFilter switch
        {
            "Enabled" => query.Where(x => x.IsEnabled),
            "Disabled" => query.Where(x => !x.IsEnabled),
            _ => query
        };

        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            var term = SearchQuery.Trim();
            query = query.Where(x =>
                x.ProgramName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Company.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Location.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Command.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        Items.Clear();
        foreach (var item in query)
            Items.Add(item);

        TotalCount = _allItems.Count;
        EnabledCount = _allItems.Count(x => x.IsEnabled);
    }

    [RelayCommand]
    private void OpenLocation(StartupItemViewModel? item)
    {
        if (item is null)
            return;

        try { StartupManager.OpenStartupEntryLocations(new[] { item.Entry }); }
        catch { }
    }

    [RelayCommand]
    private void BackupItem(StartupItemViewModel? item)
    {
        if (item is null)
            return;

        try
        {
            var backupDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BulkCrapUninstaller.ModernUI",
                "Backups",
                "Startup");
            Directory.CreateDirectory(backupDir);
            item.Entry.CreateBackup(backupDir);
            MessageBox.Show($"Backed up \"{item.ProgramName}\" to:\n{backupDir}", "Startup Backup Created", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Backup failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    [RelayCommand]
    private void DeleteItem(StartupItemViewModel? item)
    {
        if (item is null)
            return;

        var confirm = MessageBox.Show(
            $"Permanently delete startup entry \"{item.ProgramName}\"?",
            "Delete Startup Entry",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (confirm != MessageBoxResult.Yes)
            return;

        try
        {
            item.Entry.Delete();
            _allItems.Remove(item);
            Items.Remove(item);
            TotalCount = _allItems.Count;
            EnabledCount = _allItems.Count(x => x.IsEnabled);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not delete startup entry: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}

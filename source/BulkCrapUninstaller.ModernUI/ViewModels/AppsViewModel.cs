using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Data;
using BulkCrapUninstaller.ModernUI.Models;
using BulkCrapUninstaller.ModernUI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Klocman.IO;
using Klocman.Tools;
using Microsoft.Win32;
using UninstallTools;
using UninstallTools.Factory;
using UninstallTools.Lists;
using UninstallTools.Uninstaller;

namespace BulkCrapUninstaller.ModernUI.ViewModels;

public sealed partial class AppsViewModel : ObservableObject
{
    private readonly LeftoversViewModel _leftoversVm;
    private readonly List<AppItemViewModel> _allItems = new();

    public ObservableCollection<AppItemViewModel> FilteredItems { get; } = new();
    public ICollectionView FilteredView { get; }

    [ObservableProperty]
    private AppItemViewModel? _activeItem;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _loadingStatus = "Scanning installed applications...";

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private string _activeFilter = "All";

    [ObservableProperty]
    private string _sortBy = "Name";

    [ObservableProperty]
    private string _groupBy = "None";

    [ObservableProperty]
    private int _totalCount;

    [ObservableProperty]
    private int _visibleCount;

    [ObservableProperty]
    private int _selectedCount;

    [ObservableProperty]
    private string _totalSizeFormatted = "0 MB";

    [ObservableProperty]
    private string _selectedSizeFormatted = "0 MB";

    public double RowHeight => App.Settings.Current.UseCompactDensity ? 30.0 : 38.0;

    public void RefreshDensity()
    {
        OnPropertyChanged(nameof(RowHeight));
    }

    public IReadOnlyList<ApplicationUninstallerEntry> AllRawEntries =>
        _allItems.Select(x => x.Entry).ToList();

    public AppsViewModel(LeftoversViewModel leftoversVm)
    {
        _leftoversVm = leftoversVm;
        FilteredView = CollectionViewSource.GetDefaultView(FilteredItems);
    }

    [RelayCommand]
    public async Task LoadAppsAsync()
    {
        if (IsLoading)
            return;

        IsLoading = true;
        LoadingStatus = "Scanning installed applications...";
        AppLogger.Info("Apps", "Starting installed applications scan");

        try
        {
            App.ConfigureUninstallTools();

            var entries = await Task.Run(() =>
                ApplicationUninstallerFactory.GetUninstallerEntries(progress =>
                {
                    if (!string.IsNullOrWhiteSpace(progress.Message))
                    {
                        Application.Current?.Dispatcher.BeginInvoke(() =>
                            LoadingStatus = progress.Message);
                    }
                }));

            var items = await Task.Run(() =>
                entries.Select(e => new AppItemViewModel(e)).ToList());

            foreach (var old in _allItems)
                old.PropertyChanged -= Item_PropertyChanged;

            _allItems.Clear();
            foreach (var item in items)
            {
                item.PropertyChanged += Item_PropertyChanged;
                _allItems.Add(item);
            }

            _leftoversVm.UpdateKnownApplications(entries);
            ApplyFilters();
            UpdateSelectionStats();
            AppLogger.Info("Apps", $"Scan complete: {entries.Count} total apps, {VisibleCount} visible");
        }
        catch (Exception ex)
        {
            AppLogger.Error("Apps", "Application scan failed", ex);
            LoadingStatus = $"Scan failed: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void Item_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppItemViewModel.IsSelected))
            UpdateSelectionStats();
    }

    partial void OnSearchQueryChanged(string value) => ApplyFilters();
    partial void OnActiveFilterChanged(string value) => ApplyFilters();
    partial void OnSortByChanged(string value) => ApplyFilters();
    partial void OnGroupByChanged(string value) => ApplyGrouping();

    [RelayCommand]
    private void SetFilter(string filter) => ActiveFilter = filter;

    [RelayCommand]
    private void SelectAllVisible()
    {
        foreach (var item in FilteredItems)
            item.IsSelected = true;
        UpdateSelectionStats();
    }

    [RelayCommand]
    private void ClearSelection()
    {
        foreach (var item in _allItems)
            item.IsSelected = false;
        UpdateSelectionStats();
    }

    [RelayCommand]
    private void OpenInstallLocation(AppItemViewModel? item)
    {
        var target = item ?? ActiveItem;
        if (target is null || !target.HasInstallLocation)
            return;

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = target.Entry.InstallLocation,
                UseShellExecute = true
            });
        }
        catch { }
    }

    [RelayCommand]
    private void OpenWebsite(AppItemViewModel? item)
    {
        var target = item ?? ActiveItem;
        var uri = target?.Entry.GetAboutUri();
        if (uri is null)
            return;

        try
        {
            Process.Start(new ProcessStartInfo { FileName = uri.AbsoluteUri, UseShellExecute = true });
        }
        catch { }
    }

    [RelayCommand]
    private void OpenRegistryKey(AppItemViewModel? item)
    {
        var target = item ?? ActiveItem;
        if (target is null || !target.HasRegistryPath)
            return;

        try
        {
            RegistryTools.OpenRegKeyInRegedit(target.Entry.RegistryPath);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not open Registry Editor: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    [RelayCommand]
    private void SearchOnline(AppItemViewModel? item)
    {
        var target = item ?? ActiveItem;
        if (target is null)
            return;

        var query = Uri.EscapeDataString($"{target.DisplayName} {target.Publisher}".Trim());
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = $"https://www.google.com/search?q={query}",
                UseShellExecute = true
            });
        }
        catch { }
    }

    [RelayCommand]
    private async Task VerifyCertificateAsync(AppItemViewModel? item)
    {
        var target = item ?? ActiveItem;
        if (target is null)
            return;

        target.CertificateStatus = "Verifying...";
        await Task.Run(target.VerifyCertificate);
    }

    [RelayCommand]
    private async Task ModifyOrRepairAsync(AppItemViewModel? item)
    {
        var target = item ?? ActiveItem;
        if (target is null || !target.CanModify)
            return;

        try
        {
            await Task.Run(() =>
            {
                if (!string.IsNullOrWhiteSpace(target.Entry.ModifyPath))
                    target.Entry.Modify(false);
                else if (target.Entry.UninstallerKind == UninstallerType.Msiexec && target.Entry.BundleProviderKey != Guid.Empty)
                    target.Entry.UninstallUsingMsi(MsiUninstallModes.InstallModify, false);
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Modify / Repair failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    [RelayCommand]
    private async Task DeleteRegistryEntryOnlyAsync(AppItemViewModel? item)
    {
        var target = item ?? ActiveItem;
        if (target is null || !target.HasRegistryPath)
            return;

        var confirm = MessageBox.Show(
            $"Remove ONLY the registry uninstall entry for \"{target.DisplayName}\"?\n\nRegistry path:\n{target.RegistryPath}\n\nThis will NOT run the uninstaller or delete program files. Use this only for broken/already-removed entries.",
            "Delete Registry Entry",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (confirm != MessageBoxResult.Yes)
            return;

        try
        {
            RegistryTools.RemoveRegistryKey(target.Entry.RegistryPath);
            await LoadAppsAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not delete registry key: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    [RelayCommand]
    private void ImportUninstallList()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Import BCU Uninstall List",
            Filter = "BCU Uninstall List (*.bcul)|*.bcul|All files (*.*)|*.*"
        };

        if (dialog.ShowDialog() != true)
            return;

        try
        {
            var list = UninstallList.ReadFromFile(dialog.FileName);
            var matched = 0;
            foreach (var item in _allItems)
            {
                var isMatch = list.TestEntry(item.Entry) == true;
                item.IsSelected = isMatch;
                if (isMatch) matched++;
            }

            UpdateSelectionStats();
            MessageBox.Show(
                $"Imported uninstall list.\n\nMatched and selected {matched} application(s).",
                "Uninstall List Imported",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to read uninstall list: {ex.Message}", "Import Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    [RelayCommand]
    private void SaveSelectionAsUninstallList()
    {
        var selected = GetSelectedItems();
        if (selected.Count == 0)
        {
            MessageBox.Show("Select at least one application first to save a .bcul uninstall list.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var dialog = new SaveFileDialog
        {
            Title = "Save BCU Uninstall List",
            Filter = "BCU Uninstall List (*.bcul)|*.bcul",
            FileName = "uninstall-list.bcul"
        };

        if (dialog.ShowDialog() != true)
            return;

        try
        {
            var filters = selected.Select(item => new Filter(item.DisplayName, false,
                new FilterCondition
                {
                    TargetPropertyId = nameof(ApplicationUninstallerEntry.DisplayName),
                    FilterText = item.Entry.DisplayName,
                    ComparisonMethod = ComparisonMethod.Equals
                })).ToList();

            var list = new UninstallList(filters);
            list.SaveToFile(dialog.FileName);
            MessageBox.Show($"Saved {selected.Count} application(s) to:\n{dialog.FileName}", "List Saved", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to save uninstall list: {ex.Message}", "Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    [RelayCommand]
    private void ExportApplications(string format)
    {
        var entries = FilteredItems.Select(x => x.Entry).ToList();
        if (entries.Count == 0)
            return;

        var ext = format.ToLowerInvariant();
        var dialog = new SaveFileDialog
        {
            Title = $"Export Installed Applications ({ext.ToUpperInvariant()})",
            Filter = ext switch
            {
                "json" => "JSON File (*.json)|*.json",
                "xml" => "XML File (*.xml)|*.xml",
                _ => "CSV File (*.csv)|*.csv"
            },
            FileName = $"installed-apps.{ext}"
        };

        if (dialog.ShowDialog() != true)
            return;

        try
        {
            switch (ext)
            {
                case "json":
                    ApplicationEntrySerializer.SerializeApplicationEntriesToJson(dialog.FileName, entries);
                    break;
                case "xml":
                    ApplicationEntrySerializer.SerializeApplicationEntries(dialog.FileName, entries);
                    break;
                default:
                    ExportToCsv(dialog.FileName, FilteredItems);
                    break;
            }

            MessageBox.Show($"Exported {entries.Count} application(s) to:\n{dialog.FileName}", "Export Complete", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Export failed: {ex.Message}", "Export Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private static void ExportToCsv(string path, IEnumerable<AppItemViewModel> items)
    {
        static string Esc(string? s) => $"\"{(s ?? string.Empty).Replace("\"", "\"\"")}\"";

        var sb = new StringBuilder();
        sb.AppendLine("DisplayName,Publisher,Version,Size,InstallDate,Source,Architecture,InstallLocation,UninstallString");
        foreach (var item in items)
        {
            sb.AppendLine(string.Join(",",
                Esc(item.DisplayName),
                Esc(item.Publisher),
                Esc(item.Version),
                Esc(item.SizeFormatted),
                Esc(item.InstallDateFormatted),
                Esc(item.SourceBadge),
                Esc(item.Architecture),
                Esc(item.InstallLocation),
                Esc(item.UninstallString)));
        }
        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
    }

    public List<AppItemViewModel> GetSelectedItems() =>
        _allItems.Where(x => x.IsSelected).ToList();

    public void ApplyFilters()
    {
        var settings = App.Settings.Current;
        IEnumerable<AppItemViewModel> query = _allItems;

        if (ActiveFilter != "System" && !settings.ShowSystemComponents)
            query = query.Where(x => !x.IsSystemComponent);

        if (!settings.ShowUpdates)
            query = query.Where(x => !x.IsUpdate);

        if (!settings.ShowProtectedApps)
            query = query.Where(x => !x.IsProtected);

        query = ActiveFilter switch
        {
            "Desktop" => query.Where(x => !x.IsStoreApp && !x.IsSystemComponent),
            "Store" => query.Where(x => x.IsStoreApp),
            "Large" => query.Where(x => x.SizeKb >= 250 * 1024),
            "Quiet" => query.Where(x => x.QuietPossible),
            "System" => query.Where(x => x.IsSystemComponent),
            _ => query
        };

        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            var term = SearchQuery.Trim();
            query = query.Where(x =>
                x.DisplayName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Publisher.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.SourceBadge.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.CustomNote.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        query = SortBy switch
        {
            "Size" => query.OrderByDescending(x => x.SizeKb).ThenBy(x => x.DisplayName),
            "Date" => query.OrderByDescending(x => x.InstallDate).ThenBy(x => x.DisplayName),
            "Publisher" => query.OrderBy(x => x.Publisher).ThenBy(x => x.DisplayName),
            _ => query.OrderBy(x => x.DisplayName, StringComparer.CurrentCultureIgnoreCase)
        };

        var result = query.ToList();

        FilteredItems.Clear();
        foreach (var item in result)
            FilteredItems.Add(item);

        ApplyGrouping();

        TotalCount = _allItems.Count;
        VisibleCount = result.Count;
        var totalKb = result.Sum(x => x.SizeKb);
        TotalSizeFormatted = FileSize.FromKilobytes(totalKb).ToString();
    }

    private void ApplyGrouping()
    {
        FilteredView.GroupDescriptions.Clear();
        var prop = GroupBy switch
        {
            "Publisher" => nameof(AppItemViewModel.Publisher),
            "Source" => nameof(AppItemViewModel.SourceBadge),
            "Architecture" => nameof(AppItemViewModel.Architecture),
            _ => null
        };

        if (prop is not null)
            FilteredView.GroupDescriptions.Add(new PropertyGroupDescription(prop));
    }

    private void UpdateSelectionStats()
    {
        var selected = _allItems.Where(x => x.IsSelected).ToList();
        SelectedCount = selected.Count;
        SelectedSizeFormatted = FileSize.FromKilobytes(selected.Sum(x => x.SizeKb)).ToString();
    }
}

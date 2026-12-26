using System.Windows;
using System.Windows.Controls;
using BulkCrapUninstaller.ModernUI.Models;
using BulkCrapUninstaller.ModernUI.ViewModels;
using BulkCrapUninstaller.ModernUI.Views.Dialogs;
using UninstallTools;

namespace BulkCrapUninstaller.ModernUI.Views.Pages;

public partial class AppsPage : UserControl
{
    private readonly AppsViewModel _viewModel;
    private readonly Action _navigateToLeftovers;

    public AppsPage(AppsViewModel viewModel, Action navigateToLeftovers)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _navigateToLeftovers = navigateToLeftovers;
        DataContext = _viewModel;
    }

    private void FilterPill_Click(object sender, RoutedEventArgs e)
    {
        if (sender is RadioButton rb && rb.Tag is string tag)
            _viewModel.SetFilterCommand.Execute(tag);
    }

    private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_viewModel is null) return;
        if (sender is ComboBox combo && combo.SelectedItem is ComboBoxItem item && item.Tag is string tag)
            _viewModel.SortBy = tag;
    }

    private void GroupCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_viewModel is null) return;
        if (sender is ComboBox combo && combo.SelectedItem is ComboBoxItem item && item.Tag is string tag)
            _viewModel.GroupBy = tag;
    }

    private AppItemViewModel? GetContextTarget(object sender)
    {
        if (sender is MenuItem mi && mi.DataContext is AppItemViewModel vm)
            return vm;
        return _viewModel.ActiveItem;
    }

    // Inspector button handlers
    private void OpenFolder_Click(object sender, RoutedEventArgs e) => _viewModel.OpenInstallLocationCommand.Execute(_viewModel.ActiveItem);
    private void OpenRegedit_Click(object sender, RoutedEventArgs e) => _viewModel.OpenRegistryKeyCommand.Execute(_viewModel.ActiveItem);
    private void SearchOnline_Click(object sender, RoutedEventArgs e) => _viewModel.SearchOnlineCommand.Execute(_viewModel.ActiveItem);
    private void VerifyCert_Click(object sender, RoutedEventArgs e) => _viewModel.VerifyCertificateCommand.Execute(_viewModel.ActiveItem);
    private void ModifySingle_Click(object sender, RoutedEventArgs e) => _viewModel.ModifyOrRepairCommand.Execute(_viewModel.ActiveItem);
    private void DeleteRegOnly_Click(object sender, RoutedEventArgs e) => _viewModel.DeleteRegistryEntryOnlyCommand.Execute(_viewModel.ActiveItem);

    // Context menu handlers
    private void ContextModify_Click(object sender, RoutedEventArgs e) => _viewModel.ModifyOrRepairCommand.Execute(GetContextTarget(sender));
    private void ContextOpenFolder_Click(object sender, RoutedEventArgs e) => _viewModel.OpenInstallLocationCommand.Execute(GetContextTarget(sender));
    private void ContextOpenRegedit_Click(object sender, RoutedEventArgs e) => _viewModel.OpenRegistryKeyCommand.Execute(GetContextTarget(sender));
    private void ContextSearchOnline_Click(object sender, RoutedEventArgs e) => _viewModel.SearchOnlineCommand.Execute(GetContextTarget(sender));
    private void ContextDeleteRegOnly_Click(object sender, RoutedEventArgs e) => _viewModel.DeleteRegistryEntryOnlyCommand.Execute(GetContextTarget(sender));

    private async void ContextUninstall_Click(object sender, RoutedEventArgs e)
    {
        if (GetContextTarget(sender) is { } target)
            await RunUninstallFlowAsync(new[] { target.Entry }, preferQuiet: false, simulate: false);
    }

    private async void ContextQuietUninstall_Click(object sender, RoutedEventArgs e)
    {
        if (GetContextTarget(sender) is { } target)
            await RunUninstallFlowAsync(new[] { target.Entry }, preferQuiet: true, simulate: false);
    }

    private async void ContextDryRun_Click(object sender, RoutedEventArgs e)
    {
        if (GetContextTarget(sender) is { } target)
            await RunUninstallFlowAsync(new[] { target.Entry }, preferQuiet: true, simulate: true);
    }

    private async void UninstallSingle_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.ActiveItem is not null)
            await RunUninstallFlowAsync(new[] { _viewModel.ActiveItem.Entry }, App.Settings.Current.PreferQuietUninstall, simulate: false);
    }

    private async void DryRunSingle_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.ActiveItem is not null)
            await RunUninstallFlowAsync(new[] { _viewModel.ActiveItem.Entry }, preferQuiet: true, simulate: true);
    }

    private async void UninstallSelected_Click(object sender, RoutedEventArgs e)
    {
        var selected = _viewModel.GetSelectedItems().Select(x => x.Entry).ToList();
        if (selected.Count > 0)
            await RunUninstallFlowAsync(selected, preferQuiet: false, simulate: false);
    }

    private async void UninstallQuiet_Click(object sender, RoutedEventArgs e)
    {
        var selected = _viewModel.GetSelectedItems().Select(x => x.Entry).ToList();
        if (selected.Count > 0)
            await RunUninstallFlowAsync(selected, preferQuiet: true, simulate: false);
    }

    private async void DryRunSelected_Click(object sender, RoutedEventArgs e)
    {
        var selected = _viewModel.GetSelectedItems().Select(x => x.Entry).ToList();
        if (selected.Count > 0)
            await RunUninstallFlowAsync(selected, preferQuiet: true, simulate: true);
    }

    public async Task RunUninstallFlowAsync(IReadOnlyList<ApplicationUninstallerEntry> rawTargets, bool preferQuiet, bool simulate)
    {
        if (!simulate)
        {
            var names = string.Join("\n• ", rawTargets.Take(8).Select(x => x.DisplayName));
            if (rawTargets.Count > 8)
                names += $"\n... and {rawTargets.Count - 8} more";

            var modeLabel = preferQuiet ? "Quiet (Silent where supported)" : "Standard";
            var confirm = MessageBox.Show(
                $"Uninstall {rawTargets.Count} application(s) using {modeLabel} mode?\n\n• {names}\n\nThis action permanently removes the selected software.",
                "Confirm Bulk Uninstall",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;
        }

        var dialog = new UninstallProgressWindow(rawTargets, preferQuiet, simulate)
        {
            Owner = Window.GetWindow(this)
        };
        dialog.ShowDialog();

        if (!simulate)
            await _viewModel.LoadAppsAsync();

        if (dialog.ScanLeftoversRequested)
        {
            _navigateToLeftovers();
            if (Window.GetWindow(this)?.DataContext is MainWindowViewModel mainVm)
                await mainVm.LeftoversVm.ScanAfterUninstallAsync(rawTargets);
        }
    }
}

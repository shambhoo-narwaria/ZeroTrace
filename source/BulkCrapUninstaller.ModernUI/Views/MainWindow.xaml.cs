using System.Windows;
using System.Windows.Controls;
using BulkCrapUninstaller.ModernUI.Services;
using BulkCrapUninstaller.ModernUI.ViewModels;
using BulkCrapUninstaller.ModernUI.Views.Pages;
using Wpf.Ui.Controls;

namespace BulkCrapUninstaller.ModernUI.Views;

public partial class MainWindow : FluentWindow
{
    private readonly MainWindowViewModel _viewModel;
    private readonly AppsPage _appsPage;
    private readonly LeftoversPage _leftoversPage;
    private readonly StartupPage _startupPage;
    private readonly ToolsPage _toolsPage;
    private readonly SettingsPage _settingsPage;

    public MainWindow()
    {
        InitializeComponent();
        AppLogger.Info("MainWindow", "MainWindow XAML initialized");

        _viewModel = new MainWindowViewModel();
        DataContext = _viewModel;

        _appsPage = new AppsPage(_viewModel.AppsVm, NavigateToLeftovers);
        _leftoversPage = new LeftoversPage(_viewModel.LeftoversVm);
        _startupPage = new StartupPage(_viewModel.StartupVm);
        _toolsPage = new ToolsPage(_viewModel, _appsPage, NavigateToLeftovers);
        _settingsPage = new SettingsPage(_viewModel.SettingsVm);

        PageHost.Content = _appsPage;
        AppLogger.Info("MainWindow", "All pages created and AppsPage loaded");
    }

    private async void MainWindow_OnLoaded(object sender, RoutedEventArgs e)
    {
        await _viewModel.AppsVm.LoadAppsAsync();
    }

    private void NavigateToLeftovers()
    {
        NavList.SelectedIndex = 1;
    }

    private async void NavList_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PageHost is null || NavList.SelectedItem is not ListBoxItem item)
            return;

        AppLogger.Info("Navigation", $"Switched page to {item.Tag}");

        switch (item.Tag as string)
        {
            case "Apps":
                PageHost.Content = _appsPage;
                break;
            case "Leftovers":
                PageHost.Content = _leftoversPage;
                break;
            case "Startup":
                PageHost.Content = _startupPage;
                if (_viewModel.StartupVm.Items.Count == 0 && !_viewModel.StartupVm.IsLoading)
                    await _viewModel.StartupVm.LoadStartupItemsAsync();
                break;
            case "Tools":
                PageHost.Content = _toolsPage;
                break;
            case "Settings":
                PageHost.Content = _settingsPage;
                break;
        }
    }
}

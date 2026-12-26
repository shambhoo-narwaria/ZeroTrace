using System.Windows;
using System.Windows.Controls;
using BulkCrapUninstaller.ModernUI.Models;
using BulkCrapUninstaller.ModernUI.ViewModels;

namespace BulkCrapUninstaller.ModernUI.Views.Pages;

public partial class StartupPage : UserControl
{
    private readonly StartupViewModel _viewModel;

    public StartupPage(StartupViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;
    }

    private void StatusPill_Click(object sender, RoutedEventArgs e)
    {
        if (sender is RadioButton rb && rb.Tag is string tag)
            _viewModel.SetStatusFilterCommand.Execute(tag);
    }

    private void BackupItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is StartupItemViewModel item)
            _viewModel.BackupItemCommand.Execute(item);
    }

    private void OpenLocation_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is StartupItemViewModel item)
            _viewModel.OpenLocationCommand.Execute(item);
    }

    private void DeleteItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is StartupItemViewModel item)
            _viewModel.DeleteItemCommand.Execute(item);
    }
}

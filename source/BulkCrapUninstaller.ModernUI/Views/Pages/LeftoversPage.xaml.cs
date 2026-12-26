using System.Windows;
using System.Windows.Controls;
using BulkCrapUninstaller.ModernUI.Models;
using BulkCrapUninstaller.ModernUI.ViewModels;

namespace BulkCrapUninstaller.ModernUI.Views.Pages;

public partial class LeftoversPage : UserControl
{
    private readonly LeftoversViewModel _viewModel;

    public LeftoversPage(LeftoversViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;
    }

    private void ConfidencePill_Click(object sender, RoutedEventArgs e)
    {
        if (sender is RadioButton rb && rb.Tag is string tag)
            _viewModel.SetConfidenceFilterCommand.Execute(tag);
    }

    private void OpenItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is JunkItemViewModel item)
            _viewModel.OpenItemCommand.Execute(item);
    }
}

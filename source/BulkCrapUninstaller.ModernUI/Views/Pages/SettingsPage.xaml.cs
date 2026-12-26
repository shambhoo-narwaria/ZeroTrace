using System.Windows.Controls;
using BulkCrapUninstaller.ModernUI.ViewModels;

namespace BulkCrapUninstaller.ModernUI.Views.Pages;

public partial class SettingsPage : UserControl
{
    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}

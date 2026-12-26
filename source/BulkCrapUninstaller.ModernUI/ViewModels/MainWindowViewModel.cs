using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BulkCrapUninstaller.ModernUI.ViewModels;

public sealed partial class MainWindowViewModel : ObservableObject
{
    public AppsViewModel AppsVm { get; }
    public LeftoversViewModel LeftoversVm { get; }
    public StartupViewModel StartupVm { get; }
    public SettingsViewModel SettingsVm { get; }

    [ObservableProperty]
    private bool _isDarkTheme;

    [ObservableProperty]
    private string _themeTooltip = "Switch to Light Mode";

    public MainWindowViewModel()
    {
        _isDarkTheme = App.Settings.Current.IsDarkTheme;
        UpdateThemeTooltip();

        LeftoversVm = new LeftoversViewModel();
        AppsVm = new AppsViewModel(LeftoversVm);
        StartupVm = new StartupViewModel();
        SettingsVm = new SettingsViewModel(this);
    }

    [RelayCommand]
    private void ToggleTheme()
    {
        SetTheme(!IsDarkTheme);
    }

    public void SetTheme(bool isDark)
    {
        IsDarkTheme = isDark;
        App.Settings.Current.IsDarkTheme = isDark;
        App.Settings.Save();
        App.ApplyTheme(isDark);
        UpdateThemeTooltip();
    }

    private void UpdateThemeTooltip()
    {
        ThemeTooltip = IsDarkTheme ? "Switch to Light Mode" : "Switch to Dark Mode";
    }
}

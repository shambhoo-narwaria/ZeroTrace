using CommunityToolkit.Mvvm.ComponentModel;
using UninstallTools.Startup;

namespace BulkCrapUninstaller.ModernUI.Models;

public sealed partial class StartupItemViewModel : ObservableObject
{
    public StartupEntryBase Entry { get; }

    [ObservableProperty]
    private bool _isEnabled;

    [ObservableProperty]
    private string? _errorMessage;

    public string ProgramName => string.IsNullOrWhiteSpace(Entry.ProgramName)
        ? (Entry.EntryLongName ?? "(Unnamed)")
        : Entry.ProgramName;

    public string Company => string.IsNullOrWhiteSpace(Entry.Company) ? "Unknown publisher" : Entry.Company;
    public string Location => Entry.ParentShortName ?? Entry.ParentLongName ?? "Startup";
    public string Command => Entry.Command ?? Entry.CommandFilePath ?? string.Empty;

    public StartupItemViewModel(StartupEntryBase entry)
    {
        Entry = entry;
        _isEnabled = !entry.Disabled;
    }

    partial void OnIsEnabledChanged(bool value)
    {
        try
        {
            if (Entry.Disabled == value)
            {
                Entry.Disabled = !value;
                ErrorMessage = null;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            // Revert silently if system denied change
            _isEnabled = !Entry.Disabled;
            OnPropertyChanged(nameof(IsEnabled));
        }
    }
}

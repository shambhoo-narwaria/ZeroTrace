using CommunityToolkit.Mvvm.ComponentModel;
using UninstallTools.Uninstaller;

namespace BulkCrapUninstaller.ModernUI.Models;

public sealed partial class UninstallQueueItem : ObservableObject
{
    public BulkUninstallEntry Entry { get; }

    public string DisplayName => Entry.UninstallerEntry.DisplayName;
    public string ModeText => Entry.IsSilentPossible ? "Quiet" : "Standard";

    [ObservableProperty]
    private UninstallStatus _status;

    [ObservableProperty]
    private string _statusText = "Waiting";

    [ObservableProperty]
    private string? _errorMessage;

    public UninstallQueueItem(BulkUninstallEntry entry)
    {
        Entry = entry;
        Sync();
    }

    public void Sync()
    {
        Status = Entry.CurrentStatus;
        ErrorMessage = Entry.CurrentError?.Message;
        StatusText = Entry.CurrentStatus switch
        {
            UninstallStatus.Waiting => "Waiting",
            UninstallStatus.Uninstalling => "Uninstalling...",
            UninstallStatus.Completed => "Completed",
            UninstallStatus.Failed => string.IsNullOrEmpty(ErrorMessage) ? "Failed" : $"Failed: {ErrorMessage}",
            UninstallStatus.Skipped => "Skipped",
            UninstallStatus.Protected => "Protected",
            UninstallStatus.Invalid => "Invalid",
            _ => Entry.CurrentStatus.ToString()
        };
    }
}

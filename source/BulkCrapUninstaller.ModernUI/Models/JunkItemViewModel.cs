using CommunityToolkit.Mvvm.ComponentModel;
using UninstallTools.Junk.Confidence;
using UninstallTools.Junk.Containers;

namespace BulkCrapUninstaller.ModernUI.Models;

public sealed partial class JunkItemViewModel : ObservableObject
{
    public IJunkResult Junk { get; }

    [ObservableProperty]
    private bool _isSelected;

    public string DisplayName => Junk.GetDisplayName();
    public string AppName => Junk.Application?.DisplayName ?? "Orphaned / Unknown";
    public string Category => Junk.Source?.CategoryName ?? "Leftover";
    public ConfidenceLevel Confidence => Junk.Confidence.GetConfidence();
    public string ConfidenceText => Confidence switch
    {
        ConfidenceLevel.VeryGood => "Very Safe",
        ConfidenceLevel.Good => "Safe",
        ConfidenceLevel.Questionable => "Review",
        ConfidenceLevel.Bad => "Risky",
        _ => "Unknown"
    };
    public string Kind => Junk switch
    {
        FileSystemJunk => "File / Folder",
        RegistryValueJunk => "Registry Value",
        RegistryKeyJunk => "Registry Key",
        StartupJunkNode => "Startup Entry",
        _ => "Item"
    };

    public JunkItemViewModel(IJunkResult junk)
    {
        Junk = junk;
        // Auto-select only high-confidence leftovers by default for safety
        IsSelected = Confidence is ConfidenceLevel.VeryGood or ConfidenceLevel.Good;
    }
}

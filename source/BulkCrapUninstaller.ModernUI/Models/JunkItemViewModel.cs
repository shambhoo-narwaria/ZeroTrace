using CommunityToolkit.Mvvm.ComponentModel;
using UninstallTools.Junk.Confidence;
using UninstallTools.Junk.Containers;
using Wpf.Ui.Controls;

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

    /// <summary>
    /// Mandatory CVD-safe unique geometric glyph per safety tier (WCAG 1.4.1).
    /// </summary>
    public SymbolRegular ConfidenceGlyph => Confidence switch
    {
        ConfidenceLevel.VeryGood => SymbolRegular.ShieldCheckmark24,
        ConfidenceLevel.Good => SymbolRegular.CheckmarkCircle24,
        ConfidenceLevel.Questionable => SymbolRegular.Warning24,
        ConfidenceLevel.Bad => SymbolRegular.ErrorCircle24,
        _ => SymbolRegular.QuestionCircle24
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
        // Rung 1/2 safety rule: Auto-select only Very Safe / Safe items; Review & Risky stay unchecked by default
        IsSelected = Confidence is ConfidenceLevel.VeryGood or ConfidenceLevel.Good;
    }
}

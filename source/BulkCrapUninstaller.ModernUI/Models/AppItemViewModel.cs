using System.IO;
using System.Windows.Media;
using BulkCrapUninstaller.ModernUI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using Klocman.Tools;
using UninstallTools;

namespace BulkCrapUninstaller.ModernUI.Models;

public sealed partial class AppItemViewModel : ObservableObject
{
    public ApplicationUninstallerEntry Entry { get; }

    [ObservableProperty]
    private bool _isSelected;

    [ObservableProperty]
    private string _certificateStatus = "Not checked";

    [ObservableProperty]
    private string _customNote;

    public ImageSource? IconSource { get; }

    public string DisplayName => string.IsNullOrWhiteSpace(Entry.DisplayName) ? "(Unnamed App)" : Entry.DisplayName;
    public string Publisher => string.IsNullOrWhiteSpace(Entry.Publisher) ? "Unknown publisher" : Entry.Publisher;
    public string Version => string.IsNullOrWhiteSpace(Entry.DisplayVersion) ? "—" : Entry.DisplayVersion;
    public long SizeKb => Entry.EstimatedSize.GetKbSize();
    public string SizeFormatted => SizeKb > 0 ? Entry.EstimatedSize.ToString() : "—";
    public DateTime InstallDate => Entry.InstallDate;
    public string InstallDateFormatted => Entry.InstallDate > DateTime.MinValue ? Entry.InstallDate.ToString("yyyy-MM-dd") : "—";
    public string InstallLocation => string.IsNullOrWhiteSpace(Entry.InstallLocation) ? "Not specified" : Entry.InstallLocation;
    public string UninstallString => string.IsNullOrWhiteSpace(Entry.UninstallString) ? "None" : Entry.UninstallString;
    public string QuietUninstallString => string.IsNullOrWhiteSpace(Entry.QuietUninstallString) ? "Not available" : Entry.QuietUninstallString;
    public string RegistryPath => string.IsNullOrWhiteSpace(Entry.RegistryPath) ? "None" : Entry.RegistryPath;
    public string AboutUrl => Entry.AboutUrl ?? string.Empty;

    public string Architecture => Entry.Is64Bit switch
    {
        MachineType.X64 => "64-bit",
        MachineType.X86 => "32-bit",
        _ => "Unknown"
    };

    public bool IsStoreApp => Entry.UninstallerKind == UninstallerType.StoreApp;
    public bool IsSteamApp => Entry.UninstallerKind == UninstallerType.Steam;
    public bool IsSystemComponent => Entry.SystemComponent;
    public bool IsProtected => Entry.IsProtected;
    public bool IsUpdate => Entry.IsUpdate;
    public bool IsOrphaned => Entry.IsOrphaned;
    public bool QuietPossible => Entry.QuietUninstallPossible;
    public bool CanModify => !string.IsNullOrWhiteSpace(Entry.ModifyPath) ||
                             (Entry.UninstallerKind == UninstallerType.Msiexec && Entry.BundleProviderKey != Guid.Empty);
    public bool HasRegistryPath => !string.IsNullOrWhiteSpace(Entry.RegistryPath);
    public bool HasInstallLocation => Entry.IsInstallLocationValid() && Directory.Exists(Entry.InstallLocation);

    public string SourceBadge => Entry.UninstallerKind switch
    {
        UninstallerType.StoreApp => "Microsoft Store",
        UninstallerType.Steam => "Steam",
        UninstallerType.Msiexec => "MSI",
        UninstallerType.InnoSetup => "Inno Setup",
        UninstallerType.Nsis => "NSIS",
        UninstallerType.InstallShield => "InstallShield",
        UninstallerType.Chocolatey => "Chocolatey",
        UninstallerType.WindowsFeature => "Win Feature",
        UninstallerType.WindowsUpdate => "Win Update",
        UninstallerType.Oculus => "Oculus",
        UninstallerType.PowerShell => "PowerShell",
        UninstallerType.SimpleDelete => "Portable",
        _ => "Desktop"
    };

    public AppItemViewModel(ApplicationUninstallerEntry entry)
    {
        Entry = entry;
        IconSource = IconHelper.ToImageSource(entry.GetIcon());
        _customNote = entry.CustomNote ?? string.Empty;

        var cachedValid = entry.IsCertificateValid(onlyStored: true);
        if (cachedValid.HasValue)
            _certificateStatus = cachedValid.Value ? "Signed (Valid)" : "Signed (Unverified)";
    }

    partial void OnCustomNoteChanged(string value)
    {
        try
        {
            Entry.CustomNote = value;
        }
        catch
        {
            // Ignore cache ID missing for entries without cache key
        }
    }

    public void VerifyCertificate()
    {
        try
        {
            var cert = Entry.GetCertificate();
            if (cert is null)
            {
                CertificateStatus = "Unsigned / Not found";
                return;
            }

            var valid = Entry.IsCertificateValid(onlyStored: true);
            var subject = cert.GetNameInfo(System.Security.Cryptography.X509Certificates.X509NameType.SimpleName, false);
            CertificateStatus = valid == true
                ? $"Valid ({subject})"
                : $"Unverified ({subject})";
        }
        catch
        {
            CertificateStatus = "Check failed";
        }
    }
}

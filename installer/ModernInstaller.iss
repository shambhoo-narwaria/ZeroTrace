#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif

#ifndef SourceDir
  #define SourceDir "..\releases\stage-win-x64"
#endif

#ifndef OutputDir
  #define OutputDir "..\releases"
#endif

[Setup]
AppId={{7F6A3B21-4C9E-4B18-9F8D-5A2E6C10B9D1}
AppName=Bulk Crap Uninstaller (Modern UI)
AppVersion={#AppVersion}
AppPublisher=shambhoo.narwaria (Fork of Klocman/Bulk-Crap-Uninstaller)
AppPublisherURL=https://shambhoo-narwaria.github.io/Uninstaller/
AppSupportURL=https://github.com/shambhoo-narwaria/Uninstaller/issues
AppUpdatesURL=https://github.com/shambhoo-narwaria/Uninstaller/releases
DefaultDirName={autopf}\Bulk Crap Uninstaller Modern
DefaultGroupName=Bulk Crap Uninstaller Modern
DisableProgramGroupPage=yes
LicenseFile=..\Licence.txt
OutputDir={#OutputDir}
OutputBaseFilename=uninstaller
SetupIconFile=..\source\BulkCrapUninstaller\Resources\logo.ico
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\BCUninstaller.Modern.exe

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#SourceDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Bulk Crap Uninstaller Modern"; Filename: "{app}\BCUninstaller.Modern.exe"
Name: "{autodesktop}\Bulk Crap Uninstaller Modern"; Filename: "{app}\BCUninstaller.Modern.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\BCUninstaller.Modern.exe"; Description: "{cm:LaunchProgram,Bulk Crap Uninstaller Modern}"; Flags: nowait postinstall skipifsilent

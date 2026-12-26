#ifndef AppVersion
  #define AppVersion "1.1.0"
#endif

#ifndef SourceDir
  #define SourceDir "..\releases\stage-win-x64"
#endif

#ifndef OutputDir
  #define OutputDir "..\releases"
#endif

[Setup]
AppId={{7F6A3B21-4C9E-4B18-9F8D-5A2E6C10B9D1}
AppName=ZeroTrace
AppVersion={#AppVersion}
AppPublisher=shambhoo.narwaria (Powered by Bulk Crap Uninstaller)
AppPublisherURL=https://shambhoo-narwaria.github.io/ZeroTrace/
AppSupportURL=https://github.com/shambhoo-narwaria/ZeroTrace/issues
AppUpdatesURL=https://github.com/shambhoo-narwaria/ZeroTrace/releases
DefaultDirName={autopf}\ZeroTrace
DefaultGroupName=ZeroTrace
DisableProgramGroupPage=yes
LicenseFile=..\Licence.txt
OutputDir={#OutputDir}
OutputBaseFilename=ZeroTrace
SetupIconFile=..\source\BulkCrapUninstaller.ModernUI\Resources\app.ico
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\ZeroTrace.exe
ChangesAssociations=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#SourceDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\ZeroTrace"; Filename: "{app}\ZeroTrace.exe"; IconFilename: "{app}\ZeroTrace.exe"
Name: "{autodesktop}\ZeroTrace"; Filename: "{app}\ZeroTrace.exe"; IconFilename: "{app}\ZeroTrace.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\ZeroTrace.exe"; Description: "{cm:LaunchProgram,ZeroTrace}"; Flags: nowait postinstall skipifsilent shellexec

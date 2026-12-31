#define AppName "PC Power Timer Pro"
#define AppVersion "1.2.0"
#define AppPublisher "Ditbow"
#define AppExeName "PCPowerTimer.exe"

[Setup]
AppId={{A5C3C0B1-BC52-4F91-A90A-1DB52E7E1101}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\PC Power Timer Pro
DefaultGroupName={#AppName}
OutputDir=..\dist
OutputBaseFilename=PC-Power-Timer-Setup-1.2.0
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
SetupIconFile=..\src\PCPowerTimer\app.ico
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=admin
UninstallDisplayIcon={app}\{#AppExeName}

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: checkedonce

[Run]
Filename: "{app}\{#AppExeName}"; Description: "Launch {#AppName}"; Flags: nowait postinstall skipifsilent

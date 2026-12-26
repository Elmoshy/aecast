#define MyAppName "ÆCAST"
#define MyAppVersion "2.0.0"
#define MyAppPublisher "Elmoshy"
#define MyAppURL "https://github.com/Elmoshy/aecast"
#define MyAppExeName "aecast.exe"

[Setup]
AppId={{8F4C9A21-3B6E-4D17-9E55-2A7C8B0D4F19}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
; the install folder stays ASCII so an upgrade replaces the old copy instead of sitting beside it
DefaultDirName={localappdata}\Programs\aecast
DefaultGroupName=aecast
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
OutputDir=dist
OutputBaseFilename=aecast-Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
CloseApplications=yes
UninstallDisplayIcon={app}\{#MyAppExeName}
#if FileExists("icon.ico")
SetupIconFile=icon.ico
#endif

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
Name: "startup"; Description: "Start {#MyAppName} automatically with Windows"; GroupDescription: "Startup:"; Flags: unchecked

[InstallDelete]
; shortcuts from the builds that wrote the name in plain ASCII
Type: files; Name: "{autoprograms}\aecast.lnk"
Type: files; Name: "{autodesktop}\aecast.lnk"
Type: files; Name: "{userstartup}\aecast.lnk"

[Files]
Source: "dist\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "icon.ico"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon
Name: "{userstartup}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Parameters: "--autostart"; Tasks: startup

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

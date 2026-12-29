#ifndef MyAppVersion
#define MyAppVersion "0.1.0"
#endif

#ifndef PublishDir
#define PublishDir "..\artifacts\publish\win-x64"
#endif

[Setup]
AppName=TechHub
AppId={{4DBB7BB4-4B68-4F87-8E4E-6E62D87BFC5E}
AppPublisher=TechHub
AppVersion={#MyAppVersion}
DefaultDirName={localappdata}\Programs\TechHub
DefaultGroupName=TechHub
OutputDir=..\artifacts\installer
OutputBaseFilename=TechHub-Setup-{#MyAppVersion}
UninstallDisplayIcon={app}\TechHub.Desktop.exe
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
MinVersion=10.0.17763
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

[Tasks]
Name: "desktopicon"; Description: "Create a desktop icon"; GroupDescription: "Additional icons:"; Flags: unchecked

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\TechHub"; Filename: "{app}\TechHub.Desktop.exe"
Name: "{autodesktop}\TechHub"; Filename: "{app}\TechHub.Desktop.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\TechHub.Desktop.exe"; Description: "Run TechHub"; Flags: nowait postinstall skipifsilent

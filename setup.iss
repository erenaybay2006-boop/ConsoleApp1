#define MyAppName "Gezi Katilimci Kayitlari"
#define MyAppExeName "ConsoleApp1.exe"

[Setup]
AppId={{6BC2F5A5-0B20-4D3F-9EAF-2D4BDF8F7A91}
AppName={#MyAppName}
AppVersion=1.0
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=ConsoleApp1\Installer
OutputBaseFilename=GeziKatilimciKayitlari_Setup
Compression=lzma
SolidCompression=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Files]
Source: "ConsoleApp1\bin\Release\net10.0-windows\win-x64\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{#MyAppName} uygulamasını başlat"; Flags: postinstall nowait skipifsilent

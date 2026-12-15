[Setup]
AppName=Siua
AppVersion=1.4.0.0
AppPublisher=zxhhi · based on zxiyx/Siua
DefaultDirName={autopf}\Siua
DefaultGroupName=Siua
OutputDir=..
OutputBaseFilename=Siua-v1.4.0.0-setup
SetupIconFile=..\Siua\Assets\siua.ico
Compression=lzma2
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
UninstallDisplayIcon={app}\Siua.exe

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion; Excludes: "Models\*"

[Icons]
Name: "{group}\Siua"; Filename: "{app}\Siua.exe"
Name: "{autodesktop}\Siua"; Filename: "{app}\Siua.exe"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "创建桌面快捷方式"; GroupDescription: "附加任务:"

[Run]
Filename: "{app}\Siua.exe"; Description: "启动 Siua"; Flags: nowait postinstall skipifsilent

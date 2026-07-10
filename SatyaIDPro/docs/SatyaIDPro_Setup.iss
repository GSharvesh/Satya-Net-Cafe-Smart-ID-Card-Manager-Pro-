; ── SATYA ID PRO – Inno Setup Installer Script ──────────────────────────────
; Build with Inno Setup 6+
; Reference: https://jrsoftware.org/isinfo.php

#define AppName      "SATYA ID PRO"
#define AppVersion   "1.0.0"
#define AppPublisher "Satya Digital Services"
#define AppURL       "https://satyaidpro.in"
#define AppExe       "SatyaIDPro.UI.exe"

[Setup]
AppId={{8A3F1234-ABCD-EF01-2345-6789ABCDEF01}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
AppPublisherURL={#AppURL}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
OutputBaseFilename=SatyaIDPro_Setup_v{#AppVersion}
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
SetupIconFile=..\assets\icons\app.ico
UninstallDisplayIcon={app}\{#AppExe}
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.19041

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "..\src\SatyaIDPro.UI\bin\Release\net8.0-windows\win-x64\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\assets\*"; DestDir: "{app}\assets"; Flags: ignoreversion recursesubdirs
; Tesseract data files
Source: "tessdata\*"; DestDir: "{app}\tessdata"; Flags: ignoreversion recursesubdirs; Check: TessDataExists

[Icons]
Name: "{group}\{#AppName}";          Filename: "{app}\{#AppExe}"
Name: "{group}\Uninstall {#AppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}";    Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchProgram,{#StringChange(AppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
function TessDataExists: Boolean;
begin
  Result := DirExists(ExpandConstant('{src}\tessdata'));
end;

; =============================================================================
;  Presentation Timer - Per-user installer (Inno Setup 7)
; -----------------------------------------------------------------------------
;  Build order:
;    1. Publish the portable executable:
;         dotnet publish src\PresentationTimer.App\PresentationTimer.App.csproj -c Release -r win-x64 ^
;           --self-contained true -p:PublishSingleFile=true -p:Version=1.1.0 -o releases\v1.1.0
;    2. Compile this script:
;         "%LOCALAPPDATA%\Programs\Inno Setup 7\ISCC.exe" /DAppVersion=1.1.0 PresentationTimer.iss
;    Output: releases\installer\PresentationTimer-Setup-1.1.0.exe
;
;  - No admin rights required: installs to %LOCALAPPDATA%\Programs\PresentationTimer
;  - User settings (%LOCALAPPDATA%\PresentationTimer) are kept on update and uninstall.
;  - Code signing (optional): ISCC.exe /DAppVersion=1.1.0 /DSignToolName=marcosbordon
;    "/Smarcosbordon=signtool.exe sign /fd SHA256 /tr <timestamp-url> /td SHA256 /n ""<certificate>"" $f"
; =============================================================================

#ifndef AppVersion
  #define AppVersion "1.1.0"
#endif

#define AppName       "Presentation Timer"
#define AppExeName    "PresentationTimer.exe"
#define AppPublisher  "Marcos Bordon"
#define SourceDir     "releases\v" + AppVersion
#define IconFile      "src\PresentationTimer.App\Resources\PresentationTimer.ico"

#if !FileExists(AddBackslash(SourcePath) + SourceDir + "\" + AppExeName)
  #error "Published executable not found in releases\v<version>. Run dotnet publish with the same version first."
#endif

[Setup]
; AppId identifies the application for updates and uninstall. NEVER change it between versions.
AppId={{4B9CCE57-EA21-4289-80EA-CDD8DFE12DEF}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#AppPublisher}
VersionInfoVersion={#AppVersion}
VersionInfoProductName={#AppName}
VersionInfoDescription={#AppName} Setup

; Per-user install, no admin rights
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
DefaultDirName={autopf}\PresentationTimer
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
DisableDirPage=auto
UsePreviousAppDir=yes

; Inno Setup 7: native 64-bit installer (the app is win-x64 only)
SetupArchitecture=x64
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0

; Output
OutputDir=releases\installer
OutputBaseFilename=PresentationTimer-Setup-{#AppVersion}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
SetupIconFile={#IconFile}
UninstallDisplayIcon={app}\{#AppExeName}
UninstallDisplayName={#AppName}

; Close the app if it is running during an update
CloseApplications=yes
RestartApplications=no

#ifdef SignToolName
SignTool={#SignToolName}
SignedUninstaller=yes
#endif

[Languages]
; English first: used when the Windows language is not Spanish or Portuguese
Name: "english";   MessagesFile: "compiler:Default.isl"
Name: "spanish";   MessagesFile: "compiler:Languages\Spanish.isl"
Name: "brazilian"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#SourceDir}\{#AppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "README.md";                  DestDir: "{app}"; Flags: ignoreversion
Source: "LICENSE";                    DestDir: "{app}"; Flags: ignoreversion
Source: "CHANGELOG.md";               DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{#AppName}";                         Filename: "{app}\{#AppExeName}"
Name: "{autoprograms}\{cm:UninstallProgram,{#AppName}}";   Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}";                          Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExeName}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent

[UninstallRun]
; Close the app if it is running before uninstalling
Filename: "{sys}\taskkill.exe"; Parameters: "/F /IM {#AppExeName}"; Flags: runhidden; RunOnceId: "CloseApp"

; No [UninstallDelete] for %LOCALAPPDATA%\PresentationTimer: user settings and logs are kept.

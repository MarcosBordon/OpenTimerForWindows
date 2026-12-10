# Presentation Timer — Installer (Inno Setup 7)

## Requirements

- Inno Setup 7, installed per user in `%LOCALAPPDATA%\Programs\Inno Setup 7`.
- Published executable in `releases\v<version>\PresentationTimer.exe`.

## Build

```powershell
# 1. Publish the executable
dotnet publish src\PresentationTimer.App\PresentationTimer.App.csproj -c Release -r win-x64 `
  --self-contained true -p:PublishSingleFile=true -p:Version=1.1.0 -o releases\v1.1.0

# 2. Build the installer
& "$env:LOCALAPPDATA\Programs\Inno Setup 7\ISCC.exe" /DAppVersion=1.1.0 PresentationTimer.iss
```

Output: `releases\installer\PresentationTimer-Setup-1.1.0.exe` (native 64-bit installer).

## Behavior

| Item | Detail |
|---|---|
| Permissions | Standard user (`PrivilegesRequired=lowest`) |
| Folder | `%LOCALAPPDATA%\Programs\PresentationTimer` |
| Shortcuts | Start menu; desktop is optional |
| Updates | Same `AppId`; closes the app if it is running |
| Uninstall | Keeps `%LOCALAPPDATA%\PresentationTimer` (user settings and logs) |
| Installer languages | English, Spanish, Portuguese (Brazil) — selected automatically from the Windows language |

## Silent install (Intune / scripts)

```powershell
PresentationTimer-Setup-1.1.0.exe /VERYSILENT /SUPPRESSMSGBOXES /NORESTART /CURRENTUSER
```

Silent uninstall:

```powershell
& "$env:LOCALAPPDATA\Programs\PresentationTimer\unins000.exe" /VERYSILENT /SUPPRESSMSGBOXES /NORESTART
```

## Code signing

Corporate devices block new, unsigned executables (Microsoft Defender attack surface reduction rule). For distribution, sign `PresentationTimer.exe` before building the installer and build with `/DSignToolName=...` (see the header of `PresentationTimer.iss`), or distribute through Intune / Company Portal.

## Rules

- **Never change the `AppId`** between versions.
- `releases/` is excluded from Git.

# Presentation Timer

Floating countdown timer for presentations. Runs as a standard user, works offline, and stays on top of PowerPoint and Teams.

Current version: **1.1.0**

## Demo

![Presentation Timer Demo](src/PresentationTimer.App/Resources/PresentationTimer-demo.gif)

## Development requirements

- Windows 10/11 x64
- .NET SDK 10 (LTS), pinned in `global.json`
- Git
- VS Code with the C# extension
- Inno Setup 7 (only to build the installer)

## Commands

```powershell
dotnet build -c Debug      # Build
dotnet test                # Run tests
dotnet run --project src/PresentationTimer.App   # Run the app
```

Release build and installer: see `INSTALLER.md`.

## Usage

- Drag the window to move it.
- `+5` / `-5` adjust the time while Ready, Running or Paused.
- ▶ Start / ⏸ Pause / ▶ Resume, and ↻ Reset.
- Alerts: bamboo sound at 05:00 and bell at 02:00. Colors: green, yellow, red, and blinking red when finished.
- Right-click for options: compact mode, initial time, opacity, volume, move to monitor, and close.
- Settings are stored in `%LOCALAPPDATA%\PresentationTimer\settings.json`.
- Error log: `%LOCALAPPDATA%\PresentationTimer\logs\errors.log`.

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.

## Code Signin

This project is applying for free code signing through the SignPath Foundation. If approved, future Windows releases will be signed using the SignPath Foundation service.

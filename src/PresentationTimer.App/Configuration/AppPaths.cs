using System.IO;
namespace PresentationTimer.App.Configuration;

/// <summary>
/// Rutas locales del usuario (no requieren administrador).
/// %LOCALAPPDATA%\PresentationTimer\settings.json (DEV-0401)
/// </summary>
internal static class AppPaths
{
    public static string Root =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PresentationTimer");

    public static string SettingsFile => Path.Combine(Root, "settings.json");

    public static string LogDirectory => Path.Combine(Root, "logs");
}

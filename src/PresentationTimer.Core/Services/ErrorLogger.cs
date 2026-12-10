using System.Text.RegularExpressions;

namespace PresentationTimer.Core.Services;

/// <summary>
/// Registro local de errores (DEV-0404).
/// Solo registra tipo de error, mensaje y pila; reemplaza rutas de usuario y nombre de usuario.
/// Nunca lanza excepciones.
/// </summary>
public sealed class ErrorLogger
{
    private const long MaxFileBytes = 1_000_000;

    private readonly string _filePath;
    private readonly object _sync = new();

    public ErrorLogger(string directory)
    {
        _filePath = Path.Combine(directory, "errors.log");
    }

    public string FilePath => _filePath;

    public void Log(Exception exception, string context)
    {
        try
        {
            lock (_sync)
            {
                var directory = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                if (File.Exists(_filePath) && new FileInfo(_filePath).Length > MaxFileBytes)
                {
                    File.Move(_filePath, _filePath + ".old", overwrite: true);
                }

                var entry =
                    $"{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz} | {context} | {exception.GetType().FullName} | " +
                    $"{Sanitize(exception.Message)}{Environment.NewLine}" +
                    $"{Sanitize(exception.StackTrace ?? string.Empty)}{Environment.NewLine}";

                File.AppendAllText(_filePath, entry);
            }
        }
        catch
        {
            // El registro de errores nunca debe interrumpir la presentación.
        }
    }

    public static string Sanitize(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (!string.IsNullOrEmpty(profile))
        {
            text = text.Replace(profile, "%USERPROFILE%", StringComparison.OrdinalIgnoreCase);
        }

        var user = Environment.UserName;
        if (!string.IsNullOrEmpty(user) && user.Length > 2)
        {
            text = Regex.Replace(text, $@"\b{Regex.Escape(user)}\b", "<usuario>", RegexOptions.IgnoreCase);
        }

        return text;
    }
}

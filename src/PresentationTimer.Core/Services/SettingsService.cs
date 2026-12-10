using System.Text.Json;
using PresentationTimer.Core.Models;

namespace PresentationTimer.Core.Services;

/// <summary>
/// Lectura y escritura de settings.json (DEV-0401).
/// Si el archivo está dañado, se conserva una copia ".corrupt" y se usan valores predeterminados (DEV-0404).
/// </summary>
public sealed class SettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly string _filePath;
    private readonly Action<Exception, string>? _onError;

    public SettingsService(string filePath, Action<Exception, string>? onError = null)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("La ruta de configuración es obligatoria.", nameof(filePath));
        }

        _filePath = filePath;
        _onError = onError;
    }

    public string FilePath => _filePath;

    public AppSettings Load()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return new AppSettings();
            }

            var json = File.ReadAllText(_filePath);
            var settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
            return (settings ?? new AppSettings()).Normalize();
        }
        catch (JsonException ex)
        {
            _onError?.Invoke(ex, "SettingsService.Load");
            BackupCorruptedFile();
            return new AppSettings();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            _onError?.Invoke(ex, "SettingsService.Load");
            return new AppSettings();
        }
    }

    public bool Save(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        try
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Escritura atómica: primero a un temporal y luego reemplazo.
            var tempFile = _filePath + ".tmp";
            File.WriteAllText(tempFile, JsonSerializer.Serialize(settings.Normalize(), JsonOptions));
            File.Move(tempFile, _filePath, overwrite: true);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            _onError?.Invoke(ex, "SettingsService.Save");
            return false;
        }
    }

    private void BackupCorruptedFile()
    {
        try
        {
            File.Move(_filePath, _filePath + ".corrupt", overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _onError?.Invoke(ex, "SettingsService.Backup");
        }
    }
}

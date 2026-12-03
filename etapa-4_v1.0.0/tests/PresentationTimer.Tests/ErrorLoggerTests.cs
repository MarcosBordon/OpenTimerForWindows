using PresentationTimer.Core.Services;
using Xunit;

namespace PresentationTimer.Tests;

/// <summary>Registro local de errores sin información personal (DEV-0404).</summary>
public sealed class ErrorLoggerTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "PresentationTimerTests", Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void Sanitize_ReplacesUserProfilePath()
    {
        var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var text = Path.Combine(profile, "Documentos", "presentacion.pptx");

        var sanitized = ErrorLogger.Sanitize(text);

        Assert.StartsWith("%USERPROFILE%", sanitized);
        Assert.DoesNotContain(profile, sanitized, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Log_WritesEntry_AndNeverThrows()
    {
        var logger = new ErrorLogger(_directory);

        logger.Log(new InvalidOperationException("Prueba de registro"), "Test");

        Assert.True(File.Exists(logger.FilePath));
        Assert.Contains("InvalidOperationException", File.ReadAllText(logger.FilePath));
    }
}

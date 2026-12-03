using PresentationTimer.Core.Models;
using PresentationTimer.Core.Services;
using Xunit;

namespace PresentationTimer.Tests;

/// <summary>Configuración persistente y recuperación (DEV-0401 / DEV-0404).</summary>
public sealed class SettingsServiceTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "PresentationTimerTests", Guid.NewGuid().ToString("N"));

    private string SettingsFile => Path.Combine(_directory, "settings.json");

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void Load_WhenFileIsMissing_ReturnsDefaults()
    {
        var settings = new SettingsService(SettingsFile).Load();

        Assert.Equal(AppSettings.DefaultInitialMinutes, settings.InitialMinutes);
        Assert.Equal(0.9, settings.Opacity);
        Assert.Equal(AppSettings.DefaultVolume, settings.Volume);
    }

    [Fact]
    public void SaveAndLoad_RoundTrip()
    {
        var service = new SettingsService(SettingsFile);
        var original = new AppSettings
        {
            InitialMinutes = 20,
            Opacity = 0.75,
            Volume = 50,
            CompactMode = true,
            MonitorDeviceName = @"\\.\DISPLAY2",
            OffsetX = 100,
            OffsetY = 40
        };

        Assert.True(service.Save(original));
        var loaded = service.Load();

        Assert.Equal(20, loaded.InitialMinutes);
        Assert.Equal(0.75, loaded.Opacity);
        Assert.Equal(50, loaded.Volume);
        Assert.True(loaded.CompactMode);
        Assert.Equal(@"\\.\DISPLAY2", loaded.MonitorDeviceName);
        Assert.Equal(100, loaded.OffsetX);
        Assert.Equal(40, loaded.OffsetY);
    }

    [Fact]
    public void Load_WhenFileIsCorrupted_ReturnsDefaults_AndKeepsBackup()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(SettingsFile, "{ esto no es json");
        var errorReported = false;

        var settings = new SettingsService(SettingsFile, (_, _) => errorReported = true).Load();

        Assert.Equal(AppSettings.DefaultInitialMinutes, settings.InitialMinutes);
        Assert.True(errorReported);
        Assert.True(File.Exists(SettingsFile + ".corrupt"));
    }

    [Fact]
    public void Load_NormalizesOutOfRangeValues()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(SettingsFile, """{ "InitialMinutes": 500, "Opacity": 5, "Volume": -3 }""");

        var settings = new SettingsService(SettingsFile).Load();

        Assert.Equal(99, settings.InitialMinutes);
        Assert.Equal(1.0, settings.Opacity);
        Assert.Equal(0, settings.Volume);
    }
}

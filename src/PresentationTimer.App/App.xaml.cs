using System.Windows;
using PresentationTimer.App.Configuration;
using PresentationTimer.App.Services;
using PresentationTimer.App.ViewModels;
using PresentationTimer.App.Views;
using PresentationTimer.Core.Models;
using PresentationTimer.Core.Services;

namespace PresentationTimer.App;

/// <summary>
/// Punto de entrada. Crea los servicios y la ventana flotante (composición manual, sin dependencias externas).
/// </summary>
public partial class App : Application
{
    private MainViewModel? _viewModel;
    private AudioService? _audio;
    private ErrorLogger? _logger;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _logger = new ErrorLogger(AppPaths.LogDirectory);
        RegisterGlobalErrorHandlers(_logger);

        var settingsService = new SettingsService(AppPaths.SettingsFile, _logger.Log);
        AppSettings settings = settingsService.Load();

        var timer = new TimerService(
            new StopwatchTimeSource(),
            TimeSpan.FromMinutes(settings.InitialMinutes));

        _audio = new AudioService(_logger.Log);

        _viewModel = new MainViewModel(
            timer,
            new AlertService(),
            _audio,
            settingsService,
            settings);

        var window = new TimerWindow(_viewModel);
        MainWindow = window;
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _viewModel?.Dispose();
        _audio?.Dispose();
        base.OnExit(e);
    }

    /// <summary>Captura de errores no controlados (DEV-0404). La presentación no se interrumpe.</summary>
    private void RegisterGlobalErrorHandlers(ErrorLogger logger)
    {
        DispatcherUnhandledException += (_, args) =>
        {
            logger.Log(args.Exception, "UI");
            args.Handled = true;
        };

        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception ex)
            {
                logger.Log(ex, "AppDomain");
            }
        };

        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            logger.Log(args.Exception, "Task");
            args.SetObserved();
        };
    }
}

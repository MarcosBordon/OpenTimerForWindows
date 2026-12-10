using System.Windows;
using PresentationTimer.App.Services;
using PresentationTimer.App.ViewModels;
using PresentationTimer.App.Views;
using PresentationTimer.Core.Services;

namespace PresentationTimer.App;

/// <summary>
/// Punto de entrada. Crea los servicios y la ventana flotante (composición manual, sin dependencias externas).
/// </summary>
public partial class App : Application
{
    private const int InitialMinutes = 15;

    private MainViewModel? _viewModel;
    private AudioService? _audio;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var timer = new TimerService(
            new StopwatchTimeSource(),
            TimeSpan.FromMinutes(InitialMinutes));

        _audio = new AudioService();

        _viewModel = new MainViewModel(
            timer,
            new AlertService(),
            _audio);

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
}

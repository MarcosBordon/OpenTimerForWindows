using System.Windows;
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

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var timer = new TimerService(
            new StopwatchTimeSource(),
            TimeSpan.FromMinutes(InitialMinutes));

        _viewModel = new MainViewModel(
            timer);

        var window = new TimerWindow(_viewModel);
        MainWindow = window;
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _viewModel?.Dispose();
        base.OnExit(e);
    }
}

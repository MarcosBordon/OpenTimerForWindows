using System.Windows;
using System.Windows.Input;
using PresentationTimer.App.Services;
using PresentationTimer.App.ViewModels;

namespace PresentationTimer.App.Views;

/// <summary>Ventana flotante siempre visible (DEV-0105).</summary>
public partial class TimerWindow : Window
{
    private readonly TopmostService _topmost;

    public TimerWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        _topmost = new TopmostService(this);
        SourceInitialized += (_, _) => _topmost.Start();
        Closed += OnClosed;
    }

    /// <summary>Movimiento mediante arrastre.</summary>
    private void OnDragAreaMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left || e.ButtonState != MouseButtonState.Pressed)
        {
            return;
        }

        try
        {
            DragMove();
        }
        catch (InvalidOperationException)
        {
            // Ocurre si el botón se libera antes de iniciar el arrastre; se ignora.
        }
    }

    private void OnCloseClick(object sender, RoutedEventArgs e) => Close();

    private void OnClosed(object? sender, EventArgs e)
    {
        _topmost.Dispose();
    }
}

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using Microsoft.Win32;
using PresentationTimer.App.Services;
using PresentationTimer.App.ViewModels;

namespace PresentationTimer.App.Views;

/// <summary>Ventana flotante siempre visible (DEV-0105).</summary>
public partial class TimerWindow : Window
{
    private readonly TopmostService _topmost;
    private readonly MonitorService _monitors = new();

    public TimerWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        _topmost = new TopmostService(this);
        SourceInitialized += (_, _) => _topmost.Start();
        Closed += OnClosed;

        Loaded += (_, _) => RestorePosition();
        Closing += (_, _) => SavePosition();
        SystemEvents.DisplaySettingsChanged += OnDisplaySettingsChanged;
    }

    private MainViewModel ViewModel => (MainViewModel)DataContext;

    private IntPtr Handle => new WindowInteropHelper(this).Handle;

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
        SystemEvents.DisplaySettingsChanged -= OnDisplaySettingsChanged;
    }

    // ---------- Monitores y posición (DEV-0401 / DEV-0402) ----------

    private void RestorePosition()
    {
        var settings = ViewModel.Settings;
        var monitor = _monitors.Find(settings.MonitorDeviceName) ?? _monitors.GetPrimary();
        _monitors.PlaceInMonitor(Handle, monitor, settings.OffsetX, settings.OffsetY);
    }

    private void SavePosition()
    {
        var handle = Handle;
        if (handle == IntPtr.Zero)
        {
            ViewModel.SaveSettings(null, null, null);
            return;
        }

        var monitor = _monitors.GetMonitorForWindow(handle);
        var rect = _monitors.GetWindowRect(handle);
        ViewModel.SaveSettings(
            monitor.DeviceName,
            rect.Left - monitor.WorkArea.Left,
            rect.Top - monitor.WorkArea.Top);
    }

    /// <summary>Recuperación de ventana si se desconecta o cambia un monitor.</summary>
    private void OnDisplaySettingsChanged(object? sender, EventArgs e) =>
        Dispatcher.InvokeAsync(() => _monitors.EnsureVisible(Handle));

    private void OnMonitorMenuOpened(object sender, RoutedEventArgs e)
    {
        if (sender is not MenuItem menu || !ReferenceEquals(e.OriginalSource, menu))
        {
            return;
        }

        menu.Items.Clear();
        var monitors = _monitors.GetMonitors();
        for (var i = 0; i < monitors.Count; i++)
        {
            var monitor = monitors[i];
            var label = $"Monitor {i + 1} ({monitor.Bounds.Width} x {monitor.Bounds.Height})";
            if (monitor.IsPrimary)
            {
                label += " - primary";
            }

            var item = new MenuItem { Header = label };
            item.Click += (_, _) => _monitors.PlaceInMonitor(Handle, monitor, null, null);
            menu.Items.Add(item);
        }
    }
}

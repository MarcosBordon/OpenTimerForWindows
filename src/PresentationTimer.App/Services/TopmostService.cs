using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;

namespace PresentationTimer.App.Services;

/// <summary>
/// Mantiene la ventana por encima de las demás, incluida la presentación de PowerPoint en pantalla completa.
/// Reafirma el orden "siempre visible" cada segundo sin activar la ventana (no roba el foco).
/// </summary>
public sealed class TopmostService : IDisposable
{
    private static readonly IntPtr HwndTopmost = new(-1);
    private const uint SwpNoSize = 0x0001;
    private const uint SwpNoMove = 0x0002;
    private const uint SwpNoActivate = 0x0010;
    private const uint SwpNoOwnerZOrder = 0x0200;

    private readonly Window _window;
    private readonly DispatcherTimer _timer;

    public TopmostService(Window window, TimeSpan? interval = null)
    {
        _window = window ?? throw new ArgumentNullException(nameof(window));
        _timer = new DispatcherTimer { Interval = interval ?? TimeSpan.FromSeconds(1) };
        _timer.Tick += (_, _) => Enforce();
    }

    public void Start()
    {
        Enforce();
        _timer.Start();
    }

    public void Enforce()
    {
        var handle = new WindowInteropHelper(_window).Handle;
        if (handle == IntPtr.Zero)
        {
            return;
        }

        SetWindowPos(handle, HwndTopmost, 0, 0, 0, 0, SwpNoMove | SwpNoSize | SwpNoActivate | SwpNoOwnerZOrder);
    }

    public void Dispose() => _timer.Stop();

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint flags);
}

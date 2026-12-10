using System.Runtime.InteropServices;

namespace PresentationTimer.App.Services;

/// <summary>Rectángulo en píxeles físicos.</summary>
public readonly record struct PixelRect(int Left, int Top, int Right, int Bottom)
{
    public int Width => Right - Left;
    public int Height => Bottom - Top;

    public bool IntersectsWith(PixelRect other) =>
        Left < other.Right && other.Left < Right && Top < other.Bottom && other.Top < Bottom;
}

/// <summary>Información de un monitor.</summary>
public sealed record MonitorInfo(string DeviceName, bool IsPrimary, PixelRect Bounds, PixelRect WorkArea);

/// <summary>
/// Detección, selección y posicionamiento en monitores (DEV-0402).
/// Usa la API de Windows directamente (sin Windows Forms ni librerías externas).
/// </summary>
public sealed class MonitorService
{
    private const int Margin = 24;
    private const uint MonitorDefaultToNearest = 2;
    private const uint MonitorInfoFlagPrimary = 1;
    private const uint SwpNoSize = 0x0001;
    private const uint SwpNoZOrder = 0x0004;
    private const uint SwpNoActivate = 0x0010;

    public IReadOnlyList<MonitorInfo> GetMonitors()
    {
        var result = new List<MonitorInfo>();
        MonitorEnumProc callback = (IntPtr hMonitor, IntPtr hdc, ref NativeRect rect, IntPtr data) =>
        {
            var info = Describe(hMonitor);
            if (info is not null)
            {
                result.Add(info);
            }

            return true;
        };

        EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, callback, IntPtr.Zero);
        GC.KeepAlive(callback);

        return result
            .OrderByDescending(m => m.IsPrimary)
            .ThenBy(m => m.Bounds.Left)
            .ThenBy(m => m.Bounds.Top)
            .ToList();
    }

    public MonitorInfo GetPrimary()
    {
        var monitors = GetMonitors();
        return monitors.FirstOrDefault(m => m.IsPrimary)
            ?? monitors.FirstOrDefault()
            ?? new MonitorInfo(string.Empty, true, new PixelRect(0, 0, 1920, 1080), new PixelRect(0, 0, 1920, 1040));
    }

    public MonitorInfo? Find(string? deviceName) =>
        string.IsNullOrEmpty(deviceName)
            ? null
            : GetMonitors().FirstOrDefault(m => string.Equals(m.DeviceName, deviceName, StringComparison.OrdinalIgnoreCase));

    public MonitorInfo GetMonitorForWindow(IntPtr hwnd) =>
        Describe(MonitorFromWindow(hwnd, MonitorDefaultToNearest)) ?? GetPrimary();

    public PixelRect GetWindowRect(IntPtr hwnd) =>
        GetWindowRectNative(hwnd, out var r) ? new PixelRect(r.Left, r.Top, r.Right, r.Bottom) : default;

    /// <summary>
    /// Ubica la ventana dentro del área de trabajo del monitor.
    /// Sin desplazamiento guardado: esquina superior derecha con margen.
    /// </summary>
    public void PlaceInMonitor(IntPtr hwnd, MonitorInfo monitor, int? offsetX, int? offsetY)
    {
        if (hwnd == IntPtr.Zero)
        {
            return;
        }

        var window = GetWindowRect(hwnd);
        var work = monitor.WorkArea;

        var x = work.Left + (offsetX ?? work.Width - window.Width - Margin);
        var y = work.Top + (offsetY ?? Margin);

        x = Math.Clamp(x, work.Left, Math.Max(work.Left, work.Right - window.Width));
        y = Math.Clamp(y, work.Top, Math.Max(work.Top, work.Bottom - window.Height));

        SetWindowPos(hwnd, IntPtr.Zero, x, y, 0, 0, SwpNoSize | SwpNoZOrder | SwpNoActivate);
    }

    /// <summary>Si la ventana quedó fuera de pantalla (monitor desconectado), la recupera.</summary>
    public void EnsureVisible(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero)
        {
            return;
        }

        var window = GetWindowRect(hwnd);
        var current = GetMonitors().FirstOrDefault(m => m.WorkArea.IntersectsWith(window));
        if (current is not null)
        {
            PlaceInMonitor(hwnd, current, window.Left - current.WorkArea.Left, window.Top - current.WorkArea.Top);
            return;
        }

        PlaceInMonitor(hwnd, GetPrimary(), null, null);
    }

    private static MonitorInfo? Describe(IntPtr hMonitor)
    {
        if (hMonitor == IntPtr.Zero)
        {
            return null;
        }

        var info = new MonitorInfoEx { Size = Marshal.SizeOf<MonitorInfoEx>() };
        if (!GetMonitorInfo(hMonitor, ref info))
        {
            return null;
        }

        return new MonitorInfo(
            info.DeviceName ?? string.Empty,
            (info.Flags & MonitorInfoFlagPrimary) != 0,
            ToPixelRect(info.Monitor),
            ToPixelRect(info.WorkArea));
    }

    private static PixelRect ToPixelRect(NativeRect r) => new(r.Left, r.Top, r.Right, r.Bottom);

    // ---------- Interoperabilidad con Windows ----------

    private delegate bool MonitorEnumProc(IntPtr hMonitor, IntPtr hdcMonitor, ref NativeRect lprcMonitor, IntPtr dwData);

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct MonitorInfoEx
    {
        public int Size;
        public NativeRect Monitor;
        public NativeRect WorkArea;
        public uint Flags;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string DeviceName;
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr lprcClip, MonitorEnumProc lpfnEnum, IntPtr dwData);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetMonitorInfoW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MonitorInfoEx lpmi);

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

    [DllImport("user32.dll", EntryPoint = "GetWindowRect")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetWindowRectNative(IntPtr hWnd, out NativeRect lpRect);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint flags);
}

namespace PresentationTimer.Core.Models;

/// <summary>Configuración persistente (DEV-0401).</summary>
public sealed class AppSettings
{
    public const int DefaultInitialMinutes = 15;
    public const double DefaultOpacity = 0.9;
    public const int DefaultVolume = 80;

    /// <summary>Tiempo inicial en minutos (1 a 99).</summary>
    public int InitialMinutes { get; set; } = DefaultInitialMinutes;

    /// <summary>Opacidad de la ventana (0.3 a 1.0). Predeterminado 90 % (DEV-0403).</summary>
    public double Opacity { get; set; } = DefaultOpacity;

    /// <summary>Volumen de alertas (0 a 100).</summary>
    public int Volume { get; set; } = DefaultVolume;

    /// <summary>Preferencia visual: modo compacto.</summary>
    public bool CompactMode { get; set; }

    /// <summary>Identificador del monitor (por ejemplo, \\.\DISPLAY2).</summary>
    public string? MonitorDeviceName { get; set; }

    /// <summary>Posición relativa al área de trabajo del monitor, en píxeles.</summary>
    public int? OffsetX { get; set; }

    public int? OffsetY { get; set; }

    /// <summary>Corrige valores fuera de rango.</summary>
    public AppSettings Normalize()
    {
        InitialMinutes = Math.Clamp(InitialMinutes, 1, 99);
        Opacity = double.IsFinite(Opacity) ? Math.Clamp(Opacity, 0.3, 1.0) : DefaultOpacity;
        Volume = Math.Clamp(Volume, 0, 100);
        return this;
    }
}

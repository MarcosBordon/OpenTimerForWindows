namespace PresentationTimer.Core.Services;

/// <summary>Formato de visualización mm:ss.</summary>
public static class TimeFormatter
{
    /// <summary>
    /// Convierte el tiempo restante a "mm:ss".
    /// Se redondea hacia arriba al segundo para que el contador muestre 15:00
    /// al iniciar y llegue a 00:00 exactamente al finalizar.
    /// </summary>
    public static string Format(TimeSpan remaining)
    {
        if (remaining < TimeSpan.Zero)
        {
            remaining = TimeSpan.Zero;
        }

        var totalSeconds = (long)Math.Ceiling(remaining.TotalSeconds);
        var minutes = totalSeconds / 60;
        var seconds = totalSeconds % 60;
        return $"{minutes:00}:{seconds:00}";
    }
}

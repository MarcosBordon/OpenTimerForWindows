namespace PresentationTimer.Core.Enums;

/// <summary>Indicador visual del contador (DEV-0303).</summary>
public enum VisualState
{
    Normal,   // Verde
    Warning,  // Amarillo (5 minutos o menos)
    Critical, // Rojo (2 minutos o menos)
    Finished  // Rojo intermitente
}

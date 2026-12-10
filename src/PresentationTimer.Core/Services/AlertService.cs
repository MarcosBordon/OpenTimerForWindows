using PresentationTimer.Core.Enums;
using PresentationTimer.Core.Interfaces;

namespace PresentationTimer.Core.Services;

/// <summary>
/// Evaluación de umbrales (DEV-0301).
/// Reglas:
/// - Una alerta por cruce (solo cuando el tiempo pasa de "arriba" a "abajo" del umbral).
/// - Sin duplicados: el umbral se desarma al emitir la alerta.
/// - Rearme: el umbral se vuelve a armar cuando el tiempo restante supera el umbral (por ejemplo, +5 o Reset).
/// - Prioridad: si se cruzan ambos umbrales a la vez, solo suena la alerta más urgente (2 minutos).
/// - Solo se emiten alertas en estado Running. Si el cruce ocurre en pausa, la alerta se emite al continuar.
/// </summary>
public sealed class AlertService : IAlertService
{
    public static readonly TimeSpan WarningThreshold = TimeSpan.FromMinutes(5);
    public static readonly TimeSpan CriticalThreshold = TimeSpan.FromMinutes(2);

    private bool _warningArmed;
    private bool _criticalArmed;

    public AlertType Evaluate(TimeSpan remaining, TimerState state)
    {
        if (remaining > WarningThreshold)
        {
            _warningArmed = true;
        }

        if (remaining > CriticalThreshold)
        {
            _criticalArmed = true;
        }

        if (state != TimerState.Running || remaining <= TimeSpan.Zero)
        {
            return AlertType.None;
        }

        if (_criticalArmed && remaining <= CriticalThreshold)
        {
            _criticalArmed = false;
            _warningArmed = false;
            return AlertType.TwoMinutes;
        }

        if (_warningArmed && remaining <= WarningThreshold)
        {
            _warningArmed = false;
            return AlertType.FiveMinutes;
        }

        return AlertType.None;
    }

    /// <summary>Indicador visual según tiempo restante y estado (DEV-0303).</summary>
    public static VisualState GetVisualState(TimeSpan remaining, TimerState state)
    {
        if (state == TimerState.Finished)
        {
            return VisualState.Finished;
        }

        if (remaining <= CriticalThreshold)
        {
            return VisualState.Critical;
        }

        return remaining <= WarningThreshold ? VisualState.Warning : VisualState.Normal;
    }
}

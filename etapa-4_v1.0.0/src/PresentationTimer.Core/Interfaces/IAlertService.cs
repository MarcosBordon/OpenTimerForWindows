using PresentationTimer.Core.Enums;

namespace PresentationTimer.Core.Interfaces;

/// <summary>Evaluación de umbrales de alerta (DEV-0301).</summary>
public interface IAlertService
{
    AlertType Evaluate(TimeSpan remaining, TimerState state);
}

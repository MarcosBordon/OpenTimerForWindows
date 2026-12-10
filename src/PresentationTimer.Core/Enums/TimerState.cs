namespace PresentationTimer.Core.Enums;

/// <summary>
/// Estados del temporizador (DEV-0101).
/// Transiciones: Ready -> Running, Running -> Paused, Paused -> Running,
/// Running -> Finished, Finished -> Ready (mediante Reset).
/// </summary>
public enum TimerState
{
    Ready,
    Running,
    Paused,
    Finished
}

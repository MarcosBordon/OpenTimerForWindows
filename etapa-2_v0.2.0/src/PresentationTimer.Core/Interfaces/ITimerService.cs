using PresentationTimer.Core.Enums;

namespace PresentationTimer.Core.Interfaces;

/// <summary>Contrato del motor de cuenta regresiva (DEV-0102).</summary>
public interface ITimerService
{
    TimerState State { get; }

    /// <summary>Duración total configurada (incluye los ajustes de +/-5).</summary>
    TimeSpan Duration { get; }

    event EventHandler<TimerState>? StateChanged;

    bool SetDuration(TimeSpan duration);
    bool Start();
    bool Pause();
    bool Resume();
    void Reset();
    TimeSpan GetRemainingTime();

    bool AddFiveMinutes();
    bool RemoveFiveMinutes();
}

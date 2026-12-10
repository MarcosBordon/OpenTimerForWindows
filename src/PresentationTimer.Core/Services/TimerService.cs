using PresentationTimer.Core.Enums;
using PresentationTimer.Core.Interfaces;

namespace PresentationTimer.Core.Services;

/// <summary>
/// Motor de cuenta regresiva (DEV-0102 / DEV-0103).
/// El tiempo restante se calcula siempre como "duración - tiempo transcurrido"
/// a partir de un reloj monótono. No se descuentan segundos con eventos periódicos,
/// por lo que no hay desviación acumulada.
/// </summary>
public sealed class TimerService : ITimerService
{
    /// <summary>Duración mínima configurable en estado Ready.</summary>
    public static readonly TimeSpan MinimumDuration = TimeSpan.FromMinutes(1);

    /// <summary>Máximo representable en formato mm:ss (99:59).</summary>
    public static readonly TimeSpan MaximumDuration = new(0, 99, 59);

    private readonly ITimeSource _clock;
    private readonly object _sync = new();
    private TimeSpan _duration;
    private TimerState _state = TimerState.Ready;

    public TimerService(ITimeSource clock, TimeSpan initialDuration)
    {
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _duration = ClampDuration(initialDuration);
    }

    public event EventHandler<TimerState>? StateChanged;

    public TimerState State
    {
        get { lock (_sync) { return _state; } }
    }

    public TimeSpan Duration
    {
        get { lock (_sync) { return _duration; } }
    }

    /// <summary>Configura la duración. Solo se admite en estado Ready.</summary>
    public bool SetDuration(TimeSpan duration)
    {
        lock (_sync)
        {
            if (_state != TimerState.Ready)
            {
                return false;
            }

            _duration = ClampDuration(duration);
            _clock.Reset();
            return true;
        }
    }

    public bool Start() => TryTransition(TimerState.Ready, TimerState.Running, () =>
    {
        _clock.Reset();
        _clock.Start();
    });

    public bool Pause() => TryTransition(TimerState.Running, TimerState.Paused, _clock.Stop);

    public bool Resume() => TryTransition(TimerState.Paused, TimerState.Running, _clock.Start);

    /// <summary>Vuelve a Ready con la duración configurada (incluidos los ajustes).</summary>
    public void Reset()
    {
        bool changed;
        lock (_sync)
        {
            _clock.Stop();
            _clock.Reset();
            if (_duration < MinimumDuration)
            {
                _duration = MinimumDuration;
            }

            changed = _state != TimerState.Ready;
            _state = TimerState.Ready;
        }

        if (changed)
        {
            OnStateChanged(TimerState.Ready);
        }
    }

    /// <summary>
    /// Devuelve el tiempo restante (nunca negativo). Si llegó a cero,
    /// detiene el reloj y cambia a Finished.
    /// </summary>
    public TimeSpan GetRemainingTime()
    {
        bool finishedNow;
        TimeSpan remaining;
        lock (_sync)
        {
            finishedNow = UpdateFinishedUnsafe();
            remaining = RemainingUnsafe();
        }

        if (finishedNow)
        {
            OnStateChanged(TimerState.Finished);
        }

        return remaining;
    }

    private bool TryTransition(TimerState from, TimerState to, Action action)
    {
        bool finished;
        bool changed;
        lock (_sync)
        {
            finished = UpdateFinishedUnsafe();
            changed = _state == from;
            if (changed)
            {
                action();
                _state = to;
            }
        }

        if (finished)
        {
            OnStateChanged(TimerState.Finished);
        }

        if (changed)
        {
            OnStateChanged(to);
        }

        return changed;
    }

    /// <summary>Debe llamarse dentro del lock.</summary>
    private bool UpdateFinishedUnsafe()
    {
        if (_state == TimerState.Running && _clock.Elapsed >= _duration)
        {
            _clock.Stop();
            _state = TimerState.Finished;
            return true;
        }

        return false;
    }

    /// <summary>Debe llamarse dentro del lock.</summary>
    private TimeSpan RemainingUnsafe()
    {
        if (_state == TimerState.Finished)
        {
            return TimeSpan.Zero;
        }

        var remaining = _duration - _clock.Elapsed;
        return remaining < TimeSpan.Zero ? TimeSpan.Zero : remaining;
    }

    private static TimeSpan ClampDuration(TimeSpan duration)
    {
        if (duration < MinimumDuration)
        {
            return MinimumDuration;
        }

        return duration > MaximumDuration ? MaximumDuration : duration;
    }

    private void OnStateChanged(TimerState state) => StateChanged?.Invoke(this, state);
}

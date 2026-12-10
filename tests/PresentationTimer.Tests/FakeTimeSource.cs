using PresentationTimer.Core.Interfaces;

namespace PresentationTimer.Tests;

/// <summary>Reloj simulado: el tiempo solo avanza cuando la prueba lo indica.</summary>
internal sealed class FakeTimeSource : ITimeSource
{
    private TimeSpan _elapsed;

    public TimeSpan Elapsed => _elapsed;
    public bool IsRunning { get; private set; }

    public void Start() => IsRunning = true;
    public void Stop() => IsRunning = false;

    public void Reset()
    {
        IsRunning = false;
        _elapsed = TimeSpan.Zero;
    }

    /// <summary>Avanza el reloj solo si está en marcha (igual que Stopwatch).</summary>
    public void Advance(TimeSpan by)
    {
        if (IsRunning)
        {
            _elapsed += by;
        }
    }
}

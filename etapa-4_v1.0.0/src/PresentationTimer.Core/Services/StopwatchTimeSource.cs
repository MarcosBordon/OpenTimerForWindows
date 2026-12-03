using System.Diagnostics;
using PresentationTimer.Core.Interfaces;

namespace PresentationTimer.Core.Services;

/// <summary>Reloj de alta precisión basado en Stopwatch (DEV-0103).</summary>
public sealed class StopwatchTimeSource : ITimeSource
{
    private readonly Stopwatch _stopwatch = new();

    public TimeSpan Elapsed => _stopwatch.Elapsed;
    public bool IsRunning => _stopwatch.IsRunning;

    public void Start() => _stopwatch.Start();
    public void Stop() => _stopwatch.Stop();
    public void Reset() => _stopwatch.Reset();
}

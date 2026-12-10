namespace PresentationTimer.Core.Interfaces;

/// <summary>
/// Reloj monótono. En producción se implementa con Stopwatch;
/// en las pruebas se reemplaza por un reloj simulado.
/// </summary>
public interface ITimeSource
{
    TimeSpan Elapsed { get; }
    bool IsRunning { get; }
    void Start();
    void Stop();
    void Reset();
}

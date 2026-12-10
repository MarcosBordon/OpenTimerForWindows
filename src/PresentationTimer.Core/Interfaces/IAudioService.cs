using PresentationTimer.Core.Enums;

namespace PresentationTimer.Core.Interfaces;

/// <summary>Reproducción de sonidos (DEV-0302). Implementado en la aplicación WPF.</summary>
public interface IAudioService
{
    /// <summary>Volumen de 0 a 100.</summary>
    int Volume { get; set; }

    /// <summary>Reproduce un sonido. Devuelve false si no fue posible (sin lanzar excepciones).</summary>
    bool Play(SoundCue cue);
}

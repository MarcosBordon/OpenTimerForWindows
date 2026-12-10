using System.IO;
using System.Media;
using System.Reflection;
using System.Runtime.InteropServices;
using PresentationTimer.Core.Enums;
using PresentationTimer.Core.Interfaces;

namespace PresentationTimer.App.Services;

/// <summary>
/// Reproducción de alertas (DEV-0302).
/// - Sonidos incrustados en el ejecutable (bamboo.wav y bell.wav).
/// - Un único sonido a la vez (detiene el anterior antes de reproducir).
/// - Nunca lanza excepciones: si el audio no está disponible, registra el error y continúa.
/// </summary>
public sealed class AudioService : IAudioService, IDisposable
{
    private readonly object _sync = new();
    private readonly Dictionary<SoundCue, SoundPlayer> _players = new();
    private readonly Action<Exception, string>? _onError;
    private int _volume = 80;
    private bool _disposed;

    public AudioService(Action<Exception, string>? onError = null)
    {
        _onError = onError;
        ApplyVolume();
    }

    public int Volume
    {
        get => _volume;
        set
        {
            _volume = Math.Clamp(value, 0, 100);
            ApplyVolume();
        }
    }

    public bool Play(SoundCue cue)
    {
        if (_disposed || _volume == 0)
        {
            return false;
        }

        lock (_sync)
        {
            try
            {
                foreach (var existing in _players.Values)
                {
                    existing.Stop();
                }

                var player = GetOrCreatePlayer(cue);
                if (player is null)
                {
                    return false;
                }

                player.Play(); // Asíncrono: no bloquea la interfaz.
                return true;
            }
            catch (Exception ex)
            {
                _onError?.Invoke(ex, $"AudioService.Play({cue})");
                return false;
            }
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        lock (_sync)
        {
            foreach (var player in _players.Values)
            {
                player.Stop();
                player.Stream?.Dispose();
                player.Dispose();
            }

            _players.Clear();
        }
    }

    private SoundPlayer? GetOrCreatePlayer(SoundCue cue)
    {
        if (_players.TryGetValue(cue, out var cached))
        {
            return cached;
        }

        var resourceName = cue switch
        {
            SoundCue.Bamboo => "PresentationTimer.Sounds.bamboo.wav",
            SoundCue.Bell => "PresentationTimer.Sounds.bell.wav",
            _ => null
        };

        if (resourceName is null)
        {
            return null;
        }

        var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
        if (stream is null)
        {
            _onError?.Invoke(new FileNotFoundException("Recurso de audio no encontrado.", resourceName), "AudioService");
            return null;
        }

        var player = new SoundPlayer(stream);
        player.Load();
        _players[cue] = player;
        return player;
    }

    /// <summary>Ajusta el volumen de la aplicación (no modifica el volumen general de Windows).</summary>
    private void ApplyVolume()
    {
        try
        {
            var level = (uint)Math.Round(_volume / 100.0 * 0xFFFF);
            _ = waveOutSetVolume(IntPtr.Zero, level | (level << 16));
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
            _onError?.Invoke(ex, "AudioService.Volume");
        }
    }

    [DllImport("winmm.dll")]
    private static extern int waveOutSetVolume(IntPtr hwo, uint dwVolume);
}

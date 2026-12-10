using System.Globalization;
using System.Windows.Input;
using System.Windows.Threading;
using PresentationTimer.Core.Enums;
using PresentationTimer.Core.Interfaces;
using PresentationTimer.Core.Models;
using PresentationTimer.Core.Services;

namespace PresentationTimer.App.ViewModels;

/// <summary>
/// ViewModel de la ventana flotante (DEV-0104).
/// La interfaz consulta el tiempo restante cada 100 ms; el cálculo real lo hace TimerService con Stopwatch.
/// </summary>
public sealed class MainViewModel : ObservableObject, IDisposable
{
    private static readonly TimeSpan RefreshInterval = TimeSpan.FromMilliseconds(100);

    private readonly ITimerService _timer;
    private readonly DispatcherTimer _uiTimer;
    private readonly IAlertService _alerts;
    private readonly IAudioService _audio;
    private readonly SettingsService _settingsService;
    private readonly AppSettings _settings;

    private TimeSpan _remainingTime;
    private string _displayTime = "00:00";
    private TimerState _currentState = TimerState.Ready;
    private VisualState _visualState = VisualState.Normal;
    private bool _isCompact;
    private double _opacity;
    private int _volume;
    private bool _disposed;

    public MainViewModel(
        ITimerService timer,
        IAlertService alerts,
        IAudioService audio,
        SettingsService settingsService,
        AppSettings settings)
    {
        _timer = timer ?? throw new ArgumentNullException(nameof(timer));
        _alerts = alerts ?? throw new ArgumentNullException(nameof(alerts));
        _audio = audio ?? throw new ArgumentNullException(nameof(audio));
        _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _opacity = settings.Opacity;
        _volume = settings.Volume;
        _audio.Volume = settings.Volume;
        _isCompact = settings.CompactMode;

        StartCommand = new RelayCommand(() => Execute(() => _timer.Start()), () => CurrentState == TimerState.Ready);
        PauseCommand = new RelayCommand(() => Execute(() => _timer.Pause()), () => CurrentState == TimerState.Running);
        ResumeCommand = new RelayCommand(() => Execute(() => _timer.Resume()), () => CurrentState == TimerState.Paused);
        ResetCommand = new RelayCommand(() => Execute(_timer.Reset));
        AddFiveMinutesCommand = new RelayCommand(() => Execute(() => _timer.AddFiveMinutes()), CanAdjust);
        RemoveFiveMinutesCommand = new RelayCommand(() => Execute(() => _timer.RemoveFiveMinutes()), CanAdjust);
        SetOpacityCommand = new RelayCommand(p => { if (TryParse(p, out var v)) { Opacity = v; } });
        SetVolumeCommand = new RelayCommand(p => { if (TryParse(p, out var v)) { Volume = (int)v; } });
        SetInitialMinutesCommand = new RelayCommand(p => { if (TryParse(p, out var v)) { SetInitialMinutes((int)v); } });

        _uiTimer = new DispatcherTimer(DispatcherPriority.Normal) { Interval = RefreshInterval };
        _uiTimer.Tick += (_, _) => Refresh();
        Refresh();
        _uiTimer.Start();
    }

    // ---------- Propiedades (DEV-0104) ----------

    public TimeSpan RemainingTime
    {
        get => _remainingTime;
        private set => SetProperty(ref _remainingTime, value);
    }

    public string DisplayTime
    {
        get => _displayTime;
        private set => SetProperty(ref _displayTime, value);
    }

    public TimerState CurrentState
    {
        get => _currentState;
        private set
        {
            if (SetProperty(ref _currentState, value))
            {
                OnPropertyChanged(nameof(IsReady));
                OnPropertyChanged(nameof(IsRunning));
                OnPropertyChanged(nameof(IsPaused));
                OnPropertyChanged(nameof(IsFinished));
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    public bool IsReady => CurrentState == TimerState.Ready;
    public bool IsRunning => CurrentState == TimerState.Running;
    public bool IsPaused => CurrentState == TimerState.Paused;
    public bool IsFinished => CurrentState == TimerState.Finished;

    public VisualState VisualState
    {
        get => _visualState;
        private set => SetProperty(ref _visualState, value);
    }

    /// <summary>Modo compacto (DEV-0304): solo el contador; los controles aparecen al pasar el mouse.</summary>
    public bool IsCompact
    {
        get => _isCompact;
        set => SetProperty(ref _isCompact, value);
    }

    /// <summary>Opacidad de la ventana (DEV-0403).</summary>
    public double Opacity
    {
        get => _opacity;
        set => SetProperty(ref _opacity, Math.Clamp(value, 0.3, 1.0));
    }

    public int Volume
    {
        get => _volume;
        set
        {
            if (SetProperty(ref _volume, Math.Clamp(value, 0, 100)))
            {
                _audio.Volume = _volume;
            }
        }
    }

    public int InitialMinutes => _settings.InitialMinutes;

    public AppSettings Settings => _settings;

    // ---------- Comandos (DEV-0104 / DEV-0204) ----------

    public ICommand StartCommand { get; }
    public ICommand PauseCommand { get; }
    public ICommand ResumeCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand AddFiveMinutesCommand { get; }
    public ICommand RemoveFiveMinutesCommand { get; }
    public ICommand SetOpacityCommand { get; }
    public ICommand SetVolumeCommand { get; }
    public ICommand SetInitialMinutesCommand { get; }

    private void Refresh()
    {
        var remaining = _timer.GetRemainingTime();
        var state = _timer.State;

        RemainingTime = remaining;
        DisplayTime = TimeFormatter.Format(remaining);
        CurrentState = state;

        var alert = _alerts.Evaluate(remaining, state);
        if (alert == AlertType.TwoMinutes)
        {
            _audio.Play(SoundCue.Bell);
        }
        else if (alert == AlertType.FiveMinutes)
        {
            _audio.Play(SoundCue.Bamboo);
        }

        VisualState = AlertService.GetVisualState(remaining, state);
    }

    private void Execute(Action action)
    {
        action();
        Refresh();
    }

    /// <summary>Los ajustes funcionan en Ready, Running y Paused (DEV-0204).</summary>
    private bool CanAdjust() => CurrentState != TimerState.Finished;

    private void SetInitialMinutes(int minutes)
    {
        _settings.InitialMinutes = Math.Clamp(minutes, 1, 99);
        if (_timer.State == TimerState.Ready)
        {
            _timer.SetDuration(TimeSpan.FromMinutes(_settings.InitialMinutes));
            Refresh();
        }

        OnPropertyChanged(nameof(InitialMinutes));
        _settingsService.Save(_settings);
    }

    /// <summary>Guarda preferencias y posición de la ventana (DEV-0401).</summary>
    public void SaveSettings(string? monitorDeviceName, int? offsetX, int? offsetY)
    {
        _settings.Opacity = Opacity;
        _settings.Volume = Volume;
        _settings.CompactMode = IsCompact;
        _settings.MonitorDeviceName = monitorDeviceName;
        _settings.OffsetX = offsetX;
        _settings.OffsetY = offsetY;
        _settingsService.Save(_settings);
    }

    private static bool TryParse(object? parameter, out double value) =>
        double.TryParse(
            Convert.ToString(parameter, CultureInfo.InvariantCulture),
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out value);

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _uiTimer.Stop();
    }
}

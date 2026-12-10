using System.Windows.Input;
using System.Windows.Threading;
using PresentationTimer.Core.Enums;
using PresentationTimer.Core.Interfaces;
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

    private TimeSpan _remainingTime;
    private string _displayTime = "00:00";
    private TimerState _currentState = TimerState.Ready;
    private VisualState _visualState = VisualState.Normal;
    private bool _isCompact;
    private bool _disposed;

    public MainViewModel(
        ITimerService timer,
        IAlertService alerts,
        IAudioService audio)
    {
        _timer = timer ?? throw new ArgumentNullException(nameof(timer));
        _alerts = alerts ?? throw new ArgumentNullException(nameof(alerts));
        _audio = audio ?? throw new ArgumentNullException(nameof(audio));

        StartCommand = new RelayCommand(() => Execute(() => _timer.Start()), () => CurrentState == TimerState.Ready);
        PauseCommand = new RelayCommand(() => Execute(() => _timer.Pause()), () => CurrentState == TimerState.Running);
        ResumeCommand = new RelayCommand(() => Execute(() => _timer.Resume()), () => CurrentState == TimerState.Paused);
        ResetCommand = new RelayCommand(() => Execute(_timer.Reset));
        AddFiveMinutesCommand = new RelayCommand(() => Execute(() => _timer.AddFiveMinutes()), CanAdjust);
        RemoveFiveMinutesCommand = new RelayCommand(() => Execute(() => _timer.RemoveFiveMinutes()), CanAdjust);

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

    // ---------- Comandos (DEV-0104 / DEV-0204) ----------

    public ICommand StartCommand { get; }
    public ICommand PauseCommand { get; }
    public ICommand ResumeCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand AddFiveMinutesCommand { get; }
    public ICommand RemoveFiveMinutesCommand { get; }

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

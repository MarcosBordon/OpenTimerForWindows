using PresentationTimer.Core.Enums;
using PresentationTimer.Core.Services;
using Xunit;

namespace PresentationTimer.Tests;

/// <summary>DEV-0106: inicio, pausa, continuación, reinicio, finalización, tiempo no negativo y transiciones.</summary>
public class TimerServiceTests
{
    private readonly FakeTimeSource _clock = new();

    private TimerService CreateTimer(int minutes = 15) => new(_clock, TimeSpan.FromMinutes(minutes));

    [Fact]
    public void NewTimer_IsReady_WithFullDuration()
    {
        var timer = CreateTimer();

        Assert.Equal(TimerState.Ready, timer.State);
        Assert.Equal(TimeSpan.FromMinutes(15), timer.GetRemainingTime());
    }

    [Fact]
    public void Start_FromReady_ChangesToRunning_AndCountsDown()
    {
        var timer = CreateTimer();

        Assert.True(timer.Start());
        _clock.Advance(TimeSpan.FromSeconds(10));

        Assert.Equal(TimerState.Running, timer.State);
        Assert.Equal(TimeSpan.FromMinutes(15) - TimeSpan.FromSeconds(10), timer.GetRemainingTime());
    }

    [Fact]
    public void Pause_StopsCountdown()
    {
        var timer = CreateTimer();
        timer.Start();
        _clock.Advance(TimeSpan.FromMinutes(1));

        Assert.True(timer.Pause());
        _clock.Advance(TimeSpan.FromMinutes(5));

        Assert.Equal(TimerState.Paused, timer.State);
        Assert.Equal(TimeSpan.FromMinutes(14), timer.GetRemainingTime());
    }

    [Fact]
    public void Resume_ContinuesFromPausedTime()
    {
        var timer = CreateTimer();
        timer.Start();
        _clock.Advance(TimeSpan.FromMinutes(1));
        timer.Pause();

        Assert.True(timer.Resume());
        _clock.Advance(TimeSpan.FromMinutes(2));

        Assert.Equal(TimerState.Running, timer.State);
        Assert.Equal(TimeSpan.FromMinutes(12), timer.GetRemainingTime());
    }

    [Fact]
    public void Reset_FromRunning_ReturnsToReadyWithFullDuration()
    {
        var timer = CreateTimer();
        timer.Start();
        _clock.Advance(TimeSpan.FromMinutes(3));

        timer.Reset();

        Assert.Equal(TimerState.Ready, timer.State);
        Assert.Equal(TimeSpan.FromMinutes(15), timer.GetRemainingTime());
    }

    [Fact]
    public void Reset_FromPaused_ReturnsToReady()
    {
        var timer = CreateTimer();
        timer.Start();
        _clock.Advance(TimeSpan.FromMinutes(3));
        timer.Pause();

        timer.Reset();

        Assert.Equal(TimerState.Ready, timer.State);
        Assert.Equal(TimeSpan.FromMinutes(15), timer.GetRemainingTime());
    }

    [Fact]
    public void Reset_FromFinished_ReturnsToReady()
    {
        var timer = CreateTimer(1);
        timer.Start();
        _clock.Advance(TimeSpan.FromMinutes(2));
        timer.GetRemainingTime();
        Assert.Equal(TimerState.Finished, timer.State);

        timer.Reset();

        Assert.Equal(TimerState.Ready, timer.State);
        Assert.Equal(TimeSpan.FromMinutes(1), timer.GetRemainingTime());
    }

    [Fact]
    public void ReachingZero_ChangesToFinished_AndRaisesEvent()
    {
        var timer = CreateTimer(1);
        TimerState? lastEvent = null;
        timer.StateChanged += (_, state) => lastEvent = state;

        timer.Start();
        _clock.Advance(TimeSpan.FromSeconds(60));

        Assert.Equal(TimeSpan.Zero, timer.GetRemainingTime());
        Assert.Equal(TimerState.Finished, timer.State);
        Assert.Equal(TimerState.Finished, lastEvent);
        Assert.False(_clock.IsRunning);
    }

    [Fact]
    public void RemainingTime_IsNeverNegative()
    {
        var timer = CreateTimer(1);
        timer.Start();
        _clock.Advance(TimeSpan.FromMinutes(10));

        Assert.Equal(TimeSpan.Zero, timer.GetRemainingTime());
    }

    [Fact]
    public void InvalidTransitions_AreRejected()
    {
        var timer = CreateTimer(1);

        Assert.False(timer.Pause());
        Assert.False(timer.Resume());

        Assert.True(timer.Start());
        Assert.False(timer.Start());
        Assert.False(timer.Resume());

        _clock.Advance(TimeSpan.FromMinutes(2));
        timer.GetRemainingTime();

        Assert.False(timer.Start());
        Assert.False(timer.Pause());
        Assert.False(timer.Resume());
        Assert.Equal(TimerState.Finished, timer.State);
    }

    [Fact]
    public void Duration_IsClampedToLimits()
    {
        Assert.Equal(TimerService.MinimumDuration, new TimerService(_clock, TimeSpan.Zero).Duration);
        Assert.Equal(TimerService.MaximumDuration, new TimerService(_clock, TimeSpan.FromHours(5)).Duration);
    }

    [Fact]
    public void SetDuration_IsOnlyAllowedWhenReady()
    {
        var timer = CreateTimer();

        Assert.True(timer.SetDuration(TimeSpan.FromMinutes(20)));
        Assert.Equal(TimeSpan.FromMinutes(20), timer.GetRemainingTime());

        timer.Start();
        Assert.False(timer.SetDuration(TimeSpan.FromMinutes(30)));
    }

    [Fact]
    public void StopwatchTimeSource_MeasuresRealElapsedTime()
    {
        var source = new StopwatchTimeSource();

        source.Start();
        Thread.Sleep(200);
        source.Stop();

        Assert.InRange(source.Elapsed.TotalMilliseconds, 150, 2000);
    }
}

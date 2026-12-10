using PresentationTimer.Core.Enums;
using PresentationTimer.Core.Services;
using Xunit;

namespace PresentationTimer.Tests;

/// <summary>DEV-0205: incrementos, reducciones, límites, ajustes en ejecución y pausa, reinicio y precisión.</summary>
public class TimeAdjustmentTests
{
    private readonly FakeTimeSource _clock = new();

    private TimerService CreateTimer(int minutes) => new(_clock, TimeSpan.FromMinutes(minutes));

    [Fact]
    public void AddFiveMinutes_InReady_UpdatesDuration_AndResetUsesIt()
    {
        var timer = CreateTimer(20);

        Assert.True(timer.AddFiveMinutes());
        Assert.Equal(TimeSpan.FromMinutes(25), timer.Duration);

        timer.Start();
        _clock.Advance(TimeSpan.FromMinutes(4));
        timer.Reset();

        Assert.Equal(TimeSpan.FromMinutes(25), timer.GetRemainingTime());
    }

    [Fact]
    public void AddFiveMinutes_WhileRunning_DoesNotStopTheCounter()
    {
        var timer = CreateTimer(20);
        timer.Start();
        _clock.Advance(TimeSpan.FromMinutes(2));

        Assert.True(timer.AddFiveMinutes());

        Assert.Equal(TimerState.Running, timer.State);
        Assert.True(_clock.IsRunning);
        Assert.Equal(TimeSpan.FromMinutes(23), timer.GetRemainingTime());
        Assert.Equal(TimeSpan.FromMinutes(25), timer.Duration);
    }

    [Fact]
    public void RemoveFiveMinutes_WhilePaused_StaysPaused_AndResetUsesNewDuration()
    {
        var timer = CreateTimer(20);
        timer.Start();
        _clock.Advance(TimeSpan.FromMinutes(3));
        timer.Pause();

        Assert.True(timer.RemoveFiveMinutes());

        Assert.Equal(TimerState.Paused, timer.State);
        Assert.Equal(TimeSpan.FromMinutes(12), timer.GetRemainingTime());

        timer.Reset();
        Assert.Equal(TimeSpan.FromMinutes(15), timer.GetRemainingTime());
    }

    [Fact]
    public void RemoveFiveMinutes_NeverGoesNegative_AndFinishesTheTimer()
    {
        var timer = CreateTimer(10);
        timer.Start();
        _clock.Advance(TimeSpan.FromMinutes(7));

        Assert.True(timer.RemoveFiveMinutes());

        Assert.Equal(TimeSpan.Zero, timer.GetRemainingTime());
        Assert.Equal(TimerState.Finished, timer.State);
    }

    [Fact]
    public void RemoveFiveMinutes_InReady_RespectsMinimumDuration()
    {
        var timer = CreateTimer(3);

        Assert.True(timer.RemoveFiveMinutes());
        Assert.Equal(TimerService.MinimumDuration, timer.GetRemainingTime());

        Assert.False(timer.RemoveFiveMinutes());
        Assert.Equal(TimerService.MinimumDuration, timer.GetRemainingTime());
    }

    [Fact]
    public void AddFiveMinutes_RespectsMaximumDuration()
    {
        var timer = CreateTimer(97);

        Assert.True(timer.AddFiveMinutes());
        Assert.Equal(TimerService.MaximumDuration, timer.GetRemainingTime());

        Assert.False(timer.AddFiveMinutes());
    }

    [Fact]
    public void Adjustments_AreIgnoredWhenFinished()
    {
        var timer = CreateTimer(1);
        timer.Start();
        _clock.Advance(TimeSpan.FromMinutes(2));
        timer.GetRemainingTime();

        Assert.False(timer.AddFiveMinutes());
        Assert.False(timer.RemoveFiveMinutes());
        Assert.Equal(TimerState.Finished, timer.State);
    }

    [Fact]
    public void Adjustments_DoNotIntroduceDrift()
    {
        var timer = CreateTimer(20);
        timer.Start();

        for (var i = 0; i < 10; i++)
        {
            _clock.Advance(TimeSpan.FromSeconds(30));
            timer.AddFiveMinutes();
            _clock.Advance(TimeSpan.FromSeconds(30));
            timer.RemoveFiveMinutes();
        }

        Assert.Equal(TimeSpan.FromMinutes(10), timer.GetRemainingTime());
        Assert.Equal(TimeSpan.FromMinutes(20), timer.Duration);
    }
}

using PresentationTimer.Core.Enums;
using PresentationTimer.Core.Services;
using Xunit;

namespace PresentationTimer.Tests;

/// <summary>DEV-0306: alertas de 5 y 2 minutos, rearme, umbrales atravesados, pausa, reinicio y finalización.</summary>
public class AlertServiceTests
{
    private readonly AlertService _alerts = new();

    private AlertType At(double minutes, TimerState state = TimerState.Running) =>
        _alerts.Evaluate(TimeSpan.FromSeconds(minutes * 60), state);

    [Fact]
    public void FiveMinuteAlert_FiresOnceWhenCrossing()
    {
        Assert.Equal(AlertType.None, At(6));
        Assert.Equal(AlertType.FiveMinutes, At(5));
        Assert.Equal(AlertType.None, At(4.99));
        Assert.Equal(AlertType.None, At(4));
    }

    [Fact]
    public void TwoMinuteAlert_FiresOnceWhenCrossing()
    {
        At(6);
        Assert.Equal(AlertType.FiveMinutes, At(4.9));
        Assert.Equal(AlertType.None, At(2.5));
        Assert.Equal(AlertType.TwoMinutes, At(2));
        Assert.Equal(AlertType.None, At(1.5));
    }

    [Fact]
    public void Alert_IsRearmedAfterTimeGoesAboveThreshold()
    {
        At(6);
        Assert.Equal(AlertType.FiveMinutes, At(4.9));

        Assert.Equal(AlertType.None, At(9.9));   // +5 minutos
        Assert.Equal(AlertType.FiveMinutes, At(4.9));
    }

    [Fact]
    public void JumpAcrossBothThresholds_FiresOnlyMostUrgent()
    {
        At(6);
        Assert.Equal(AlertType.TwoMinutes, At(1));
        Assert.Equal(AlertType.None, At(0.5));
    }

    [Fact]
    public void NoAlertWhilePaused_AlertFiresWhenResumed()
    {
        At(6);
        Assert.Equal(AlertType.None, At(4, TimerState.Paused));
        Assert.Equal(AlertType.FiveMinutes, At(4));
    }

    [Fact]
    public void NoAlert_WhenStartingBelowThreshold()
    {
        Assert.Equal(AlertType.None, At(4));
        Assert.Equal(AlertType.None, At(3));
    }

    [Fact]
    public void ResetAboveThreshold_RearmsAlerts()
    {
        At(6);
        At(4.9);
        At(1.9);

        Assert.Equal(AlertType.None, At(15, TimerState.Ready));
        At(14);
        Assert.Equal(AlertType.FiveMinutes, At(5));
        Assert.Equal(AlertType.TwoMinutes, At(2));
    }

    [Fact]
    public void NoAlert_WhenFinishedOrReady()
    {
        At(6);
        Assert.Equal(AlertType.None, At(0, TimerState.Finished));
        Assert.Equal(AlertType.None, At(4, TimerState.Ready));
    }

    [Theory]
    [InlineData(10, TimerState.Running, VisualState.Normal)]
    [InlineData(5, TimerState.Running, VisualState.Warning)]
    [InlineData(3, TimerState.Paused, VisualState.Warning)]
    [InlineData(2, TimerState.Running, VisualState.Critical)]
    [InlineData(0.5, TimerState.Running, VisualState.Critical)]
    [InlineData(0, TimerState.Finished, VisualState.Finished)]
    public void GetVisualState_MapsRemainingTimeToColor(double minutes, TimerState state, VisualState expected)
    {
        Assert.Equal(expected, AlertService.GetVisualState(TimeSpan.FromSeconds(minutes * 60), state));
    }
}

using PresentationTimer.Core.Services;
using Xunit;

namespace PresentationTimer.Tests;

public class TimeFormatterTests
{
    [Theory]
    [InlineData(900_000, "15:00")]
    [InlineData(899_400, "15:00")]
    [InlineData(899_000, "14:59")]
    [InlineData(1, "00:01")]
    [InlineData(0, "00:00")]
    [InlineData(-5_000, "00:00")]
    [InlineData(5_999_000, "99:59")]
    public void Format_ShowsMinutesAndSeconds(long milliseconds, string expected)
    {
        Assert.Equal(expected, TimeFormatter.Format(TimeSpan.FromMilliseconds(milliseconds)));
    }
}

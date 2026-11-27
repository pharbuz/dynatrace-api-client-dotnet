using System.Text.Json;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Core;

public sealed class DynatraceTimeTests
{
    [Fact]
    [Trait("Matrix", "T-INF-16")]
    public void InstantIsFormattedAsIsoWithMilliseconds()
    {
        DynatraceTime time = new DateTimeOffset(2021, 5, 1, 12, 0, 0, 7, TimeSpan.FromHours(2));

        Assert.Equal("2021-05-01T10:00:00.007", time.ToIsoString());
        Assert.Equal(new DateTimeOffset(2021, 5, 1, 10, 0, 0, 7, TimeSpan.Zero), time.Instant);
        Assert.Null(time.Text);
    }

    [Fact]
    [Trait("Matrix", "T-INF-16")]
    [Trait("Difference", "I-17")]
    public void InstantIsFormattedLikeDatetimeToInt64WithCorrectUtcConversion()
    {
        DynatraceTime time = new DateTimeOffset(2021, 5, 1, 12, 0, 0, TimeSpan.FromHours(2));

        Assert.Equal("1619863200000", time.ToUnixMillisecondsString());
    }

    [Fact]
    public void TextPassesThroughUnchanged()
    {
        DynatraceTime time = "now-2w";

        Assert.Equal("now-2w", time.ToIsoString());
        Assert.Equal("now-2w", time.ToUnixMillisecondsString());
        Assert.Null(time.Instant);
        Assert.Throws<ArgumentException>(() => DynatraceTime.FromString(" "));
    }

    [Fact]
    public void EqualityDistinguishesTextAndInstants()
    {
        var instant = DateTimeOffset.UnixEpoch;

        Assert.Equal(DynatraceTime.FromDateTimeOffset(instant), (DynatraceTime)instant);
        Assert.Equal(DynatraceTime.FromString("now"), (DynatraceTime)"now");
        Assert.NotEqual((DynatraceTime)"now", (DynatraceTime)instant);
    }

    [Fact]
    public void JsonUsesTheIsoForm()
    {
        var json = JsonSerializer.Serialize(
            (DynatraceTime)new DateTimeOffset(2021, 5, 1, 10, 0, 0, TimeSpan.Zero), TestJsonContext.Default.DynatraceTime);

        Assert.Equal("\"2021-05-01T10:00:00.000\"", json);
        Assert.Equal("now-1d", JsonSerializer.Deserialize("\"now-1d\"", TestJsonContext.Default.DynatraceTime).Text);
    }
}

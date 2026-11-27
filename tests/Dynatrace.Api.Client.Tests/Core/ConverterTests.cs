using System.Text.Json;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Core;

public sealed class ConverterTests
{
    [Theory]
    [InlineData("""{"required":1621240000000,"optional":1621240000000,"iso":"2021-05-17T08:26:40.000Z"}""")]
    [InlineData("""{"required":"1621240000000","optional":"1621240000000","iso":"2021-05-17T08:26:40Z"}""")]
    [Trait("Matrix", "T-INF-16")]
    public void TimestampsReadNumbersNumericStringsAndIsoWithOrWithoutMilliseconds(string json)
    {
        var model = JsonSerializer.Deserialize(json, TestJsonContext.Default.TimestampModel)!;
        var expected = new DateTimeOffset(2021, 5, 17, 8, 26, 40, TimeSpan.Zero);

        Assert.Equal(expected, model.Required);
        Assert.Equal(expected, model.Optional);
        Assert.Equal(expected, model.Iso);
        Assert.Equal(TimeSpan.Zero, model.Iso.Offset);
    }

    [Theory]
    [InlineData("""{"optional":0}""")]
    [InlineData("""{"optional":null}""")]
    [InlineData("""{}""")]
    public void OptionalTimestampZeroOrNullIsNull(string json)
        => Assert.Null(JsonSerializer.Deserialize(json, TestJsonContext.Default.TimestampModel)!.Optional);

    [Theory]
    [InlineData("""{"required":"soon"}""")]
    [InlineData("""{"required":true}""")]
    [InlineData("""{"iso":12}""")]
    [InlineData("""{"iso":"not a date"}""")]
    public void InvalidTimestampsThrowJsonException(string json)
        => Assert.ThrowsAny<JsonException>(() => JsonSerializer.Deserialize(json, TestJsonContext.Default.TimestampModel));

    [Fact]
    public void TimestampsAreWrittenAsMillisecondsAndIso()
    {
        var instant = new DateTimeOffset(2021, 5, 17, 10, 26, 40, 5, TimeSpan.FromHours(2));
        var json = JsonSerializer.Serialize(
            new TimestampModel { Required = instant, Optional = null, Iso = instant }, TestJsonContext.Default.TimestampModel);

        Assert.Equal("""{"required":1621240000005,"iso":"2021-05-17T08:26:40.005Z"}""", json);
    }
}

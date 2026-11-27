using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Core;

public sealed class QueryBuilderTests
{
    [Fact]
    public void ValuesAreFormattedForTheApi()
    {
        var query = new QueryBuilder()
            .Add("flag", true)
            .Add("off", false)
            .Add("ratio", 1.0)
            .Add("quarter", 0.25)
            .Add("big", 9_007_199_254_740_993L)
            .AddCommaJoined("addFields", ["a", "b"])
            .AddCommaJoined("empty", Array.Empty<string>());

        Assert.Equal("flag=true&off=false&ratio=1.0&quarter=0.25&big=9007199254740993&addFields=a%2Cb", query.ToString());
    }

    [Fact]
    public void ValuesArePercentEncodedWithSpaceAsPercent20()
    {
        var query = new QueryBuilder().Add("entitySelector", "type(HOST),tag(\"a b\")").Add("x", "a+b&c=d");

        Assert.Equal("entitySelector=type%28HOST%29%2Ctag%28%22a%20b%22%29&x=a%2Bb%26c%3Dd", query.ToString());
    }

    [Fact]
    public void TimesUseTheApiFormats()
    {
        var instant = new DateTimeOffset(2021, 5, 1, 12, 0, 0, TimeSpan.FromHours(2));
        var query = new QueryBuilder().AddIso("from", instant).AddIso("to", "now-1h").AddUnixMilliseconds("start", instant);

        Assert.Equal(
            [new("from", "2021-05-01T10:00:00.000"), new("to", "now-1h"), new("start", "1619863200000")],
            QueryString.Parse(query.ToString()));
    }

    [Fact]
    public void BuildKeepsEndpointPathPrefixForManagedEnvironments()
    {
        var endpoint = RequestUri.ValidateEndpoint(new Uri("https://managed.example.com/e/abc-123"), "endpoint");

        var uri = RequestUri.Build(endpoint, "api/v2/entities", new QueryBuilder().Add("pageSize", 5));

        Assert.Equal("https://managed.example.com/e/abc-123/api/v2/entities?pageSize=5", uri.AbsoluteUri);
    }

    [Fact]
    public void SegmentsAreEscapedAndDotSegmentsRejected()
    {
        Assert.Equal("a%2Fb%20c:1", RequestUri.Segment("a/b c:1"));
        Assert.Equal("user@example.com", RequestUri.Segment("user@example.com"));
        Assert.Equal("dt.statistics.GenericForecastAnalyzer:execute", RequestUri.Segment("dt.statistics.GenericForecastAnalyzer:execute"));
        Assert.Equal("100%25%3Fq%23f", RequestUri.Segment("100%?q#f"));
        Assert.Equal("%C5%BC", RequestUri.Segment("ż"));
        Assert.ThrowsAny<ArgumentException>(() => RequestUri.Segment(".."));
        Assert.ThrowsAny<ArgumentException>(() => RequestUri.Segment(" "));
        Assert.Equal("https%3A%2F%2Fx", RequestUri.PreEncodedSegment("https%3A%2F%2Fx"));
        Assert.ThrowsAny<ArgumentException>(() => RequestUri.PreEncodedSegment("a/b"));
    }

    [Theory]
    [InlineData("http://tenant.example.com")]
    [InlineData("https://user@tenant.example.com")]
    [InlineData("https://tenant.example.com/?q=1")]
    [InlineData("https://tenant.example.com/#f")]
    [Trait("Difference", "I-08")]
    public void EndpointsMustBePlainHttps(string endpoint)
        => Assert.ThrowsAny<ArgumentException>(() => RequestUri.ValidateEndpoint(new Uri(endpoint), "endpoint"));
}

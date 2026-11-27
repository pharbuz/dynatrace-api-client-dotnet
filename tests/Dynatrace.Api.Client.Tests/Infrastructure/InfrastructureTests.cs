using System.Net;
using System.Text;
using System.Text.Json;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Infrastructure;

public sealed class InfrastructureTests
{
    private const int RecordedFixtureCount = 140;

    [Fact]
    public void QueryParsingKeepsRepeatedKeysInOrder()
    {
        var query = QueryString.Parse("?tag=first&tag=second&limit=20&enabled=false");

        Assert.Equal(
            [new("tag", "first"), new("tag", "second"), new("limit", "20"), new("enabled", "false")],
            query);
    }

    [Fact]
    public void QueryParsingDecodesPercentEncodingAndKeepsPlusLiteral()
    {
        var query = QueryString.Parse("entitySelector=type%28HOST%29%2Ctag%28%22a%20b%22%29&from=now-2w&x=a+b&flag");

        Assert.Equal("type(HOST),tag(\"a b\")", query[0].Value);
        Assert.Equal("now-2w", query[1].Value);
        Assert.Equal("a+b", query[2].Value);
        Assert.Equal(new KeyValuePair<string, string>("flag", string.Empty), query[3]);
    }

    [Fact]
    public void QueryParsingHandlesEmptyQuery()
    {
        Assert.Empty(QueryString.Parse(string.Empty));
        Assert.Empty(QueryString.Parse("?"));
    }

    [Fact]
    public void JsonAssertTreatsNullPropertiesAsAbsent()
    {
        JsonAssert.Equivalent("""{"a":null,"b":1}""", """{"b":1}""");
        JsonAssert.Equivalent("""{"outer":{"inner":null}}""", """{"outer":{}}""");
    }

    [Fact]
    public void JsonAssertIgnoresPropertyOrderButNotArrayOrderOrValues()
    {
        JsonAssert.Equivalent("""{"a":1,"b":[1,2]}""", """{"b":[1,2],"a":1}""");

        Assert.False(JsonAssert.AreEquivalent("""{"b":[1,2]}""", """{"b":[2,1]}"""));
        Assert.False(JsonAssert.AreEquivalent("""{"a":1}""", """{"a":2}"""));
        Assert.False(JsonAssert.AreEquivalent("""{"a":1}""", """{"a":1,"b":2}"""));
        Assert.False(JsonAssert.AreEquivalent("""[null]""", """[]"""));
    }

    [Fact]
    public void AllRecordedFixturesAreValidJsonOrEmpty()
    {
        var names = Fixture.RecordedFileNames();

        Assert.Equal(RecordedFixtureCount, names.Count);
        foreach (var name in names)
        {
            var text = Fixture.ReadText(name);
            if (text.Length > 0)
            {
                using var document = JsonDocument.Parse(text);
            }
        }
    }

    [Fact]
    public async Task FixtureResponseCarriesJsonBody()
    {
        using var response = Fixture.Load("GET_api_v2_networkZones.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("networkZones", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken), StringComparison.Ordinal);
    }

    [Fact]
    public void MissingFixtureFailsClearly()
    {
        var exception = Assert.Throws<FileNotFoundException>(() => Fixture.ReadText("GET_does_not_exist.json"));

        Assert.Contains("GET_does_not_exist.json", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RecordingHandlerCapturesRequestAndBufferedBody()
    {
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Status(HttpStatusCode.NoContent));
        using var client = ClientFactory.CreateHttpClient(handler);
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(ClientFactory.EnvironmentEndpoint, "api/v2/tags?entitySelector=type%28HOST%29&from=now-1h"))
        {
            Content = new StringContent("""{"tags":[{"key":"k"}]}""", Encoding.UTF8, "application/json"),
        };
        request.Headers.Add("Authorization", "Api-Token secret");

        using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        var captured = handler.SingleRequest;
        Assert.Equal(HttpMethod.Post, captured.Method);
        Assert.Equal("/api/v2/tags", captured.Path);
        Assert.Equal(["type(HOST)"], captured.QueryValues("entitySelector"));
        Assert.Equal("Api-Token secret", captured.Header("authorization"));
        Assert.StartsWith("application/json", captured.ContentType, StringComparison.Ordinal);
        JsonAssert.Equivalent("""{"tags":[{"key":"k","value":null}]}""", captured.BodyText);
    }

    [Fact]
    public async Task RecordingHandlerPrefersRoutesAndThenConsumesQueueInOrder()
    {
        using var handler = new RecordingHandler()
            .Route(HttpMethod.Get, "/api/v1/time", () => Fixture.Json("1"))
            .Enqueue(() => Fixture.Json("\"first\""))
            .Enqueue(() => Fixture.Json("\"second\""));
        using var client = ClientFactory.CreateHttpClient(handler);
        var token = TestContext.Current.CancellationToken;

        var first = await client.GetStringAsync(new Uri(ClientFactory.EnvironmentEndpoint, "api/v2/a"), token);
        var routed = await client.GetStringAsync(new Uri(ClientFactory.EnvironmentEndpoint, "api/v1/time"), token);
        var second = await client.GetStringAsync(new Uri(ClientFactory.EnvironmentEndpoint, "api/v2/b"), token);

        Assert.Equal(["\"first\"", "1", "\"second\""], [first, routed, second]);
        Assert.Null(handler.Requests[0].Body);
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => client.GetStringAsync(new Uri(ClientFactory.EnvironmentEndpoint, "api/v2/c"), token));
    }

    [Fact]
    public async Task OAuthTokenResponseOmitsOptionalFields()
    {
        using var response = ClientFactory.OAuthToken("abc", expiresIn: null, tokenType: null);

        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        JsonAssert.Equivalent("""{"access_token":"abc"}""", body);
    }
}

using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Core;

public sealed class HeaderTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Matrix", "T-INF-01")]
    [Trait("Difference", "I-09")]
    public async Task BodylessRequestCarriesAcceptAndAuthorizationButNoContentType()
    {
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Json("{}"));
        using var client = ClientFactory.Environment(handler);

        await client.Transport.GetJsonAsync(Ct);

        var request = handler.SingleRequest;
        Assert.Equal("application/json", request.Header("Accept"));
        Assert.Equal($"Api-Token {ClientFactory.ApiToken}", request.Header("Authorization"));
        Assert.Null(request.ContentType);
        Assert.Null(request.Header("Cookie"));
    }

    [Fact]
    [Trait("Matrix", "T-INF-09")]
    public async Task OperationHeadersReplaceDefaultHeadersAndAcceptCanBeOverridden()
    {
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Json("{}"));
        var options = ClientFactory.Options(defaultHeaders: new Dictionary<string, string>
        {
            ["X-Team"] = "observability",
            ["dt-client-context"] = "default",
        });
        using var client = ClientFactory.Environment(handler, options);
        var request = new DynatraceRequest(HttpMethod.Get, "api/v2/extensions/x/1", "GetContent")
        {
            Accept = "application/octet-stream",
            Headers = [new("dt-client-context", "operation")],
        };

        await client.Transport.SendAsync(request, Ct);

        var captured = handler.SingleRequest;
        Assert.Equal("observability", captured.Header("X-Team"));
        Assert.Equal("operation", captured.Header("dt-client-context"));
        Assert.Equal("application/octet-stream", captured.Header("Accept"));
    }

    [Fact]
    [Trait("Matrix", "T-INF-09")]
    public async Task ManagedClusterCookiesAreSentAsOneCookieHeader()
    {
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Json("{}"));
        using var client = ClientFactory.Environment(
            handler, ClientFactory.Options(session: new ManagedClusterSession("JS", "B9", "CS")));

        await client.Transport.GetJsonAsync(Ct);

        Assert.Equal("JSESSIONID=JS; ssoCSRFCookie=CS; b925d32c=B9", handler.SingleRequest.Header("Cookie"));
    }

    [Fact]
    public async Task ContentFactoriesSetTheirMediaTypes()
    {
        using var handler = new RecordingHandler()
            .Enqueue(() => Fixture.Json("{}"))
            .Enqueue(() => Fixture.Json("{}"));
        using var client = ClientFactory.Environment(handler);

        await client.Transport.SendAsync(
            new DynatraceRequest(HttpMethod.Post, "api/v2/metrics/ingest", "Ingest") { Content = Contents.Text("a 1\nb 2") }, Ct);
        await client.Transport.SendAsync(
            new DynatraceRequest(HttpMethod.Post, "api/v2/logs/ingest", "Ingest")
            {
                Content = Contents.Json(System.Text.Json.JsonDocument.Parse("""[{"content":"x"}]""").RootElement, Contents.JsonUtf8),
            },
            Ct);

        Assert.Equal("text/plain; charset=utf-8", handler.Requests[0].ContentType);
        Assert.Equal("a 1\nb 2", handler.Requests[0].BodyText);
        Assert.Equal("application/json; charset=utf-8", handler.Requests[1].ContentType);
        JsonAssert.Equivalent("""[{"content":"x"}]""", handler.Requests[1].BodyText);
    }
}

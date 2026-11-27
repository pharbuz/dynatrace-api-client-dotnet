using System.Net;
using System.Text;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Core;

public sealed class ErrorMappingTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Matrix", "T-INF-13")]
    [Trait("Difference", "I-07")]
    public async Task ErrorStatusCarriesStatusPathAndBodyButMessageOmitsBody()
    {
        const string body = """{"error":{"code":404,"message":"Entity not found"}}""";
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Json(body, HttpStatusCode.NotFound));
        using var client = ClientFactory.Environment(handler);

        var exception = await Assert.ThrowsAsync<DynatraceApiException>(
            () => client.Transport.GetJsonAsync(Ct, "api/v2/entities/HOST-1"));

        Assert.Equal(HttpStatusCode.NotFound, exception.StatusCode);
        Assert.Equal("TestOperation", exception.Operation);
        Assert.Equal("GET", exception.Method);
        Assert.Equal("/api/v2/entities/HOST-1", exception.RequestPath);
        Assert.Equal(body, exception.ResponseBody);
        Assert.Equal("application/json", exception.ResponseContentType);
        Assert.Contains("404", exception.Message, StringComparison.Ordinal);
        Assert.Contains("/api/v2/entities/HOST-1", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("Entity not found", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RequestPathExcludesTheQuery()
    {
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Status(HttpStatusCode.BadRequest));
        using var client = ClientFactory.Environment(handler);
        var request = new DynatraceRequest(HttpMethod.Get, "api/v2/metrics", "List")
        {
            Query = new QueryBuilder().Add("metricSelector", "secret-selector"),
        };

        var exception = await Assert.ThrowsAsync<DynatraceApiException>(
            () => client.Transport.SendAsync(request, Ct));

        Assert.Equal("/api/v2/metrics", exception.RequestPath);
        Assert.DoesNotContain("secret-selector", exception.Message, StringComparison.Ordinal);
        Assert.Null(exception.ResponseBody);
    }

    [Fact]
    public async Task LargeBodiesAreTruncatedTo64KiB()
    {
        var body = new string('x', ResponseText.MaximumBytes + 100);
        using var handler = new RecordingHandler().Enqueue(() => new HttpResponseMessage(HttpStatusCode.InternalServerError)
        {
            Content = new StringContent(body, Encoding.UTF8, "text/plain"),
        });
        using var client = ClientFactory.Environment(handler);

        var exception = await Assert.ThrowsAsync<DynatraceApiException>(() => client.Transport.GetJsonAsync(Ct));

        Assert.StartsWith(new string('x', ResponseText.MaximumBytes), exception.ResponseBody, StringComparison.Ordinal);
        Assert.EndsWith("[truncated]", exception.ResponseBody, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("")]
    [InlineData("null")]
    [Trait("Matrix", "T-INF-18")]
    public async Task UnreadableSuccessBodiesAreProtocolErrors(string body)
    {
        using var handler = new RecordingHandler().Enqueue(() => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        });
        using var client = ClientFactory.Environment(handler);

        var exception = await Assert.ThrowsAsync<DynatraceProtocolException>(
            () => client.Transport.SendJsonAsync(TransportTestHelpers.Get(), TestJsonContext.Default.StringPage, Ct));

        Assert.Equal("TestOperation", exception.Operation);
    }

    [Fact]
    public async Task TransportFailuresAreRedactedAndKeepTheCause()
    {
        var cause = new HttpRequestException(HttpRequestError.NameResolutionError, "No such host: abc12345.live.dynatrace.test?token=x");
        using var handler = new RecordingHandler().Enqueue(_ => Task.FromException<HttpResponseMessage>(cause));
        using var client = ClientFactory.Environment(handler);

        var exception = await Assert.ThrowsAsync<HttpRequestException>(() => client.Transport.GetJsonAsync(Ct));

        Assert.IsNotType<DynatraceApiException>(exception);
        Assert.Equal(HttpRequestError.NameResolutionError, exception.HttpRequestError);
        Assert.Equal("The Dynatrace request GET /api/v2/test failed.", exception.Message);
        Assert.Same(cause, exception.InnerException);
    }

    [Fact]
    public async Task CallerCancellationIsReportedAsCancellation()
    {
        using var handler = new RecordingHandler();
        using var client = ClientFactory.Environment(handler);
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.Transport.GetJsonAsync(cancellation.Token));
        Assert.Empty(handler.Requests);
    }
}

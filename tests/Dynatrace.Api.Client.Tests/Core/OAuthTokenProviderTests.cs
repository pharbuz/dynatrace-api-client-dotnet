using System.Net;
using System.Text;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Core;

public sealed class OAuthTokenProviderTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task TokenWithoutExpiryIsNeverRefetched()
    {
        var time = new ManualTimeProvider();
        using var sso = new RecordingHandler().Enqueue(() => ClientFactory.OAuthToken("forever", expiresIn: null));
        using var api = new RecordingHandler().Enqueue(() => Fixture.Json("{}")).Enqueue(() => Fixture.Json("{}"));
        using var client = ClientFactory.OAuthEnvironment(api, sso, ClientFactory.Options(timeProvider: time));

        await client.Transport.GetJsonAsync(Ct);
        time.Advance(TimeSpan.FromDays(365));
        await client.Transport.GetJsonAsync(Ct);

        Assert.Single(sso.Requests);
    }

    [Fact]
    public async Task TokenIsRefreshedShortlyBeforeExpiry()
    {
        var time = new ManualTimeProvider();
        using var sso = new RecordingHandler()
            .Enqueue(() => ClientFactory.OAuthToken("token-1", expiresIn: 300))
            .Enqueue(() => ClientFactory.OAuthToken("token-2", expiresIn: 300));
        using var api = new RecordingHandler()
            .Enqueue(() => Fixture.Json("{}")).Enqueue(() => Fixture.Json("{}")).Enqueue(() => Fixture.Json("{}"));
        using var client = ClientFactory.OAuthEnvironment(api, sso, ClientFactory.Options(timeProvider: time));

        await client.Transport.GetJsonAsync(Ct);
        time.Advance(TimeSpan.FromSeconds(239));
        await client.Transport.GetJsonAsync(Ct);
        time.Advance(TimeSpan.FromSeconds(2));
        await client.Transport.GetJsonAsync(Ct);

        Assert.Equal(["Bearer token-1", "Bearer token-1", "Bearer token-2"], api.Requests.Select(request => request.Header("Authorization")));
    }

    [Fact]
    public async Task ConcurrentCallersShareOneTokenRequest()
    {
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var sso = new RecordingHandler().Enqueue(async _ =>
        {
            await release.Task;
            return ClientFactory.OAuthToken("shared");
        });
        using var api = new RecordingHandler();
        for (var index = 0; index < 10; index++)
        {
            api.Enqueue(() => Fixture.Json("{}"));
        }

        using var client = ClientFactory.OAuthEnvironment(api, sso);

        var calls = Enumerable.Range(0, 10).Select(_ => client.Transport.GetJsonAsync(Ct)).ToArray();
        release.SetResult();
        await Task.WhenAll(calls);

        Assert.Single(sso.Requests);
        Assert.Equal(10, api.Requests.Count);
    }

    [Fact]
    public async Task CancelingOneCallerDoesNotCancelTheSharedTokenRequest()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var sso = new RecordingHandler().Enqueue(async _ =>
        {
            started.SetResult();
            await release.Task;
            return ClientFactory.OAuthToken("shared");
        });
        using var api = new RecordingHandler().Enqueue(() => Fixture.Json("{}"));
        using var client = ClientFactory.OAuthEnvironment(api, sso);
        using var canceled = CancellationTokenSource.CreateLinkedTokenSource(Ct);

        var first = client.Transport.GetJsonAsync(canceled.Token);
        await started.Task.WaitAsync(Ct);
        var second = client.Transport.GetJsonAsync(Ct);
        await canceled.CancelAsync();
        release.SetResult();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => first);
        await second;
        Assert.Single(sso.Requests);
    }

    [Fact]
    [Trait("Matrix", "T-INF-04")]
    public async Task UnauthorizedPostIsReplayedOnceWithIdenticalBody()
    {
        using var sso = new RecordingHandler()
            .Enqueue(() => ClientFactory.OAuthToken("token-1"))
            .Enqueue(() => ClientFactory.OAuthToken("token-2"));
        using var api = new RecordingHandler()
            .Enqueue(() => Fixture.Status(HttpStatusCode.Unauthorized))
            .Enqueue(() => Fixture.Status(HttpStatusCode.NoContent));
        using var client = ClientFactory.OAuthEnvironment(api, sso);
        var request = new DynatraceRequest(HttpMethod.Post, "api/v2/test", "Post")
        {
            Content = Contents.Text("""{"value":1}""", Contents.JsonUtf8),
        };

        await client.Transport.SendAsync(request, Ct);

        Assert.Equal(2, api.Requests.Count);
        Assert.All(api.Requests, captured => Assert.Equal("""{"value":1}""", captured.BodyText));
        Assert.Equal("Bearer token-2", api.Requests[1].Header("Authorization"));
    }

    [Fact]
    public async Task SecondUnauthorizedIsReportedWithoutFurtherReplay()
    {
        using var sso = new RecordingHandler()
            .Enqueue(() => ClientFactory.OAuthToken("token-1"))
            .Enqueue(() => ClientFactory.OAuthToken("token-2"));
        using var api = new RecordingHandler()
            .Enqueue(() => Fixture.Status(HttpStatusCode.Unauthorized))
            .Enqueue(() => Fixture.Status(HttpStatusCode.Unauthorized));
        using var client = ClientFactory.OAuthEnvironment(api, sso);

        var exception = await Assert.ThrowsAsync<DynatraceApiException>(() => client.Transport.GetJsonAsync(Ct));

        Assert.Equal(HttpStatusCode.Unauthorized, exception.StatusCode);
        Assert.Equal(2, api.Requests.Count);
    }

    [Fact]
    public async Task ApiTokenIsNotReplayedOn401()
    {
        using var api = new RecordingHandler().Enqueue(() => Fixture.Status(HttpStatusCode.Unauthorized));
        using var client = ClientFactory.Environment(api);

        await Assert.ThrowsAsync<DynatraceApiException>(() => client.Transport.GetJsonAsync(Ct));

        Assert.Equal($"Api-Token {ClientFactory.ApiToken}", api.SingleRequest.Header("Authorization"));
    }

    [Fact]
    public async Task SsoErrorStatusIsReportedWithBody()
    {
        using var sso = new RecordingHandler().Enqueue(() => Fixture.Json("""{"error":"invalid_client"}""", HttpStatusCode.BadRequest));
        using var api = new RecordingHandler();
        using var client = ClientFactory.OAuthEnvironment(api, sso);

        var exception = await Assert.ThrowsAsync<DynatraceAuthenticationException>(() => client.Transport.GetJsonAsync(Ct));

        Assert.Equal(HttpStatusCode.BadRequest, exception.StatusCode);
        Assert.Contains("invalid_client", exception.ResponseBody, StringComparison.Ordinal);
        Assert.DoesNotContain("client-secret", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("""{"token_type":"Bearer"}""", "OAuth token response does not contain access_token")]
    [InlineData("""[1,2]""", "OAuth token response is not a JSON object")]
    [InlineData("""not json""", "OAuth token response is not a JSON object")]
    [Trait("Matrix", "T-INF-03")]
    public async Task InvalidTokenResponsesAreRejected(string body, string message)
    {
        using var sso = new RecordingHandler().Enqueue(() => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        });
        using var api = new RecordingHandler();
        using var client = ClientFactory.OAuthEnvironment(api, sso);

        var exception = await Assert.ThrowsAsync<DynatraceAuthenticationException>(() => client.Transport.GetJsonAsync(Ct));

        Assert.Equal(message, exception.Message);
    }

    [Fact]
    public async Task FailedTokenRequestIsRetriedByTheNextCall()
    {
        using var sso = new RecordingHandler()
            .Enqueue(() => Fixture.Status(HttpStatusCode.ServiceUnavailable))
            .Enqueue(() => ClientFactory.OAuthToken("token-2"));
        using var api = new RecordingHandler().Enqueue(() => Fixture.Json("{}"));
        using var client = ClientFactory.OAuthEnvironment(api, sso);

        await Assert.ThrowsAsync<DynatraceAuthenticationException>(() => client.Transport.GetJsonAsync(Ct));
        await client.Transport.GetJsonAsync(Ct);

        Assert.Equal("Bearer token-2", api.SingleRequest.Header("Authorization"));
    }
}

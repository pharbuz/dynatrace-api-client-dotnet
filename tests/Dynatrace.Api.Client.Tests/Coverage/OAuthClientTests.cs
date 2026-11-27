using System.Net;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Core.TransportTestHelpers;

namespace Dynatrace.Api.Client.Tests.Coverage;

/// <summary>OAuth token acquisition, reuse, refresh and replay.</summary>
[Trait("Matrix", "T-INF-03..04")]
public sealed class OAuthClientTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task FetchesTokenBeforeFirstRequest()
    {
        var time = new ManualTimeProvider();
        using var sso = new RecordingHandler().Enqueue(() => ClientFactory.OAuthToken(
            "token-1", expiresIn: null, expiresAt: time.GetUtcNow().ToUnixTimeSeconds() + 3600));
        using var api = new RecordingHandler().Enqueue(() => Fixture.Json("{}"));
        using var client = ClientFactory.OAuthEnvironment(api, sso, ClientFactory.Options(timeProvider: time));

        await client.Transport.GetJsonAsync(Ct);

        var tokenRequest = sso.SingleRequest;
        Assert.Equal(ClientFactory.TokenEndpoint, tokenRequest.RequestUri);
        Assert.Equal($"urn:dtaccount:{ClientFactory.AccountId:D}", ParseForm(tokenRequest.BodyText)["resource"]);
        Assert.Equal("Bearer token-1", api.SingleRequest.Header("Authorization"));
    }

    [Fact]
    public async Task FetchesTokenAsFormUrlEncodedRequest()
    {
        using var sso = new RecordingHandler().Enqueue(() => Fixture.Json(
            """{"access_token":"token-1","token_type":"Bearer","expires_in":300,"scope":"account-uac-read account-env-read","resource":"urn:dtaccount:x"}"""));
        using var api = new RecordingHandler().Enqueue(() => Fixture.Json("{}"));
        using var client = ClientFactory.OAuthEnvironment(
            api, sso, credentials: ClientFactory.OAuthCredentials("account-uac-read account-env-read"));

        await client.Transport.GetJsonAsync(Ct);

        var tokenRequest = sso.SingleRequest;
        Assert.Equal(HttpMethod.Post, tokenRequest.Method);
        Assert.Equal("application/x-www-form-urlencoded", tokenRequest.ContentType);
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = "client-id",
                ["client_secret"] = "client-secret",
                ["scope"] = "account-uac-read account-env-read",
                ["resource"] = $"urn:dtaccount:{ClientFactory.AccountId:D}",
            },
            ParseForm(tokenRequest.BodyText));
    }

    [Fact]
    public async Task ReusesTokenWithExpiresIn()
    {
        using var sso = new RecordingHandler().Enqueue(() => ClientFactory.OAuthToken("dynatrace-access-token", expiresIn: 300));
        using var api = new RecordingHandler().Enqueue(() => Fixture.Json("{}")).Enqueue(() => Fixture.Json("{}"));
        using var client = ClientFactory.OAuthEnvironment(api, sso);

        await client.Transport.GetJsonAsync(Ct);
        await client.Transport.GetJsonAsync(Ct);

        Assert.Single(sso.Requests);
        Assert.All(api.Requests, request => Assert.Equal("Bearer dynatrace-access-token", request.Header("Authorization")));
    }

    [Fact]
    public async Task RejectsUnsupportedTokenType()
    {
        using var sso = new RecordingHandler().Enqueue(() => ClientFactory.OAuthToken("token-1", tokenType: "MAC"));
        using var api = new RecordingHandler();
        using var client = ClientFactory.OAuthEnvironment(api, sso);

        var exception = await Assert.ThrowsAsync<DynatraceAuthenticationException>(() => client.Transport.GetJsonAsync(Ct));

        Assert.Equal("OAuth token response contains unsupported token_type", exception.Message);
        Assert.Empty(api.Requests);
    }

    [Fact]
    public async Task RefetchesTokenAfter401()
    {
        using var sso = new RecordingHandler()
            .Enqueue(() => ClientFactory.OAuthToken("token-1", expiresIn: 3600))
            .Enqueue(() => ClientFactory.OAuthToken("token-2", expiresIn: 3600));
        using var api = new RecordingHandler()
            .Enqueue(() => Fixture.Status(HttpStatusCode.Unauthorized))
            .Enqueue(() => Fixture.Json("{}"));
        using var client = ClientFactory.OAuthEnvironment(api, sso);

        await client.Transport.GetJsonAsync(Ct);

        Assert.Equal(2, sso.Requests.Count);
        Assert.Equal(["Bearer token-1", "Bearer token-2"], api.Requests.Select(request => request.Header("Authorization")));
    }

    [Fact]
    public async Task RefetchesExpiredTokenBeforeRequest()
    {
        using var sso = new RecordingHandler()
            .Enqueue(() => ClientFactory.OAuthToken("token-1", expiresIn: -1))
            .Enqueue(() => ClientFactory.OAuthToken("token-2", expiresIn: 3600));
        using var api = new RecordingHandler().Enqueue(() => Fixture.Json("{}")).Enqueue(() => Fixture.Json("{}"));
        using var client = ClientFactory.OAuthEnvironment(api, sso);

        await client.Transport.GetJsonAsync(Ct);
        await client.Transport.GetJsonAsync(Ct);

        Assert.Equal(2, sso.Requests.Count);
        Assert.Equal(["Bearer token-1", "Bearer token-2"], api.Requests.Select(request => request.Header("Authorization")));
    }
}

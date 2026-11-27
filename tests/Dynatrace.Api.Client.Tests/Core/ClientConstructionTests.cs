using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Core;

public sealed class ClientConstructionTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    [Trait("Matrix", "T-INF-05")]
    public void EnvironmentClientRequiresAnEnvironmentEndpoint()
    {
        using var handler = new RecordingHandler();
        using var http = ClientFactory.CreateHttpClient(handler);
        var token = new ApiTokenCredential("t");

        Assert.Throws<ArgumentException>(() => new DynatraceEnvironmentClient(http, new DynatraceClientOptions(), token));
        Assert.Throws<ArgumentException>(() => new DynatraceEnvironmentClient(
            http, new DynatraceClientOptions { Endpoint = new Uri("https://api.dynatrace.com/") }, token));
        Assert.Throws<ArgumentException>(() => new DynatraceEnvironmentClient(
            http, new DynatraceClientOptions { Endpoint = new Uri("http://tenant.example.com/") }, token));
        Assert.Throws<ArgumentNullException>(() => new DynatraceEnvironmentClient(http, ClientFactory.Options(), (ApiTokenCredential)null!));
    }

    [Fact]
    public void EnvironmentEndpointIsNormalized()
    {
        using var handler = new RecordingHandler();
        using var client = ClientFactory.Environment(
            handler, ClientFactory.Options(endpoint: new Uri("https://managed.example.com/e/env-1")));

        Assert.Equal(new Uri("https://managed.example.com/e/env-1/"), client.Endpoint);
    }

    [Fact]
    [Trait("Difference", "I-03")]
    public void AccountClientDefaultsToAccountManagementAndBindsTheAccount()
    {
        using var api = new RecordingHandler();
        using var sso = new RecordingHandler();
        using var client = new DynatraceAccountClient(
            ClientFactory.CreateHttpClient(api), ClientFactory.CreateHttpClient(sso), ClientFactory.OAuthCredentials());

        Assert.Equal(new Uri("https://api.dynatrace.com/"), client.Endpoint);
        Assert.Equal(ClientFactory.AccountId, client.AccountId);
    }

    [Fact]
    [Trait("Matrix", "T-INF-06")]
    [Trait("Difference", "I-01")]
    public void TokenOnlyFamiliesAreUnavailableWithOAuth()
    {
        using var api = new RecordingHandler();
        using var sso = new RecordingHandler();
        using var oauth = ClientFactory.OAuthEnvironment(api, sso);
        using var token = ClientFactory.Environment(api);

        var exception = Assert.Throws<InvalidOperationException>(() => oauth.EnsureAvailableWithCredentials("EnvironmentV1"));

        Assert.Equal("'EnvironmentV1' is not available with OAuth credentials. Use ApiTokenCredential instead.", exception.Message);
        token.EnsureAvailableWithCredentials("EnvironmentV1");
    }

    [Fact]
    [Trait("Matrix", "T-INF-07")]
    public async Task DisposeCancelsInFlightCallsAndRejectsNewOnes()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var handler = new RecordingHandler().Enqueue(async (_, cancellationToken) =>
        {
            started.SetResult();
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return Fixture.Json("{}");
        });
        var client = ClientFactory.Environment(handler);

        var call = client.Transport.GetJsonAsync(Ct);
        await started.Task.WaitAsync(Ct);
        client.Dispose();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call);
        await Assert.ThrowsAsync<ObjectDisposedException>(() => client.Transport.GetJsonAsync(Ct));
        client.Dispose();
    }

    [Fact]
    public async Task DisposeLeavesACallerOwnedHttpClientUsable()
    {
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Json("{}"));
        using var http = ClientFactory.CreateHttpClient(handler);
        var client = new DynatraceEnvironmentClient(http, ClientFactory.Options(), new ApiTokenCredential("t"));

        client.Dispose();

        using var response = await http.GetAsync(ClientFactory.EnvironmentEndpoint, Ct);
        Assert.True(response.IsSuccessStatusCode);
    }

    [Fact]
    public void CreateBuildsOwningClients()
    {
        using var environment = DynatraceEnvironmentClient.Create(
            new DynatraceClientOptions { Endpoint = ClientFactory.EnvironmentEndpoint }, new ApiTokenCredential("t"));
        using var oauthEnvironment = DynatraceEnvironmentClient.Create(
            new DynatraceClientOptions { Endpoint = ClientFactory.EnvironmentEndpoint }, ClientFactory.OAuthCredentials());
        using var account = DynatraceAccountClient.Create(ClientFactory.OAuthCredentials());

        Assert.Equal(ClientFactory.EnvironmentEndpoint, environment.Endpoint);
        Assert.Equal(ClientFactory.AccountEndpoint, account.Endpoint);
        Assert.Throws<ArgumentException>(() => DynatraceEnvironmentClient.Create(new DynatraceClientOptions(), new ApiTokenCredential("t")));
    }

    [Fact]
    [Trait("Matrix", "T-INF-08")]
    [Trait("Difference", "I-12")]
    public void OwnedHandlerUsesTheDefaultSettings()
    {
        var proxy = new System.Net.WebProxy("http://proxy.example.com:8080");
        using var handler = DynatraceHttpClient.CreateHandler(new DynatraceClientOptions { Proxy = proxy });
        using var noRedirects = DynatraceHttpClient.CreateHandler(new DynatraceClientOptions { FollowRedirects = false });

        Assert.Equal(TimeSpan.FromMinutes(2), handler.PooledConnectionLifetime);
        Assert.False(handler.UseCookies);
        Assert.True(handler.AllowAutoRedirect);
        Assert.Same(proxy, handler.Proxy);
        Assert.False(noRedirects.AllowAutoRedirect);
    }
}

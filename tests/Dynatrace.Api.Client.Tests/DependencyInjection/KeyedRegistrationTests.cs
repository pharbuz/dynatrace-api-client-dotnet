using Dynatrace.Api.Client.DependencyInjection;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Dynatrace.Api.Client.Tests.DependencyInjection;

/// <summary>DI-02: account, platform and keyed registrations.</summary>
public sealed class KeyedRegistrationTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task KeyedEnvironmentClientsHitTheirOwnEndpointsThroughTheirOwnHttpClients()
    {
        var stubA = new StubHandler(_ => Fixture.Json("""{"active": {"value": "a"}}"""));
        var stubB = new StubHandler(_ => Fixture.Json("""{"active": {"value": "b"}}"""));
        var services = new ServiceCollection();
        services.AddDynatraceEnvironmentClient("tenant-a", _ => new DynatraceClientOptions { Endpoint = new Uri("https://a.live.dynatrace.test/") }, _ => new ApiTokenCredential("token-a"))
            .AddHttpMessageHandler(() => stubA);
        services.AddDynatraceEnvironmentClient("tenant-b", _ => new DynatraceClientOptions { Endpoint = new Uri("https://b.live.dynatrace.test/") }, _ => new ApiTokenCredential("token-b"))
            .AddHttpMessageHandler(() => stubB);
        using var provider = services.BuildServiceProvider();

        var a = provider.GetRequiredKeyedService<DynatraceEnvironmentClient>("tenant-a");
        var b = provider.GetRequiredKeyedService<DynatraceEnvironmentClient>("tenant-b");
        Assert.Equal("a", (await a.EnvironmentV2.TenantTokens.StartRotationAsync(Ct)).Active!.Value);
        Assert.Equal("b", (await b.EnvironmentV2.TenantTokens.StartRotationAsync(Ct)).Active!.Value);

        Assert.NotSame(a, b);
        Assert.Equal("a.live.dynatrace.test", Assert.Single(stubA.Requests).RequestUri!.Host);
        Assert.Equal("Api-Token token-b", Assert.Single(stubB.Requests).Headers.Authorization!.ToString());
        Assert.Null(provider.GetService<DynatraceEnvironmentClient>());
    }

    [Fact]
    public async Task AccountClientUsesItsSsoHttpClientForTokens()
    {
        var api = new StubHandler(_ => Fixture.Json("""[{"timezone": "UTC", "name": "UTC"}]"""));
        var sso = new StubHandler(_ => ClientFactory.OAuthToken("account-token"));
        var services = new ServiceCollection();
        services.AddDynatraceAccountClient(_ => ClientFactory.OAuthCredentials()).AddHttpMessageHandler(() => api);
        services.AddHttpClient(DynatraceHttpClientNames.Sso(DynatraceHttpClientNames.Account)).AddHttpMessageHandler(() => sso);
        using var provider = services.BuildServiceProvider();

        var client = provider.GetRequiredService<DynatraceAccountClient>();
        await client.ReferenceData.ListTimeZonesAsync(Ct);

        Assert.Equal(new Uri("https://api.dynatrace.com/"), client.Endpoint);
        Assert.Equal(ClientFactory.TokenEndpoint, Assert.Single(sso.Requests).RequestUri);
        Assert.Equal("Bearer account-token", Assert.Single(api.Requests).Headers.Authorization!.ToString());
    }

    [Fact]
    public async Task PlatformAndOAuthEnvironmentClients()
    {
        var api = new StubHandler(_ => Fixture.Json("""{"skills": ["nl2dql"]}"""));
        var sso = new StubHandler(_ => ClientFactory.OAuthToken("platform-token"));
        var services = new ServiceCollection();
        services.AddDynatracePlatformClient(_ => new DynatraceClientOptions { Endpoint = ClientFactory.PlatformEndpoint }, _ => ClientFactory.OAuthCredentials())
            .AddHttpMessageHandler(() => api);
        services.AddHttpClient(DynatraceHttpClientNames.Sso(DynatraceHttpClientNames.Platform)).AddHttpMessageHandler(() => sso);
        services.AddDynatraceEnvironmentClient(_ => new DynatraceClientOptions { Endpoint = ClientFactory.EnvironmentEndpoint }, _ => ClientFactory.OAuthCredentials());
        using var provider = services.BuildServiceProvider();

        var skills = await provider.GetRequiredService<DynatracePlatformClient>().DavisCopilot.ListSkillsAsync(Ct);
        var environment = provider.GetRequiredService<DynatraceEnvironmentClient>();

        Assert.Equal(["nl2dql"], skills.Skills);
        Assert.Single(sso.Requests);
        Assert.Throws<InvalidOperationException>(() => environment.ConfigurationV1);
        Assert.NotNull(environment.EnvironmentV2);
    }
}

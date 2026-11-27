using Dynatrace.Api.Client.DependencyInjection;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Dynatrace.Api.Client.Tests.DependencyInjection;

/// <summary>DI-01: environment-client registration.</summary>
public sealed class RegistrationTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static DynatraceClientOptions Options(Uri? endpoint = null) => new() { Endpoint = endpoint ?? ClientFactory.EnvironmentEndpoint };

    [Fact]
    public void ResolvingTwiceReturnsTheSameInstance()
    {
        var services = new ServiceCollection();
        services.AddDynatraceEnvironmentClient(_ => Options(), _ => new ApiTokenCredential(ClientFactory.ApiToken));
        using var provider = services.BuildServiceProvider();

        var first = provider.GetRequiredService<DynatraceEnvironmentClient>();

        Assert.Same(first, provider.GetRequiredService<DynatraceEnvironmentClient>());
        Assert.Equal(ClientFactory.EnvironmentEndpoint, first.Endpoint);
    }

    [Fact]
    public void DisposingTheProviderDisposesTheClientOnce()
    {
        var services = new ServiceCollection();
        services.AddDynatraceEnvironmentClient(_ => Options(), _ => new ApiTokenCredential(ClientFactory.ApiToken));
        var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<DynatraceEnvironmentClient>();

        provider.Dispose();
        client.Dispose();

        Assert.Throws<ObjectDisposedException>(() => client.EnvironmentV2);
    }

    [Fact]
    public async Task UserHandlersAddedThroughTheBuilderAreInvoked()
    {
        var stub = new StubHandler(_ => Fixture.Json("""{"active": {"value": "a"}, "old": {"value": "b"}}"""));
        var services = new ServiceCollection();
        services.AddDynatraceEnvironmentClient(_ => Options(), _ => new ApiTokenCredential(ClientFactory.ApiToken))
            .AddHttpMessageHandler(() => stub);
        using var provider = services.BuildServiceProvider();

        var config = await provider.GetRequiredService<DynatraceEnvironmentClient>().EnvironmentV2.TenantTokens.StartRotationAsync(Ct);

        Assert.Equal("a", config.Active!.Value);
        var request = Assert.Single(stub.Requests);
        Assert.Equal("https://abc12345.live.dynatrace.test/api/v2/tenantTokenRotation/start", request.RequestUri!.ToString());
        Assert.Equal($"Api-Token {ClientFactory.ApiToken}", request.Headers.Authorization!.ToString());
    }

    [Fact]
    public async Task TheContainerLoggerFactoryIsUsedWhenTheOptionsNameNone()
    {
        var loggerFactory = new RecordingLoggerFactory();
        var stub = new StubHandler(_ => Fixture.Json("""{"active": {"value": "a"}}"""));
        var services = new ServiceCollection();
        services.AddSingleton<ILoggerFactory>(loggerFactory);
        services.AddDynatraceEnvironmentClient(_ => Options(), _ => new ApiTokenCredential(ClientFactory.ApiToken)).AddHttpMessageHandler(() => stub);
        using var provider = services.BuildServiceProvider();

        await provider.GetRequiredService<DynatraceEnvironmentClient>().EnvironmentV2.TenantTokens.StartRotationAsync(Ct);

        Assert.Contains("Dynatrace.Api.Client", loggerFactory.Categories);
    }

    [Fact]
    public void TheFirstRegistrationWins()
    {
        var services = new ServiceCollection();
        services.AddDynatraceEnvironmentClient(_ => Options(), _ => new ApiTokenCredential(ClientFactory.ApiToken));
        services.AddDynatraceEnvironmentClient(_ => Options(new Uri("https://other.live.dynatrace.test/")), _ => new ApiTokenCredential(ClientFactory.ApiToken));
        using var provider = services.BuildServiceProvider();

        Assert.Single(services, d => d.ServiceType == typeof(DynatraceEnvironmentClient));
        Assert.Equal(ClientFactory.EnvironmentEndpoint, provider.GetRequiredService<DynatraceEnvironmentClient>().Endpoint);
    }

    [Fact]
    public void HttpClientsHaveNoTimeoutOfTheirOwn()
    {
        var services = new ServiceCollection();
        services.AddDynatraceEnvironmentClient(_ => Options(), _ => new ApiTokenCredential(ClientFactory.ApiToken));
        using var provider = services.BuildServiceProvider();

        using var http = provider.GetRequiredService<IHttpClientFactory>().CreateClient(DynatraceHttpClientNames.Environment);

        Assert.Equal(Timeout.InfiniteTimeSpan, http.Timeout);
    }

    private sealed class RecordingLoggerFactory : ILoggerFactory
    {
        public List<string> Categories { get; } = [];

        public void AddProvider(ILoggerProvider provider)
        {
        }

        public ILogger CreateLogger(string categoryName)
        {
            lock (Categories)
            {
                Categories.Add(categoryName);
            }

            return NullLogger.Instance;
        }

        public void Dispose()
        {
        }
    }
}

using System.Net;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Dynatrace.Api.Client.Tests.DependencyInjection;

/// <summary>DI-03: the README resilience sample, with a custom handler standing in for a resilience package.</summary>
public sealed class ResilienceSampleTests
{
    [Fact]
    public async Task ARetryingHandlerOnTheBuilderReplacesTheLibraryRetries()
    {
        var attempts = 0;
        var stub = new StubHandler(_ => ++attempts == 1 ? new HttpResponseMessage(HttpStatusCode.ServiceUnavailable) : Fixture.Json("""{"active": {"value": "a"}}"""));
        var services = new ServiceCollection();

        // README sample: keep the library's own retries off (MaxRetries = 0) when the HTTP pipeline retries.
        services.AddDynatraceEnvironmentClient(
                _ => new DynatraceClientOptions
                {
                    Endpoint = ClientFactory.EnvironmentEndpoint,
                    Retry = new DynatraceRetryOptions { MaxRetries = 0 },
                },
                _ => new ApiTokenCredential(ClientFactory.ApiToken))
            .AddHttpMessageHandler(() => new RetryOnceHandler())
            .AddHttpMessageHandler(() => stub);
        using var provider = services.BuildServiceProvider();

        var config = await provider.GetRequiredService<DynatraceEnvironmentClient>().EnvironmentV2.TenantTokens.StartRotationAsync(TestContext.Current.CancellationToken);

        Assert.Equal("a", config.Active!.Value);
        Assert.Equal(2, attempts);
    }

    /// <summary>A minimal stand-in for <c>AddStandardResilienceHandler()</c>.</summary>
    private sealed class RetryOnceHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = await base.SendAsync(request, cancellationToken);
            if ((int)response.StatusCode < 500)
            {
                return response;
            }

            response.Dispose();
            return await base.SendAsync(request, cancellationToken);
        }
    }
}

using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Core;

/// <summary>One client instance is safe to share between concurrent callers.</summary>
public sealed class ConcurrencyTests
{
    private const int CallCount = 100;
    private const string HostId = "HOST-82F576674F19AC16";
    private const string MetricId = "builtin:host.cpu.idle";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task HundredConcurrentMixedCallsShareOneTokenAndGetTheirOwnResults()
    {
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var sso = new RecordingHandler().Enqueue(async _ =>
        {
            await release.Task;
            return ClientFactory.OAuthToken("shared", expiresIn: 3600);
        });
        using var api = new RecordingHandler()
            .Route(HttpMethod.Get, $"/api/v2/entities/{HostId}", () => Fixture.Load("GET_api_v2_entities_HOST-82F576674F19AC16_eeb2d99e8563a18.json"))
            .Route(HttpMethod.Get, $"/api/v2/metrics/{MetricId}", () => Fixture.Load("GET_api_v2_metrics_builtin_host_cpu_idle.json"))
            .Route(HttpMethod.Get, "/api/v2/networkZones/default", () => Fixture.Load("GET_api_v2_networkZones_default.json"))
            .Route(HttpMethod.Post, "/api/v2/tenantTokenRotation/start", () => Fixture.Load("POST_api_v2_tenantTokenRotation_start.json"));
        using var client = ClientFactory.OAuthEnvironment(api, sso);
        var v2 = client.EnvironmentV2;

        var calls = Enumerable.Range(0, CallCount).Select(index => (index % 4) switch
        {
            0 => Run(async () => (await v2.Entities.GetAsync(HostId, cancellationToken: Ct)).EntityId),
            1 => Run(async () => (await v2.Metrics.GetAsync(MetricId, Ct)).MetricId),
            2 => Run(async () => (await v2.NetworkZones.GetAsync("default", Ct)).Id),
            _ => Run(async () => (await v2.TenantTokens.StartRotationAsync(Ct)).Active?.Value),
        }).ToArray();
        release.SetResult();
        var results = await Task.WhenAll(calls);

        string?[] expected = [HostId, MetricId, "default", "hRCnr6Yd3BFrtxaF"];
        Assert.Equal(Enumerable.Range(0, CallCount).Select(index => expected[index % 4]), results);
        Assert.Single(sso.Requests);
        Assert.Equal(CallCount, api.Requests.Count);
        Assert.All(api.Requests, request => Assert.Equal("Bearer shared", request.Header("Authorization")));
    }

    [Fact]
    public async Task ConcurrentEnumerationsKeepTheirOwnCursors()
    {
        const int Enumerations = 10;
        using var api = new RecordingHandler();
        for (var index = 0; index < Enumerations * 2; index++)
        {
            api.Enqueue(async request =>
            {
                await Task.Yield();
                var query = QueryString.Parse(request.RequestUri!.Query.TrimStart('?')).ToDictionary(StringComparer.Ordinal);
                return query.TryGetValue("nextPageKey", out var cursor)
                    ? Fixture.Json($$"""{"entities": [{"entityId": "{{cursor}}-2", "displayName": "e"}]}""")
                    : Fixture.Json($$"""{"entities": [{"entityId": "{{query["entitySelector"]}}-1", "displayName": "e"}], "nextPageKey": "{{query["entitySelector"]}}"}""");
            });
        }

        using var client = ClientFactory.Environment(api);

        var lists = await Task.WhenAll(Enumerable.Range(0, Enumerations).Select(index =>
            client.EnvironmentV2.Entities.ListAsync($"S{index}", cancellationToken: Ct).Select(entity => entity.EntityId).ToListAsync(Ct).AsTask()));

        Assert.Equal(Enumerable.Range(0, Enumerations).Select(index => new[] { $"S{index}-1", $"S{index}-2" }), lists.Select(list => list.ToArray()));
        Assert.Equal(Enumerations * 2, api.Requests.Count);
    }

    [Fact]
    public async Task ConcurrentCallsDoNotShareRequestState()
    {
        using var api = new RecordingHandler();
        for (var index = 0; index < CallCount; index++)
        {
            api.Enqueue(request => Task.FromResult(Fixture.Json($"\"{request.RequestUri!.AbsolutePath}\"")));
        }

        using var client = ClientFactory.Environment(api);

        var paths = await Task.WhenAll(Enumerable.Range(0, CallCount).Select(index =>
            client.Transport.GetJsonAsync(Ct, $"api/v2/item-{index}")));

        Assert.Equal(Enumerable.Range(0, CallCount).Select(index => $"/api/v2/item-{index}"), paths.Select(path => path.GetString()));
        Assert.All(api.Requests, request => Assert.Equal($"Api-Token {ClientFactory.ApiToken}", request.Header("Authorization")));
    }

    private static Task<string?> Run(Func<Task<string?>> call) => Task.Run(call);
}

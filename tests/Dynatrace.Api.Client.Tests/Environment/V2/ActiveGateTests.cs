using System.Net;
using Dynatrace.Api.Client.Environment.V2;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Infrastructure.EnvironmentTestHarness;

namespace Dynatrace.Api.Client.Tests.Environment.V2;

/// <summary>
/// ActiveGate auto-update configuration and jobs, and ActiveGate and OneAgent remote configuration (ENV2-02..05).
/// </summary>
public sealed class ActiveGateTests
{
    private const string JobId = "7974003406714390819";

    [Fact]
    public void ReachableWithTokenAndOAuth()
    {
        using var harness = new EnvironmentTestHarness();
        using var api = new RecordingHandler();
        using var sso = new RecordingHandler();
        using var oauth = ClientFactory.OAuthEnvironment(api, sso);

        Assert.NotNull(harness.V2.ActiveGates);
        Assert.NotNull(oauth.EnvironmentV2.Metrics);
        Assert.Same(harness.V2, harness.Client.EnvironmentV2);
    }

    [Fact]
    [Trait("Matrix", "T-E2-01")]
    public async Task ListSendsTheQueryNames()
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"activeGates": [{"id": "1", "hostname": "ag"}]}""");

        var gates = await harness.V2.ActiveGates.ListAsync(
            new ActiveGatesQuery
            {
                Hostname = "ag",
                OsType = OsTypeValues.Linux,
                ActiveGateType = ActivegateTypeValues.Environment,
                Online = true,
                EnabledModules = ["SYNTHETIC", "KUBERNETES"],
                DisabledModules = ["AWS"],
            },
            Ct).ToListAsync(Ct);

        Assert.Equal("1", Assert.Single(gates).Id);
        Assert.Equal("/api/v2/activeGates", harness.Request.Path);
        Assert.Equal(
            ["hostname=ag", "osType=LINUX", "ActivegateType=ENVIRONMENT", "online=true", "enabledModule=SYNTHETIC", "enabledModule=KUBERNETES", "disabledModule=AWS"],
            harness.Request.Query.Select(p => $"{p.Key}={p.Value}"));
    }

    [Fact]
    [Trait("Matrix", "T-E2-02")]
    public async Task Get()
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"id": "1513404008", "networkAddresses": ["10.0.0.1"]}""");

        var gate = await harness.V2.ActiveGates.GetAsync("1513404008", Ct);

        Assert.Equal(["10.0.0.1"], gate.NetworkAddresses);
        Assert.Equal("/api/v2/activeGates/1513404008", harness.Request.Path);
    }

    [Fact]
    [Trait("Matrix", "T-E2-03")]
    public async Task GetGlobalAutoUpdate()
    {
        using var harness = new EnvironmentTestHarness().Route(HttpMethod.Get, "/api/v2/activeGates/autoUpdate", "GET_api_v2_activeGates_autoUpdate.json");

        var config = await harness.V2.ActiveGateAutoUpdateConfiguration.GetGlobalAsync(Ct);

        Assert.Equal("DISABLED", config.GlobalSetting);
        Assert.Equal("1.217.96.20210507-181038", config.Metadata!.ClusterVersion);
        Assert.Equal(1, config.Metadata.ConfigurationVersions![0]);
    }

    [Fact]
    [Trait("Matrix", "T-E2-06")]
    public async Task GetAutoUpdate()
    {
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Get, "/api/v2/activeGates/1513404008/autoUpdate", "GET_api_v2_activeGates_1513404008_autoUpdate.json");

        var config = await harness.V2.ActiveGateAutoUpdateConfiguration.GetAsync("1513404008", Ct);

        Assert.Equal("ENABLED", config.Setting);
        Assert.Equal("ENABLED", config.EffectiveSetting);
    }

    [Fact]
    [Trait("Matrix", "T-E2-04..08")]
    public async Task AutoUpdateWritesSendTheBodies()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond(HttpStatusCode.NoContent).Respond(HttpStatusCode.NoContent).Respond(HttpStatusCode.NoContent).Respond(HttpStatusCode.NoContent);
        var client = harness.V2.ActiveGateAutoUpdateConfiguration;

        await client.UpdateGlobalAsync("ENABLED", Ct);
        await client.ValidateGlobalAsync("ENABLED", Ct);
        await client.UpdateAsync("1", "INHERITED", Ct);
        await client.ValidateAsync("1", "INHERITED", Ct);

        var requests = harness.Api.Requests;
        Assert.Equal(
            [
                (HttpMethod.Put, "/api/v2/activeGates/autoUpdate", """{"globalSetting":"ENABLED"}"""),
                (HttpMethod.Post, "/api/v2/activeGates/autoUpdate/validator", """{"globalSetting":"ENABLED"}"""),
                (HttpMethod.Put, "/api/v2/activeGates/1/autoUpdate", """{"setting":"INHERITED"}"""),
                (HttpMethod.Post, "/api/v2/activeGates/1/autoUpdate/validator", """{"setting":"INHERITED"}"""),
            ],
            requests.Select(r => (r.Method, r.Path, r.BodyText)));
    }

    [Fact]
    [Trait("Matrix", "T-E2-09")]
    public async Task UpdateJobsList()
    {
        using var harness = new EnvironmentTestHarness().Route(HttpMethod.Get, "/api/v2/activeGates/updateJobs", "GET_api_v2_activeGates_updateJobs_5b76ac60bd217e9.json");

        var lists = await harness.V2.ActiveGateAutoUpdateJobs.ListAsync(cancellationToken: Ct).ToListAsync(Ct);

        AssertFirstJob(lists[0], expectedJobs: 3);
    }

    [Fact]
    [Trait("Matrix", "T-E2-10")]
    public async Task UpdateJobsForActiveGate()
    {
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Get, "/api/v2/activeGates/-1556499193/updateJobs", "GET_api_v2_activeGates_-1556499193_updateJobs_5b76ac60bd217e9.json");

        var list = await harness.V2.ActiveGateAutoUpdateJobs.GetForActiveGateAsync(
            "-1556499193", new UpdateJobsQuery { From = new DynatraceTime("now-1d"), UpdateType = UpdateTypeValues.ActiveGate }, Ct);

        AssertFirstJob(list, expectedJobs: null);
        Assert.Equal(["now-1d"], harness.Request.QueryValues("from"));
        Assert.Equal(["ACTIVE_GATE"], harness.Request.QueryValues("updateType"));
    }

    [Fact]
    [Trait("Matrix", "T-E2-11..14")]
    public async Task UpdateJobWrites()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond("""{"jobId": "j1", "targetVersion": "1.2"}""")
            .Respond(HttpStatusCode.NoContent)
            .Respond("""{"jobId": "j1", "targetVersion": "1.2"}""")
            .Respond(HttpStatusCode.NoContent);
        var client = harness.V2.ActiveGateAutoUpdateJobs;

        Assert.Equal("j1", (await client.CreateAsync("ag", "1.2", Ct)).JobId);
        await client.ValidateAsync("ag", "1.2", Ct);
        Assert.Equal("1.2", (await client.GetJobAsync("ag", "j1", Ct)).TargetVersion);
        await client.DeleteJobAsync("ag", "j1", Ct);

        var requests = harness.Api.Requests;
        Assert.Equal(
            [
                (HttpMethod.Post, "/api/v2/activeGates/ag/updateJobs"),
                (HttpMethod.Post, "/api/v2/activeGates/ag/updateJobs/validator"),
                (HttpMethod.Get, "/api/v2/activeGates/ag/updateJobs/j1"),
                (HttpMethod.Delete, "/api/v2/activeGates/ag/updateJobs/j1"),
            ],
            requests.Select(r => (r.Method, r.Path)));
        Assert.Equal("""{"targetVersion":"1.2"}""", requests[0].BodyText);
    }

    [Theory]
    [Trait("Matrix", "T-E2-15, T-E2-20, T-E2-21, T-E2-26")]
    [InlineData("activeGates", "ACTIVE_GATE")]
    [InlineData("oneagents", "ONE_AGENT")]
    public async Task RemoteConfigurationListAndGet(string target, string entityType)
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, $"/api/v2/{target}/remoteConfigurationManagement", $"GET_api_v2_{target}_remoteConfigurationManagement_2e5fcbd2c8d0e63.json")
            .Route(HttpMethod.Get, $"/api/v2/{target}/remoteConfigurationManagement/{JobId}", $"GET_api_v2_{target}_remoteConfigurationManagement_{JobId}.json");
        var client = Client(harness, target);

        var first = await client.ListAsync(cancellationToken: Ct).FirstAsync(Ct);
        var job = await client.GetAsync(JobId, Ct);

        Assert.NotNull(first.Id);
        Assert.Equal(entityType, first.EntityType);
        Assert.Equal(JobId, job.Id);
        Assert.Equal(entityType, job.EntityType);
        var operation = Assert.Single(job.Operations);
        Assert.Equal((AttributeTypeValues.NetworkZone, OperationTypeValues.Set, "test-zone"), (operation.Attribute, operation.Operation, operation.Value));
    }

    [Theory]
    [Trait("Matrix", "T-E2-16, T-E2-18, T-E2-19, T-E2-22, T-E2-24, T-E2-25")]
    [InlineData("activeGates")]
    [InlineData("oneagents")]
    public async Task RemoteConfigurationWrites(string target)
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Post, $"/api/v2/{target}/remoteConfigurationManagement", $"POST_api_v2_{target}_remoteConfigurationManagement_4cfaf0a9b26d2dd.json")
            .Route(HttpMethod.Post, $"/api/v2/{target}/remoteConfigurationManagement/preview", $"GET_api_v2_{target}_remoteConfigurationManagement_preview_4cfaf0a9b26d2dd.json")
            .Route(HttpMethod.Post, $"/api/v2/{target}/remoteConfigurationManagement/validator", $"POST_api_v2_{target}_remoteConfigurationManagement_validator_4cfaf0a9b26d2dd.json");
        var client = Client(harness, target);
        RemoteConfigurationManagementOperation[] operations =
            [new() { Attribute = AttributeTypeValues.NetworkZone, Operation = OperationTypeValues.Set, Value = "test-zone" }];

        var job = await client.CreateAsync(["0x2b7c0b02"], operations, Ct);
        var preview = await client.PreviewAsync(["0x2b7c0b02"], operations, Ct).FirstAsync(Ct);
        await client.ValidateAsync(["0x2b7c0b02"], operations, Ct);

        Assert.Equal("test-zone", Assert.Single(job.Operations).Value);
        Assert.Equal((AttributeTypeValues.NetworkZone, OperationTypeValues.Set, "test-zone"), (preview.Attribute, preview.Operation, preview.Value));
        Assert.NotNull(preview.TargetEntitiesCount);
        foreach (var request in harness.Api.Requests)
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            JsonAssert.Equivalent(
                """{"entities": ["0x2b7c0b02"], "operations": [{"attribute": "networkZone", "operation": "set", "value": "test-zone"}]}""",
                request.BodyText);
        }
    }

    [Fact]
    [Trait("Matrix", "T-E2-17, T-E2-19")]
    public async Task RemoteConfigurationEmptyBodiesReadAsNull()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.OK).Respond(HttpStatusCode.NoContent);

        Assert.Null(await harness.V2.ActiveGatesRemoteConfiguration.GetCurrentAsync(Ct));
        Assert.Null(await harness.V2.ActiveGatesRemoteConfiguration.ValidateAsync(["e"], [], Ct));
    }

    [Fact]
    [Trait("Matrix", "T-E2-17, T-E2-23")]
    public async Task RemoteConfigurationCurrent()
    {
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Get, "/api/v2/oneagents/remoteConfigurationManagement/current", "GET_api_v2_oneagents_remoteConfigurationManagement_current.json");

        var current = await harness.V2.OneAgentsRemoteConfiguration.GetCurrentAsync(Ct);

        Assert.NotNull(current?.Id);
        Assert.True(current.ProcessedEntitiesCount <= current.TotalEntitiesCount);
    }

    private static RemoteConfigurationClient Client(EnvironmentTestHarness harness, string target)
        => target == "activeGates" ? harness.V2.ActiveGatesRemoteConfiguration : harness.V2.OneAgentsRemoteConfiguration;

    private static void AssertFirstJob(UpdateJobList list, int? expectedJobs)
    {
        Assert.Equal("-1556499193", list.AgId);
        if (expectedJobs is { } count)
        {
            Assert.Equal(count, list.UpdateJobs.Count);
        }

        var job = list.UpdateJobs[0];
        Assert.Equal("-4754066816153208332", job.JobId);
        Assert.Equal("SUCCEED", job.JobState);
        Assert.Equal("MANUAL_INSTALLATION", job.UpdateMethod);
        Assert.Equal("ACTIVE_GATE", job.UpdateType);
        Assert.False(job.Cancelable);
        Assert.Equal("1.217.89.20210506-182520", job.StartVersion);
        Assert.Equal("1.217.96.20210507-181038", job.TargetVersion);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1620419177047), job.Timestamp);
        Assert.Equal("ENVIRONMENT", job.AgType);
        Assert.Equal(["eaa50379"], job.Environments);
        Assert.Null(job.Error);
        Assert.Null(job.Duration);
    }
}

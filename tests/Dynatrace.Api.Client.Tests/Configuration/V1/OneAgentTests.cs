using System.Net;
using Dynatrace.Api.Client.Configuration.V1;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Infrastructure.EnvironmentTestHarness;

namespace Dynatrace.Api.Client.Tests.Configuration.V1;

/// <summary>
/// OneAgent configuration: environment-wide, per host group and per host, with writes and validators (CFG-01, CFG-09).
/// </summary>
public sealed class OneAgentTests
{
    private const string HostId = "HOST-abcd123457";
    private const string HostGroupId = "HOST_GROUP-ABC123DEF456GHI7";
    private const string ClusterVersion = "1.222.47.20210712-162143";

    [Fact]
    [Trait("Matrix", "T-C1-56")]
    public async Task GetEnvironmentAutoUpdate()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/config/v1/hosts/autoupdate", "GET_api_config_v1_hosts_autoupdate.json");

        var config = await harness.Config.OneAgent.GetEnvironmentAutoUpdateAsync(Ct);

        Assert.Equal(ClusterVersion, config.Metadata!.ClusterVersion);
        Assert.Equal(AutoUpdateSettingValues.Disabled, config.Setting);
        Assert.Null(config.Version);
        Assert.Empty(config.UpdateWindows!.Windows);
    }

    [Fact]
    [Trait("Matrix", "T-C1-57")]
    public async Task GetEnvironmentTechnologies()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/config/v1/technologies", "GET_api_config_v1_technologies.json");

        var technologies = await harness.Config.OneAgent.GetEnvironmentTechnologiesAsync(Ct);

        Assert.Equal(ClusterVersion, technologies.Metadata!.ClusterVersion);
        Assert.Equal(4, technologies.Technologies.Count);
        Assert.Equal(TechnologyTypeValues.DotNet, technologies.Technologies[0].Type);
        Assert.True(technologies.Technologies[0].MonitoringEnabled);
        Assert.Equal(SettingScopeValues.Environment, technologies.Technologies[0].Scope);
    }

    [Fact]
    [Trait("Matrix", "T-C1-58..59")]
    [Trait("Difference", "I-18")]
    public async Task UpdateAndValidateEnvironmentAutoUpdate()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond(HttpStatusCode.NoContent)
            .Respond(HttpStatusCode.NoContent)
            .Respond("""{"error": {"code": 400, "message": "invalid"}}""", HttpStatusCode.BadRequest);
        var config = Parse<EnvironmentAutoUpdateConfig>("""
            {"metadata": {"clusterVersion": "1"}, "setting": "ENABLED", "version": null,
             "updateWindows": {"windows": [{"id": "w1", "name": "Nightly"}]}}
            """);

        await harness.Config.OneAgent.UpdateEnvironmentAutoUpdateAsync(config, Ct);
        var valid = await harness.Config.OneAgent.IsValidEnvironmentAutoUpdateAsync(config, Ct);
        var invalid = await harness.Config.OneAgent.IsValidEnvironmentAutoUpdateAsync(config, Ct);

        Assert.True(valid);
        Assert.False(invalid);
        var requests = harness.Api.Requests;
        Assert.Equal(
            [(HttpMethod.Put, "/api/config/v1/hosts/autoupdate"), (HttpMethod.Post, "/api/config/v1/hosts/autoupdate/validator"), (HttpMethod.Post, "/api/config/v1/hosts/autoupdate/validator")],
            requests.Select(r => (r.Method, r.Path)));
        JsonAssert.Equivalent("""{"setting": "ENABLED", "updateWindows": {"windows": [{"id": "w1", "name": "Nightly"}]}}""", requests[0].BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-C1-60")]
    public async Task GetHostGroup()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, $"/api/config/v1/hostgroups/{HostGroupId}", $"GET_api_config_v1_hostgroups_{HostGroupId}.json");

        var config = await harness.Config.OneAgent.GetHostGroupAsync(HostGroupId, Ct);

        Assert.Null(config.Id);
        Assert.NotNull(config.AutoUpdateConfig);
    }

    [Fact]
    [Trait("Matrix", "T-C1-61")]
    public async Task GetHostGroupAutoUpdate()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, $"/api/config/v1/hostgroups/{HostGroupId}/autoupdate", $"GET_api_config_v1_hostgroups_{HostGroupId}_autoupdate.json");

        var config = await harness.Config.OneAgent.GetHostGroupAutoUpdateAsync(HostGroupId, Ct);

        Assert.Equal(ClusterVersion, config.Metadata!.ClusterVersion);
        Assert.Equal(HostGroupId, config.Id);
        Assert.Equal(AutoUpdateSettingValues.Disabled, config.Setting);
        Assert.Null(config.Version);
        Assert.Empty(config.UpdateWindows!.Windows);
        Assert.Equal(EffectiveSettingValues.Disabled, config.EffectiveSetting);
        Assert.Null(config.EffectiveVersion);
    }

    [Fact]
    [Trait("Matrix", "T-C1-62..63")]
    public async Task UpdateAndValidateHostGroupAutoUpdate()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond(HttpStatusCode.NoContent)
            .Respond("""{"error": {"code": 400}}""", HttpStatusCode.BadRequest);
        var config = new HostGroupAutoUpdateConfig
        {
            Id = HostGroupId,
            Setting = AutoUpdateSettingValues.Enabled,
            Version = "1.2",
            EffectiveVersion = "1.1",
            EffectiveSetting = EffectiveSettingValues.Enabled,
            UpdateWindows = new UpdateWindowsConfig(),
        };

        await harness.Config.OneAgent.UpdateHostGroupAutoUpdateAsync(HostGroupId, config, Ct);
        Assert.False(await harness.Config.OneAgent.IsValidHostGroupAutoUpdateAsync(HostGroupId, config, Ct));

        var requests = harness.Api.Requests;
        Assert.Equal($"/api/config/v1/hostgroups/{HostGroupId}/autoupdate", requests[0].Path);
        Assert.Equal($"/api/config/v1/hostgroups/{HostGroupId}/autoupdate/validator", requests[1].Path);
        JsonAssert.Equivalent(
            """{"setting": "ENABLED", "version": "1.2", "updateWindows": {"windows": []}, "effectiveVersion": "1.1"}""", requests[0].BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-C1-64")]
    public async Task GetHost()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, $"/api/config/v1/hosts/{HostId}", $"GET_api_config_v1_hosts_{HostId}.json");

        var config = await harness.Config.OneAgent.GetHostAsync(HostId, Ct);

        Assert.Equal(HostId, config.Id);
        Assert.NotNull(config.AutoUpdateConfig);
        Assert.NotNull(config.MonitoringConfig);
        Assert.NotNull(config.TechMonitoringConfigList);
    }

    [Fact]
    [Trait("Matrix", "T-C1-65")]
    public async Task GetHostAutoUpdate()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, $"/api/config/v1/hosts/{HostId}/autoupdate", $"GET_api_config_v1_hosts_{HostId}_autoupdate.json");

        var config = await harness.Config.OneAgent.GetHostAutoUpdateAsync(HostId, Ct);

        Assert.Equal(HostId, config.Id);
        Assert.Equal(AutoUpdateSettingValues.Disabled, config.Setting);
        Assert.Null(config.Version);
        Assert.Equal(EffectiveSettingValues.Disabled, config.EffectiveSetting);
        Assert.Null(config.EffectiveVersion);
        Assert.Empty(config.UpdateWindows!.Windows);
        Assert.Equal(ClusterVersion, config.Metadata!.ClusterVersion);
    }

    [Fact]
    [Trait("Matrix", "T-C1-66")]
    public async Task GetHostMonitoring()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, $"/api/config/v1/hosts/{HostId}/monitoring", $"GET_api_config_v1_hosts_{HostId}_monitoring.json");

        var config = await harness.Config.OneAgent.GetHostMonitoringAsync(HostId, Ct);

        Assert.Equal(HostId, config.Id);
        Assert.True(config.MonitoringEnabled);
        Assert.Equal(MonitoringModeValues.FullStack, config.MonitoringMode);
        Assert.Equal(ClusterVersion, config.Metadata!.ClusterVersion);
    }

    [Fact]
    [Trait("Matrix", "T-C1-67")]
    public async Task GetHostTechnologies()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, $"/api/config/v1/hosts/{HostId}/technologies", $"GET_api_config_v1_hosts_{HostId}_technologies.json");

        var technologies = await harness.Config.OneAgent.GetHostTechnologiesAsync(HostId, Ct);

        Assert.Equal(4, technologies.Technologies.Count);
        Assert.Equal(TechnologyTypeValues.LogAnalytics, technologies.Technologies[0].Type);
        Assert.True(technologies.Technologies[0].MonitoringEnabled);
        Assert.Equal(SettingScopeValues.Environment, technologies.Technologies[0].Scope);
        Assert.Equal(ClusterVersion, technologies.Metadata!.ClusterVersion);
    }

    [Fact]
    [Trait("Matrix", "T-C1-65")]
    public async Task UpdateAndValidateHostAutoUpdate()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond(HttpStatusCode.NoContent)
            .Respond(HttpStatusCode.NoContent);
        var config = new HostAutoUpdateConfig { Id = HostId, Setting = AutoUpdateSettingValues.Inherited, UpdateWindows = new UpdateWindowsConfig() };

        await harness.Config.OneAgent.UpdateHostAutoUpdateAsync(HostId, config, Ct);
        Assert.True(await harness.Config.OneAgent.IsValidHostAutoUpdateAsync(HostId, config, Ct));

        var requests = harness.Api.Requests;
        Assert.Equal((HttpMethod.Put, $"/api/config/v1/hosts/{HostId}/autoupdate"), (requests[0].Method, requests[0].Path));
        Assert.Equal((HttpMethod.Post, $"/api/config/v1/hosts/{HostId}/autoupdate/validator"), (requests[1].Method, requests[1].Path));
        JsonAssert.Equivalent("""{"setting": "INHERITED", "updateWindows": {"windows": []}}""", requests[0].BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-C1-66")]
    public async Task UpdateAndValidateHostMonitoringSendsABoolean()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond(HttpStatusCode.NoContent)
            .Respond("""{"error": {"code": 400}}""", HttpStatusCode.BadRequest);
        var config = new MonitoringConfig { Id = HostId, MonitoringEnabled = true, MonitoringMode = MonitoringModeValues.FullStack };

        await harness.Config.OneAgent.UpdateHostMonitoringAsync(HostId, config, Ct);
        Assert.False(await harness.Config.OneAgent.IsValidHostMonitoringAsync(HostId, config, Ct));

        var requests = harness.Api.Requests;
        Assert.Equal($"/api/config/v1/hosts/{HostId}/monitoring", requests[0].Path);
        Assert.Equal($"/api/config/v1/hosts/{HostId}/monitoring/validator", requests[1].Path);
        // The flag is sent as a JSON boolean (TASKS.md B-21).
        Assert.Equal("""{"monitoringEnabled":true,"monitoringMode":"FULL_STACK"}""", requests[0].BodyText);
    }

    [Fact]
    [Trait("Difference", "I-18")]
    public async Task IsValidStillThrowsOnCancellation()
    {
        using var harness = new EnvironmentTestHarness();
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => harness.Config.OneAgent.IsValidHostMonitoringAsync(HostId, new MonitoringConfig(), cts.Token));
    }
}

using Dynatrace.Api.Client.Environment.V1;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Infrastructure.EnvironmentTestHarness;

namespace Dynatrace.Api.Client.Tests.Environment.V1;

/// <summary>
/// OneAgents on hosts, Smartscape hosts and synthetic monitors (ENV1-06..08).
/// </summary>
public sealed class HostsAndMonitorsTests
{
    [Fact]
    [Trait("Matrix", "T-E1-19")]
    public async Task HostAgentInfoParses()
    {
        using var harness = new EnvironmentTestHarness().Respond("""
            {"hosts": [{
              "active": true, "autoUpdateSetting": "ENABLED", "availabilityState": "MONITORED", "availableVersions": ["1.2.3"],
              "configuredMonitoringEnabled": true, "configuredMonitoringMode": "FULL_STACK", "currentActiveGateId": 42,
              "currentActiveGateIds": ["42", "43"], "currentNetworkZoneId": "default", "detailedAvailabilityState": "MONITORED_AGENT_REGISTERED",
              "faultyVersion": false,
              "hostInfo": {
                "entityId": "HOST-123", "displayName": "host-one", "discoveredName": "host-one.local", "customizedName": "custom-host",
                "consumedHostUnits": "1.0", "firstSeenTimestamp": 1620000000000, "lastSeenTimestamp": 1620003600000, "ipAddresses": ["10.0.0.1"],
                "cpuCores": 8, "logicalCpuCores": 16, "bitness": "64bit", "cloudType": "EC2", "monitoringMode": "FULL_STACK",
                "networkZoneId": "default", "osType": "LINUX", "osVersion": "Ubuntu", "hostGroup": {"meId": "HOST_GROUP-1", "name": "group"},
                "managementZones": [{"id": "mz-1", "name": "Production"}], "tags": [{"context": "AWS", "key": "env", "value": "prod"}]
              },
              "modules": [{"moduleType": "JAVA", "instances": [{"active": true, "faultyVersion": false, "instanceName": "app", "moduleVersion": "1.2.3"}]}],
              "monitoringType": "FULL_STACK",
              "plugins": [{"pluginName": "custom.python.demo", "instances": [{"pluginVersion": "2.0.0", "state": "OK"}]}],
              "unlicensed": false, "updateStatus": "UP2DATE"
            }]}
            """);

        var host = await harness.V1.OneAgents.ListAsync(cancellationToken: Ct).SingleAsync(Ct);

        Assert.True(host.Active);
        Assert.Equal(AutoUpdateValues.Enabled, host.AutoUpdateSetting);
        Assert.Equal(AvailabilityStateValues.Monitored, host.AvailabilityState);
        Assert.Equal(["1.2.3"], host.AvailableVersions);
        Assert.True(host.ConfiguredMonitoringEnabled);
        Assert.Equal(ConfiguredMonitoringModeValues.FullStack, host.ConfiguredMonitoringMode);
        Assert.Equal(42, host.CurrentActiveGateId);
        Assert.Equal(["42", "43"], host.CurrentActiveGateIds);
        Assert.Equal("default", host.CurrentNetworkZoneId);
        Assert.Equal(DetailedAvailabilityStateValues.MonitoredAgentRegistered, host.DetailedAvailabilityState);
        Assert.False(host.FaultyVersion);
        Assert.Equal(MonitoringTypeValues.FullStack, host.MonitoringType);
        Assert.Equal(UpdateStatusValues.Up2date, host.UpdateStatus);
        Assert.False(host.Unlicensed);

        var info = host.HostInfo!;
        Assert.Equal("HOST-123", info.EntityId);
        Assert.Equal("host-one", info.DisplayName);
        Assert.Equal("host-one.local", info.DiscoveredName);
        Assert.Equal("custom-host", info.CustomizedName);
        Assert.Equal("1.0", info.ConsumedHostUnits!.Value.GetString());
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1620000000000), info.FirstSeenTimestamp);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1620003600000), info.LastSeenTimestamp);
        Assert.Equal(["10.0.0.1"], info.IpAddresses);
        Assert.Equal(8, info.CpuCores);
        Assert.Equal(16, info.LogicalCpuCores);
        Assert.Equal("64bit", info.Bitness);
        Assert.Equal("EC2", info.CloudType);
        Assert.Equal("FULL_STACK", info.MonitoringMode);
        Assert.Equal("default", info.NetworkZoneId);
        Assert.Equal(OsTypeValues.Linux, info.OsType);
        Assert.Equal("Ubuntu", info.OsVersion);
        Assert.Equal("HOST_GROUP-1", info.HostGroup!.MeId);
        Assert.Equal("group", info.HostGroup.Name);
        Assert.Equal("mz-1", Assert.Single(info.ManagementZones).Id);
        Assert.Equal((TagContextValues.Aws, "env", "prod"), (info.Tags[0].Context, info.Tags[0].Key, info.Tags[0].Value));

        var module = Assert.Single(host.Modules);
        Assert.Equal(ModuleTypeValues.Java, module.ModuleType);
        Assert.Equal((true, false, "app", "1.2.3"), (module.Instances[0].Active, module.Instances[0].FaultyVersion, module.Instances[0].InstanceName, module.Instances[0].ModuleVersion));
        var plugin = Assert.Single(host.Plugins);
        Assert.Equal("custom.python.demo", plugin.PluginName);
        Assert.Equal(("2.0.0", PluginStateValues.Ok), (plugin.Instances[0].PluginVersion, plugin.Instances[0].State));
    }

    [Fact]
    [Trait("Matrix", "T-E1-19")]
    public async Task OneAgentsListSendsEveryFilterOnTheFirstPageAndReadsHosts()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond("""{"hosts": [{"hostInfo": {"entityId": "HOST-1"}}], "nextPageKey": "k2", "totalCount": 2}""")
            .Respond("""{"hosts": [{"hostInfo": {"entityId": "HOST-2"}}]}""");
        var query = new OneAgentsQuery
        {
            IncludeDetails = true,
            StartTimestamp = DateTimeOffset.FromUnixTimeMilliseconds(1000),
            EndTimestamp = DateTimeOffset.FromUnixTimeMilliseconds(2000),
            RelativeTime = RelativeTimeValues.Hour,
            Tags = ["a", "b"],
            Entities = ["HOST-1", "HOST-2"],
            ManagementZoneId = "1",
            ManagementZone = "mz",
            NetworkZoneId = "nz",
            HostGroupId = "hg",
            HostGroupName = "hgn",
            OsType = OsTypeValues.Linux,
            AvailabilityState = AvailabilityStateValues.Monitored,
            MonitoringType = MonitoringTypeValues.FullStack,
            AutoUpdateSetting = AutoUpdateValues.Enabled,
            UpdateStatus = UpdateStatusValues.Up2date,
        };

        var hosts = await harness.V1.OneAgents.ListAsync(query, Ct).ToListAsync(Ct);

        Assert.Equal(["HOST-1", "HOST-2"], hosts.Select(h => h.HostInfo!.EntityId));
        var first = harness.Api.Requests[0];
        Assert.Equal("/api/v1/oneagents", first.Path);
        Assert.Equal(
            [
                "includeDetails=true", "startTimestamp=1000", "endTimestamp=2000", "relativeTime=hour", "tag=a", "tag=b",
                "entity=HOST-1", "entity=HOST-2", "managementZoneId=1", "managementZone=mz", "networkZoneId=nz", "hostGroupId=hg",
                "hostGroupName=hgn", "osType=LINUX", "availabilityState=MONITORED", "monitoringType=FULL_STACK",
                "autoUpdateSetting=ENABLED", "updateStatus=UP2DATE",
            ],
            first.Query.Select(p => $"{p.Key}={p.Value}"));
        Assert.Equal([new KeyValuePair<string, string>("nextPageKey", "k2")], harness.Api.Requests[1].Query);
    }

    [Fact]
    public async Task OneAgentsPage()
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"hosts": [], "totalCount": 0, "pageSize": 100}""");

        var page = await harness.V1.OneAgents.GetPageAsync(cancellationToken: Ct);

        Assert.Empty(page.Items);
        Assert.Equal(0, page.TotalCount);
        Assert.Equal(100, page.PageSize);
        Assert.Empty(harness.Request.Query);
    }

    [Fact]
    [Trait("Matrix", "T-E1-20")]
    public async Task SmartscapeHostsList()
    {
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Get, "/api/v1/entity/infrastructure/hosts", "GET_api_v1_entity_infrastructure_hosts_eb6d39453f5207d.json");

        var host = await harness.V1.SmartscapeHosts.ListAsync(new SmartscapeHostsQuery { PageSize = 20 }, Ct).FirstAsync(Ct);

        Assert.Equal("HOST-7EC661999923A6B9", host.EntityId);
        Assert.Equal("TAG009444368559.clients.example.com", host.DiscoveredName);
        Assert.Equal(1621519976487, host.LastSeenTimestamp);
        Assert.Equal(("CONTEXTLESS", "APP1234567"), (host.Tags[0].Context, host.Tags[0].Key));
        Assert.Equal("Windows 10 Enterprise 20H2 2009, ver. 10.0.19042", host.OsVersion);
        Assert.Equal(MonitoringModeValues.FullStack, host.MonitoringMode);
        Assert.Equal(2.0, host.ConsumedHostUnits!.Value.GetDouble());
        Assert.Equal(OSArchitectureValues.X86, host.OsArchitecture);
        Assert.Equal(8, host.CpuCores);
        Assert.Equal([new("pageSize", "20"), new KeyValuePair<string, string>("relativeTime", "3days")], harness.Request.Query);
    }

    [Fact]
    [Trait("Matrix", "T-E1-20")]
    public async Task SmartscapeHostsStartTimestampSuppressesRelativeTimeAndFalsyFiltersAreLeftOut()
    {
        using var harness = new EnvironmentTestHarness().Respond("[]");

        await harness.V1.SmartscapeHosts.ListAsync(
            new SmartscapeHostsQuery { StartTimestamp = DateTimeOffset.FromUnixTimeMilliseconds(5000), ManagementZone = 0, HostGroupName = "" },
            Ct).ToListAsync(Ct);

        Assert.Equal([new("pageSize", "200"), new KeyValuePair<string, string>("startTimestamp", "5000")], harness.Request.Query);
    }

    [Fact]
    [Trait("Matrix", "T-E1-20")]
    public async Task SmartscapeHostsFollowTheNextPageKeyHeader()
    {
        using var harness = new EnvironmentTestHarness();
        harness.Api.Enqueue(() => HostsPage("HOST-1", "k2"));
        harness.Api.Enqueue(() => HostsPage("HOST-2", null));
        harness.Api.Enqueue(() => HostsPage("HOST-1", "k2"));

        var all = await harness.V1.SmartscapeHosts.ListAsync(new SmartscapeHostsQuery { ManagementZone = 7, HostGroupName = "g" }, Ct)
            .Select(h => h.EntityId).ToListAsync(Ct);
        var page = await harness.V1.SmartscapeHosts.GetPageAsync(cancellationToken: Ct);

        Assert.Equal(["HOST-1", "HOST-2"], all);
        var requests = harness.Api.Requests;
        Assert.Equal(["7"], requests[0].QueryValues("managementZone"));
        Assert.Equal(["g"], requests[0].QueryValues("hostGroupName"));
        Assert.Equal([new KeyValuePair<string, string>("nextPageKey", "k2")], requests[1].Query);
        Assert.Equal("HOST-1", Assert.Single(page.Items).EntityId);
        Assert.Equal("k2", page.NextPageKey);
        Assert.Equal(2, page.TotalCount);
        Assert.Null(page.PageSize);
    }

    private static HttpResponseMessage HostsPage(string entityId, string? nextPageKey)
    {
        var response = Fixture.Json($$"""[{"entityId": "{{entityId}}"}]""");
        if (nextPageKey is not null)
        {
            response.Headers.Add("next-page-key", nextPageKey);
        }

        response.Headers.Add("total-count", "2");
        return response;
    }

    [Fact]
    [Trait("Matrix", "T-E1-21")]
    public async Task SyntheticMonitorsList()
    {
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Get, "/api/v1/synthetic/monitors", "GET_api_v1_synthetic_monitors_5a712d431f0dc23.json");

        var monitor = await harness.V1.SyntheticMonitors.ListAsync(MonitorTypeValues.Browser, Ct).FirstAsync(Ct);

        Assert.Equal("angular easytravel bounce", monitor.Name);
        Assert.Equal("SYNTHETIC_TEST-7639A3AED66940FA", monitor.EntityId);
        Assert.Equal("BROWSER", monitor.Type);
        Assert.True(monitor.Enabled);
        Assert.Equal(["BROWSER"], harness.Request.QueryValues("type"));
    }

    [Fact]
    [Trait("Matrix", "T-E1-22")]
    public async Task SyntheticMonitorGet()
    {
        const string id = "SYNTHETIC_TEST-7639A3AED66940FA";
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Get, $"/api/v1/synthetic/monitors/{id}", $"GET_api_v1_synthetic_monitors_{id}.json");

        var monitor = await harness.V1.SyntheticMonitors.GetAsync(id, Ct);

        Assert.Equal("angular easytravel bounce", monitor.Name);
        Assert.Equal(5, monitor.FrequencyMin);
        Assert.True(monitor.Enabled);
        Assert.Equal(MonitorTypeValues.Browser, monitor.Type);
        Assert.Equal(CreatedFromValues.Api, monitor.CreatedFrom);
        Assert.NotNull(monitor.Script);
        Assert.Equal(1, monitor.AnomalyDetection!.OutageHandling!.LocalOutagePolicy!.ConsecutiveRuns);
        Assert.False(monitor.AnomalyDetection.LoadingTimeThresholds!.Enabled);
        Assert.NotNull(monitor.ManagementZones);
    }

    [Fact]
    public async Task SyntheticMonitorsListWithoutTypeSendsNoQuery()
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"monitors": []}""");

        Assert.Empty(await harness.V1.SyntheticMonitors.ListAsync(cancellationToken: Ct).ToListAsync(Ct));
        Assert.Empty(harness.Request.Query);
    }
}

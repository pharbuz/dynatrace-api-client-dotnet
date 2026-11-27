using System.Net;
using Dynatrace.Api.Client.Configuration.V1;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Infrastructure.EnvironmentTestHarness;

namespace Dynatrace.Api.Client.Tests.Configuration.V1;

/// <summary>
/// Auto tags, management zones, notifications, geographic regions and plugins (CFG-04, CFG-07, CFG-10).
/// </summary>
public sealed class RulesNotificationsAndPluginsTests
{
    private const string NotificationId = "0d06c889-4cea-4b45-aefa-a277790e784d";

    [Fact]
    [Trait("Matrix", "T-C1-13")]
    public async Task AutoTagsList()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/config/v1/autoTags", "GET_api_config_v1_autoTags_76f44b03d6ff371.json");

        var first = await harness.Config.AutoTags.ListAsync(cancellationToken: Ct).FirstAsync(Ct);

        Assert.Equal("403e033b-7324-4bfe-bef1-b3f367de42f2", first.Id);
        Assert.Equal("frontend", first.Name);
        Assert.Equal("200", Assert.Single(harness.Request.QueryValues("pageSize")));
    }

    [Fact]
    [Trait("Matrix", "T-C1-14")]
    public async Task AutoTagsGet()
    {
        const string id = "403e033b-7324-4bfe-bef1-b3f367de42f2";
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, $"/api/config/v1/autoTags/{id}", $"GET_api_config_v1_autoTags_{id}.json");

        var tag = await harness.Config.AutoTags.GetAsync(id, Ct);

        Assert.Equal("1.214.112.20210409-064503", tag.Metadata!.ClusterVersion);
        Assert.Equal(id, tag.Id);
        Assert.Equal("frontend", tag.Name);
        var rule = tag.Rules[0];
        Assert.Equal(AutoTagRuleTypeValues.Service, rule.Type);
        Assert.True(rule.Enabled);
        Assert.Equal("", rule.ValueFormat);
        Assert.Empty(rule.PropagationTypes);
        var condition = rule.Conditions[0];
        Assert.Equal(ConditionKeyAttributeValues.ProcessGroupName, condition.Key!.Attribute);
        Assert.Equal(ComparisonBasicTypeValues.StringType, condition.ComparisonInfo!.Type);
        Assert.Equal("CONTAINS", condition.ComparisonInfo.Operator);
        Assert.Equal("frontend", condition.ComparisonInfo.Value!.Value.GetString());
        Assert.False(condition.ComparisonInfo.Negate);
        Assert.False(condition.ComparisonInfo.CaseSensitive);
    }

    [Fact]
    [Trait("Matrix", "T-C1-15")]
    public async Task ManagementZonesList()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/config/v1/managementZones", "GET_api_config_v1_managementZones_76f44b03d6ff371.json");

        var first = await harness.Config.ManagementZones.ListAsync(cancellationToken: Ct).FirstAsync(Ct);

        Assert.Equal("6507829326603756920", first.Id);
        Assert.Equal("Frontend Services", first.Name);
        Assert.Equal("200", Assert.Single(harness.Request.QueryValues("pageSize")));
    }

    [Fact]
    [Trait("Matrix", "T-C1-16")]
    public async Task ManagementZonesGet()
    {
        const string id = "6507829326603756920";
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, $"/api/config/v1/managementZones/{id}", $"GET_api_config_v1_managementZones_{id}.json");

        var zone = await harness.Config.ManagementZones.GetAsync(id, Ct);

        Assert.Equal("1.237.130.20220311-144350", zone.Metadata!.ClusterVersion);
        Assert.Equal(id, zone.Id);
        Assert.Equal("Frontend Services", zone.Name);
        var rule = zone.Rules[0];
        Assert.Equal(ManagementZoneRuleTypeValues.Service, rule.Type);
        Assert.True(rule.Enabled);
        Assert.Equal([PropagationTypeValues.ServiceToProcessGroupLike], rule.PropagationTypes);
        var condition = rule.Conditions[0];
        Assert.Equal(ConditionKeyAttributeValues.ProcessGroupCustomMetadata, condition.Key!.Attribute);
        Assert.Equal(ComparisonBasicTypeValues.StringType, condition.ComparisonInfo!.Type);
        Assert.Equal(StringComparisonOperatorValues.EqualTo, condition.ComparisonInfo.Operator);
        Assert.Equal("FRONTEND", condition.ComparisonInfo.Value!.Value.GetString());
        Assert.False(condition.ComparisonInfo.Negate);
        Assert.True(condition.ComparisonInfo.CaseSensitive);
    }

    [Fact]
    [Trait("Matrix", "T-C1-17")]
    public async Task ManagementZonesDelete()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);

        await harness.Config.ManagementZones.DeleteAsync("6507829326603756920", Ct);

        Assert.Equal(HttpMethod.Delete, harness.Request.Method);
        Assert.Equal("/api/config/v1/managementZones/6507829326603756920", harness.Request.Path);
    }

    [Fact]
    [Trait("Matrix", "T-C1-45")]
    public async Task NotificationsList()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/config/v1/notifications", "GET_api_config_v1_notifications.json");

        var notifications = await harness.Config.Notifications.ListAsync(Ct).ToListAsync(Ct);

        Assert.Equal(4, notifications.Count);
        Assert.Equal(NotificationId, notifications[0].Id);
        Assert.Equal("Service Now Example", notifications[0].Name);
        Assert.Equal(NotificationConfigTypeValues.ServiceNow, notifications[0].Type);
    }

    [Fact]
    [Trait("Matrix", "T-C1-46")]
    public async Task NotificationsGetReadsTheTypeSpecificClass()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, $"/api/config/v1/notifications/{NotificationId}", $"GET_api_config_v1_notifications_{NotificationId}.json");

        var notification = await harness.Config.Notifications.GetAsync(NotificationId, Ct);

        var serviceNow = Assert.IsType<ServiceNowNotificationConfig>(notification);
        Assert.Equal(NotificationId, serviceNow.Id);
        Assert.Equal("Service Now Example", serviceNow.Name);
        Assert.Equal(NotificationConfigTypeValues.ServiceNow, serviceNow.Type);
        Assert.Equal("7693d108-fda9-3529-8ca3-55e9269b6097", serviceNow.AlertingProfile);
        Assert.True(serviceNow.Active);
        Assert.Equal("dev63549", serviceNow.InstanceName);
        Assert.Null(serviceNow.Url);
        Assert.NotNull(serviceNow.Username);
        Assert.Null(serviceNow.Password);
        Assert.Equal("{State} {ProblemID} {ProblemImpact} {ProblemSeverity}", serviceNow.Message);
        Assert.True(serviceNow.SendIncidents);
        Assert.False(serviceNow.SendEvents);
    }

    [Theory]
    [InlineData("EMAIL", typeof(EmailNotificationConfig))]
    [InlineData("PAGER_DUTY", typeof(PagerDutyNotificationConfig))]
    [InlineData("WEBHOOK", typeof(WebHookNotificationConfig))]
    [InlineData("SLACK", typeof(SlackNotificationConfig))]
    [InlineData("HIPCHAT", typeof(HipChatNotificationConfig))]
    [InlineData("VICTOROPS", typeof(VictorOpsNotificationConfig))]
    [InlineData("SERVICE_NOW", typeof(ServiceNowNotificationConfig))]
    [InlineData("XMATTERS", typeof(XMattersNotificationConfig))]
    [InlineData("ANSIBLETOWER", typeof(AnsibleTowerNotificationConfig))]
    [InlineData("OPS_GENIE", typeof(OpsGenieNotificationConfig))]
    [InlineData("JIRA", typeof(JiraNotificationConfig))]
    [InlineData("TRELLO", typeof(TrelloNotificationConfig))]
    [InlineData("SOMETHING_NEW", typeof(GenericNotificationConfig))]
    public void NotificationTypeSelectsTheClass(string type, Type expected)
    {
        var notification = Parse<NotificationConfig>($$"""{"id": "n", "name": "N", "type": "{{type}}", "active": true}""");

        Assert.IsType(expected, notification);
        Assert.Equal(type, notification.Type);
    }

    [Fact]
    public void AnsibleTowerKeepsUppercaseKeys()
    {
        var notification = Assert.IsType<AnsibleTowerNotificationConfig>(Parse<NotificationConfig>(
            """{"type": "ANSIBLETOWER", "jobTemplateURL": "https://tower/job", "jobTemplateID": "7"}"""));

        Assert.Equal("https://tower/job", notification.JobTemplateUrl);
    }

    [Fact]
    [Trait("Matrix", "T-C1-47")]
    public async Task NotificationsDelete()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);

        await harness.Config.Notifications.DeleteAsync(NotificationId, Ct);

        Assert.Equal(HttpMethod.Delete, harness.Request.Method);
        Assert.Equal($"/api/config/v1/notifications/{NotificationId}", harness.Request.Path);
    }

    [Fact]
    [Trait("Matrix", "T-C1-43")]
    public async Task GeographicRegionsGet()
    {
        using var harness = new EnvironmentTestHarness().Respond("""
            {"ipAddressMappingRules": [{
              "location": {"countryCode": "AT", "regionCode": "04", "city": "Linz", "latitude": 48.3, "longitude": 14.3},
              "ipRange": {"address": "10.0.0.0", "subnetMask": 8}
            }]}
            """);

        var mapping = await harness.Config.GeographicRegions.GetIpAddressMappingsAsync(Ct);

        Assert.Equal("/api/config/v1/geographicRegions/ipAddressMappings", harness.Request.Path);
        var rule = Assert.Single(mapping.Rules!);
        Assert.Equal("Linz", rule.Location!.City);
        Assert.Equal(48.3, rule.Location.Latitude);
        Assert.Equal(8, rule.IpRange!.SubnetMask);
    }

    [Fact]
    [Trait("Matrix", "T-C1-44")]
    public async Task GeographicRegionsUpdateWrapsTheRules()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);
        var rule = new IPAddressMappingRule
        {
            Location = new IPAddressMappingLocation { CountryCode = "AT", City = "Linz" },
            IpRange = new IPAddressRange { Address = "10.0.0.1", AddressTo = "10.0.0.9" },
        };

        await harness.Config.GeographicRegions.UpdateIpAddressMappingsAsync([rule], Ct);

        Assert.Equal(HttpMethod.Put, harness.Request.Method);
        JsonAssert.Equivalent(
            """
            {"ipAddressMappingRules": [{
              "location": {"countryCode": "AT", "city": "Linz"},
              "ipRange": {"address": "10.0.0.1", "addressTo": "10.0.0.9"}
            }]}
            """,
            harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-C1-68")]
    public async Task PluginsList()
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"values": [{"id": "custom.python.demo", "name": "Demo"}]}""");

        var plugins = await harness.Config.Plugins.ListAsync(Ct).ToListAsync(Ct);

        Assert.Equal("Demo", Assert.Single(plugins).Name);
        Assert.Equal("/api/config/v1/plugins", harness.Request.Path);
    }

    [Fact]
    [Trait("Matrix", "T-C1-69")]
    public async Task PluginsListStates()
    {
        using var harness = new EnvironmentTestHarness().Respond("""
            {"states": [{"pluginId": "custom.python.demo", "version": "1.0", "endpointId": "e1", "state": "OK",
              "stateDescription": "", "timestamp": "1620943873929", "hostId": "HOST-1", "processId": "PROCESS-1"}]}
            """);

        var states = await harness.Config.Plugins.ListStatesAsync("custom.python.demo", Ct).ToListAsync(Ct);

        var state = Assert.Single(states);
        Assert.Equal("OK", state.State);
        Assert.Equal("HOST-1", state.HostId);
        Assert.Equal("/api/config/v1/plugins/custom.python.demo/states", harness.Request.Path);
    }

    [Fact]
    [Trait("Matrix", "T-C1-70")]
    public async Task PluginsDeleteRemovesTheBinary()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);

        await harness.Config.Plugins.DeleteAsync("custom.python.demo", Ct);

        Assert.Equal(HttpMethod.Delete, harness.Request.Method);
        Assert.Equal("/api/config/v1/plugins/custom.python.demo/binary", harness.Request.Path);
    }

    [Fact]
    [Trait("Matrix", "T-C1-71")]
    public async Task PluginsListEndpoints()
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"values": [{"id": "e1", "name": "Endpoint"}]}""");

        var endpoints = await harness.Config.Plugins.ListEndpointsAsync("custom.python.demo", Ct).ToListAsync(Ct);

        Assert.Equal("e1", Assert.Single(endpoints).Id);
        Assert.Equal("/api/config/v1/plugins/custom.python.demo/endpoints", harness.Request.Path);
    }

    [Fact]
    [Trait("Matrix", "T-C1-72")]
    public async Task PluginsDeleteEndpoint()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);

        await harness.Config.Plugins.DeleteEndpointAsync("custom.python.demo", "e1", Ct);

        Assert.Equal(HttpMethod.Delete, harness.Request.Method);
        Assert.Equal("/api/config/v1/plugins/custom.python.demo/endpoints/e1", harness.Request.Path);
    }
}

using System.Net;
using Dynatrace.Api.Client.Configuration.V1;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Infrastructure.EnvironmentTestHarness;

namespace Dynatrace.Api.Client.Tests.Configuration.V1;

/// <summary>
/// Alerting profiles, metric event anomaly detection and process group anomaly detection (CFG-02, CFG-03).
/// </summary>
public sealed class AlertingAndAnomalyTests
{
    private const string ProfileId = "b1f379d9-98b4-4efe-be38-0289609c9295";
    private const string ProfileName = "deployment_change_autoremediation";
    private const string StaticId = "ruxit.python.rabbitmq:node_status:node_failed";
    private const string BaselineId = "d3baaaed-3441-4931-bf24-25c4e12e137f";
    private const string ProcessGroupId = "PROCESS_GROUP-1234567890ABCDEF";

    [Fact]
    [Trait("Matrix", "T-C1-01")]
    public async Task AlertingProfilesList()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/config/v1/alertingProfiles", "GET_api_config_v1_alertingProfiles.json");

        var profiles = await harness.Config.AlertingProfiles.ListAsync(Ct).ToListAsync(Ct);

        Assert.Equal(6, profiles.Count);
        Assert.Equal(ProfileId, profiles[0].Id);
        Assert.Equal(ProfileName, profiles[0].Name);
        Assert.Empty(harness.Request.Query);
    }

    [Fact]
    [Trait("Matrix", "T-C1-02")]
    public async Task AlertingProfilesGet()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, $"/api/config/v1/alertingProfiles/{ProfileId}", $"GET_api_config_v1_alertingProfiles_{ProfileId}.json");

        var profile = await harness.Config.AlertingProfiles.GetAsync(ProfileId, Ct);

        Assert.NotNull(profile.Metadata);
        Assert.Equal(ProfileId, profile.Id);
        Assert.Equal(ProfileName, profile.DisplayName);
        var rule = profile.Rules[0];
        Assert.Equal(SeverityLevelValues.Performance, rule.SeverityLevel);
        Assert.Equal(TagFilterIncludeModeValues.IncludeAny, rule.TagFilter!.IncludeMode);
        Assert.Equal(25, rule.DelayInMinutes);
        Assert.All(profile.Rules, r => Assert.NotNull(r.TagFilter!.TagFilters));
        Assert.Equal("-6238974133282121422", profile.ManagementZoneId);

        var title = profile.EventTypeFilters[0].CustomEventFilter!.CustomTitleFilter!;
        Assert.True(title.Enabled);
        Assert.Equal("ERROR", title.Value);
        Assert.Equal(StringComparisonOperatorValues.Contains, title.Operator);
        Assert.False(title.Negate);
        Assert.False(title.CaseInsensitive);
        var predefined = profile.EventTypeFilters[1].PredefinedEventFilter!;
        Assert.Equal(AlertingPredefinedEventValues.OsiHighCpu, predefined.EventType);
        Assert.False(predefined.Negate);
    }

    [Fact]
    [Trait("Matrix", "T-C1-03")]
    public async Task AlertingProfilesCreate()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Post, "/api/config/v1/alertingProfiles", "POST_api_config_v1_alertingProfiles_615cf1488e623d7.json");
        var profile = Parse<AlertingProfile>($$"""
            {
              "id": "{{ProfileId}}", "displayName": "{{ProfileName}}", "description": "new_management_zone",
              "metadata": {"clusterVersion": "1"},
              "rules": [{
                "severityLevel": "PERFORMANCE",
                "tagFilter": {"includeMode": "INCLUDE_ANY", "tagFilters": [{"context": "CONTEXTLESS", "key": "Application", "value": "Custom"}]},
                "delayInMinutes": 25
              }]
            }
            """);

        var created = await harness.Config.AlertingProfiles.CreateAsync(profile, Ct);

        Assert.Equal(ProfileId, created.Id);
        Assert.Equal(ProfileName, created.Name);
        Assert.Equal(HttpMethod.Post, harness.Request.Method);
        // The body: displayName, rules, mzId and eventTypeFilters only; empty lists are left out.
        JsonAssert.Equivalent(
            """
            {
              "displayName": "deployment_change_autoremediation",
              "rules": [{
                "severityLevel": "PERFORMANCE",
                "tagFilter": {"includeMode": "INCLUDE_ANY", "tagFilters": [{"context": "CONTEXTLESS", "key": "Application", "value": "Custom"}]},
                "delayInMinutes": 25
              }]
            }
            """,
            harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-C1-04")]
    public async Task AlertingProfilesUpdateReturnsCreatedEntityOrNull()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond(HttpStatusCode.NoContent)
            .Respond("""{"id": "new-id", "name": "n"}""", HttpStatusCode.Created);
        var profile = new AlertingProfile { Id = ProfileId, DisplayName = "x", ManagementZoneId = "" };

        var updated = await harness.Config.AlertingProfiles.UpdateAsync(profile, Ct);
        var created = await harness.Config.AlertingProfiles.UpdateAsync(profile, Ct);

        Assert.Null(updated);
        Assert.Equal("new-id", created!.Id);
        var request = harness.Api.Requests[0];
        Assert.Equal(HttpMethod.Put, request.Method);
        Assert.Equal($"/api/config/v1/alertingProfiles/{ProfileId}", request.Path);
        JsonAssert.Equivalent("""{"displayName": "x"}""", request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-C1-05")]
    public async Task AlertingProfilesDelete()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);

        await harness.Config.AlertingProfiles.DeleteAsync(ProfileId, Ct);

        Assert.Equal(HttpMethod.Delete, harness.Request.Method);
        Assert.Equal($"/api/config/v1/alertingProfiles/{ProfileId}", harness.Request.Path);
    }

    [Fact]
    [Trait("Matrix", "T-C1-06..09")]
    public async Task ProcessGroupAnomalyDetectionPathsAndBodies()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond("""{"availabilityMonitoring": {"method": "PROCESS_IMPACT"}}""")
            .Respond(HttpStatusCode.NoContent)
            .Respond(HttpStatusCode.NoContent)
            .Respond(HttpStatusCode.NoContent);
        var config = AnomalyDetectionPG.Create(AvailabilityMonitoringMethodValues.ProcessImpact);
        var client = harness.Config.ProcessGroupAnomalyDetection;

        var response = await client.GetAsync(ProcessGroupId, Ct);
        await client.UpdateAsync(ProcessGroupId, config, Ct);
        await client.ValidateAsync(ProcessGroupId, config, Ct);
        await client.DeleteAsync(ProcessGroupId, Ct);

        Assert.Equal(AvailabilityMonitoringMethodValues.ProcessImpact, response.AvailabilityMonitoring!.Method);
        var requests = harness.Api.Requests;
        var path = $"/api/config/v1/anomalyDetection/processGroups/{ProcessGroupId}";
        Assert.Equal(
            [(HttpMethod.Get, path), (HttpMethod.Put, path), (HttpMethod.Post, $"{path}/validator"), (HttpMethod.Delete, path)],
            requests.Select(r => (r.Method, r.Path)));
        Assert.Null(requests[0].Body);
        JsonAssert.Equivalent("""{"availabilityMonitoring": {"method": "PROCESS_IMPACT"}}""", requests[1].BodyText);
        JsonAssert.Equivalent("""{"availabilityMonitoring": {"method": "PROCESS_IMPACT"}}""", requests[2].BodyText);
        Assert.Null(requests[3].Body);
    }

    [Fact]
    public void AnomalyDetectionCreateKeepsThresholdForMinimumThreshold()
    {
        var config = AnomalyDetectionPG.Create(AvailabilityMonitoringMethodValues.MinimumThreshold, minimumThreshold: 5);

        Assert.Equal(AvailabilityMonitoringMethodValues.MinimumThreshold, config.AvailabilityMonitoring!.Method);
        Assert.Equal(5, config.AvailabilityMonitoring.MinimumThreshold);
    }

    [Fact]
    public async Task AnomalyDetectionCreateDropsThresholdForOtherMethods()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);

        await harness.Config.ProcessGroupAnomalyDetection.UpdateAsync(
            ProcessGroupId, AnomalyDetectionPG.Create(AvailabilityMonitoringMethodValues.Off, minimumThreshold: 5), Ct);

        JsonAssert.Equivalent("""{"availabilityMonitoring": {"method": "OFF"}}""", harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-C1-10")]
    public async Task MetricEventsList()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/config/v1/anomalyDetection/metricEvents", "GET_api_config_v1_anomalyDetection_metricEvents.json");

        var events = await harness.Config.MetricEvents.ListAsync(Ct).ToListAsync(Ct);

        Assert.Equal(193, events.Count);
        Assert.Equal(StaticId, events[0].Id);
        Assert.Equal("RabbitMQ Node failed", events[0].Name);
    }

    [Fact]
    [Trait("Matrix", "T-C1-11")]
    public async Task MetricEventsGetStaticThreshold()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(
                HttpMethod.Get,
                $"/api/config/v1/anomalyDetection/metricEvents/{StaticId}",
                "GET_api_config_v1_anomalyDetection_metricEvents_ruxit_python_rabbitmq_node_status_node_failed.json");

        var metricEvent = await harness.Config.MetricEvents.GetAsync(StaticId, Ct);

        Assert.Equal("RabbitMQ Node failed", metricEvent.Name);
        Assert.Equal(StaticId, metricEvent.Id);
        Assert.NotNull(metricEvent.MetricId);
        Assert.Equal(AggregationTypeValues.Value, metricEvent.AggregationType);
        Assert.Equal(MetricEventSeverityValues.Availability, metricEvent.Severity);
        Assert.True(metricEvent.Enabled);
        Assert.Equal(DisabledReasonValues.None, metricEvent.DisabledReason);
        Assert.NotNull(metricEvent.WarningReason);
        Assert.Null(metricEvent.PrimaryDimensionKey);
        var strategy = Assert.IsType<MetricEventStaticThresholdMonitoringStrategy>(metricEvent.MonitoringStrategy);
        Assert.Equal(MetricEventMonitoringStrategyTypeValues.StaticThreshold, strategy.Type);
        Assert.Equal(MetricEventUnitValues.Count, strategy.Unit);
        Assert.Equal(3, strategy.ViolatingSamples);
        Assert.Equal(MetricEventDimensionsFilterTypeValues.StringType, metricEvent.MetricDimensions[0].FilterType);
    }

    [Fact]
    [Trait("Matrix", "T-C1-11")]
    public async Task MetricEventsGetAutoAdaptiveBaseline()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(
                HttpMethod.Get,
                $"/api/config/v1/anomalyDetection/metricEvents/{BaselineId}",
                $"GET_api_config_v1_anomalyDetection_metricEvents_{BaselineId}.json");

        var metricEvent = await harness.Config.MetricEvents.GetAsync(BaselineId, Ct);

        var strategy = Assert.IsType<MetricEventAutoAdaptiveBaselineMonitoringStrategy>(metricEvent.MonitoringStrategy);
        Assert.Equal(MetricEventMonitoringStrategyTypeValues.AutoAdaptiveBaseline, strategy.Type);
    }

    [Fact]
    public void UnknownMonitoringStrategyTypeUsesTheGenericClass()
    {
        var metricEvent = Parse<MetricEvent>("""{"name": "n", "description": "d", "enabled": true, "monitoringStrategy": {"type": "FUTURE", "extra": 1}}""");

        var strategy = Assert.IsType<GenericMetricEventMonitoringStrategy>(metricEvent.MonitoringStrategy);
        Assert.Equal("FUTURE", strategy.Type);
        Assert.Equal(1, strategy.AdditionalProperties!["extra"].GetInt32());
    }

    [Fact]
    [Trait("Matrix", "T-C1-12")]
    public async Task MetricEventsDelete()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);

        await harness.Config.MetricEvents.DeleteAsync(StaticId, Ct);

        Assert.Equal(HttpMethod.Delete, harness.Request.Method);
        Assert.Equal($"/api/config/v1/anomalyDetection/metricEvents/{StaticId}", harness.Request.Path);
    }
}

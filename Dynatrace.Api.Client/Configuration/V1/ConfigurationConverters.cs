using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Reads tiles as the class for their <c>tileType</c>.</summary>
internal sealed class TileJsonConverter : DiscriminatorJsonConverter<Tile>
{
    protected override string DiscriminatorProperty => "tileType";

    protected override Type FallbackType => typeof(GenericTile);

    protected override Type? Resolve(string discriminator) => discriminator switch
    {
        "DATA_EXPLORER" => typeof(DataExplorerTile),
        "CUSTOM_CHARTING" => typeof(CustomChartingTile),
        "DTAQL" => typeof(UserSessionQueryTile),
        "MARKDOWN" => typeof(MarkdownTile),
        "IMAGE" => typeof(ImageTile),
        "SYNTHETIC_SINGLE_WEBCHECK" => typeof(SyntheticSingleWebcheckTile),
        "SCALABLE_LIST" => typeof(ScalableListTile),
        "OPEN_PROBLEMS" => typeof(ProblemTile),
        "HOSTS" or "APPLICATIONS" or "SERVICES" or "DATABASES_OVERVIEW" or "SYNTHETIC_TESTS" => typeof(FilterableEntityTile),
        "APPLICATION_WORLDMAP" or "RESOURCES" or "THIRD_PARTY_MOST_ACTIVE" or "UEM_CONVERSIONS_PER_GOAL" or "HOST"
            or "PROCESS_GROUPS_ONE" or "SLO" => typeof(AssignedEntitiesWithMetricTile),
        "APPLICATION" or "VIRTUALIZATION" or "AWS" or "SERVICE_VERSATILE" or "SESSION_METRICS" or "USERS"
            or "UEM_KEY_USER_ACTIONS" or "BOUNCE_RATE" or "UEM_CONVERSIONS_OVERALL" or "UEM_JSERRORS_OVERALL"
            or "MOBILE_APPLICATION" or "SYNTHETIC_SINGLE_EXT_TEST" or "SYNTHETIC_HTTP_MONITOR" or "DATABASE"
            or "CUSTOM_APPLICATION" or "APPLICATION_METHOD" or "LOG_ANALYTICS" or "OPENSTACK" or "OPENSTACK_PROJECT"
            or "OPENSTACK_AV_ZONE" or "DEVICE_APPLICATION_METHOD" or "DEM_KEY_USER_ACTION" => typeof(AssignedEntitiesTile),
        _ => null,
    };
}

/// <summary>Reads notification configurations as the class for their <c>type</c>.</summary>
internal sealed class NotificationConfigJsonConverter : DiscriminatorJsonConverter<NotificationConfig>
{
    protected override string DiscriminatorProperty => "type";

    protected override Type FallbackType => typeof(GenericNotificationConfig);

    protected override Type? Resolve(string discriminator) => discriminator switch
    {
        "EMAIL" => typeof(EmailNotificationConfig),
        "PAGER_DUTY" => typeof(PagerDutyNotificationConfig),
        "WEBHOOK" => typeof(WebHookNotificationConfig),
        "SLACK" => typeof(SlackNotificationConfig),
        "HIPCHAT" => typeof(HipChatNotificationConfig),
        "VICTOROPS" => typeof(VictorOpsNotificationConfig),
        "SERVICE_NOW" => typeof(ServiceNowNotificationConfig),
        "XMATTERS" => typeof(XMattersNotificationConfig),
        "ANSIBLETOWER" => typeof(AnsibleTowerNotificationConfig),
        "OPS_GENIE" => typeof(OpsGenieNotificationConfig),
        "JIRA" => typeof(JiraNotificationConfig),
        "TRELLO" => typeof(TrelloNotificationConfig),
        _ => null,
    };
}

/// <summary>Reads metric event monitoring strategies as the class for their <c>type</c>.</summary>
internal sealed class MetricEventMonitoringStrategyJsonConverter : DiscriminatorJsonConverter<MetricEventMonitoringStrategy>
{
    protected override string DiscriminatorProperty => "type";

    protected override Type FallbackType => typeof(GenericMetricEventMonitoringStrategy);

    protected override Type? Resolve(string discriminator) => discriminator switch
    {
        "STATIC_THRESHOLD" => typeof(MetricEventStaticThresholdMonitoringStrategy),
        "AUTO_ADAPTIVE_BASELINE" => typeof(MetricEventAutoAdaptiveBaselineMonitoringStrategy),
        _ => null,
    };
}

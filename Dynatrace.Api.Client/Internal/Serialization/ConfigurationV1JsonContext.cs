using System.Text.Json.Serialization;
using Dynatrace.Api.Client.Configuration.V1;
using Dynatrace.Api.Client.Internal.Paging;

namespace Dynatrace.Api.Client.Internal.Serialization;

/// <summary>
/// Source-generated JSON metadata for Configuration API v1 (options per decision D-06). The converters read tiles,
/// notification configurations and metric event monitoring strategies as the class for their discriminator.
/// </summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    AllowOutOfOrderMetadataProperties = true,
    GenerationMode = JsonSourceGenerationMode.Metadata,
    Converters = [typeof(TileJsonConverter), typeof(NotificationConfigJsonConverter), typeof(MetricEventMonitoringStrategyJsonConverter)])]
[JsonSerializable(typeof(ValuesPage<EntityShortRepresentation>))]
[JsonSerializable(typeof(ValuesPage<NotificationConfigStub>))]
[JsonSerializable(typeof(ValuesPage<MaintenanceWindowStub>))]
[JsonSerializable(typeof(StatesPage<PluginState>))]
[JsonSerializable(typeof(StatesPage<ExtensionState>))]
[JsonSerializable(typeof(ExtensionsPage<ExtensionDto>))]
[JsonSerializable(typeof(ConfigurationsListPage<EntityShortRepresentation>))]
[JsonSerializable(typeof(DashboardsPage<DashboardStub>))]
[JsonSerializable(typeof(EntityShortRepresentation))]
[JsonSerializable(typeof(AlertingProfile))]
[JsonSerializable(typeof(AnomalyDetectionPG))]
[JsonSerializable(typeof(MetricEvent))]
[JsonSerializable(typeof(AutoTag))]
[JsonSerializable(typeof(ManagementZone))]
[JsonSerializable(typeof(Dashboard))]
[JsonSerializable(typeof(DashboardSharing))]
[JsonSerializable(typeof(Extension))]
[JsonSerializable(typeof(ExtensionConfigurationDto))]
[JsonSerializable(typeof(GlobalExtensionConfiguration))]
[JsonSerializable(typeof(IPAddressMapping))]
[JsonSerializable(typeof(IPAddressMappingRule))]
[JsonSerializable(typeof(MaintenanceWindow))]
[JsonSerializable(typeof(MaintenanceWindowCreated))]
[JsonSerializable(typeof(NotificationConfig))]
[JsonSerializable(typeof(EnvironmentAutoUpdateConfig))]
[JsonSerializable(typeof(TechMonitoringList))]
[JsonSerializable(typeof(OneAgentHostGroupConfig))]
[JsonSerializable(typeof(HostGroupAutoUpdateConfig))]
[JsonSerializable(typeof(HostConfig))]
[JsonSerializable(typeof(HostAutoUpdateConfig))]
[JsonSerializable(typeof(MonitoringConfig))]
[JsonSerializable(typeof(Tile))]
[JsonSerializable(typeof(MetricEventMonitoringStrategy))]
[JsonSerializable(typeof(AssignedEntitiesTile))]
[JsonSerializable(typeof(AssignedEntitiesWithMetricTile))]
[JsonSerializable(typeof(CustomChartingTile))]
[JsonSerializable(typeof(DataExplorerTile))]
[JsonSerializable(typeof(FilterableEntityTile))]
[JsonSerializable(typeof(ImageTile))]
[JsonSerializable(typeof(MarkdownTile))]
[JsonSerializable(typeof(ProblemTile))]
[JsonSerializable(typeof(ScalableListTile))]
[JsonSerializable(typeof(SyntheticSingleWebcheckTile))]
[JsonSerializable(typeof(UserSessionQueryTile))]
[JsonSerializable(typeof(GenericTile))]
[JsonSerializable(typeof(AnsibleTowerNotificationConfig))]
[JsonSerializable(typeof(EmailNotificationConfig))]
[JsonSerializable(typeof(HipChatNotificationConfig))]
[JsonSerializable(typeof(JiraNotificationConfig))]
[JsonSerializable(typeof(OpsGenieNotificationConfig))]
[JsonSerializable(typeof(PagerDutyNotificationConfig))]
[JsonSerializable(typeof(ServiceNowNotificationConfig))]
[JsonSerializable(typeof(SlackNotificationConfig))]
[JsonSerializable(typeof(TrelloNotificationConfig))]
[JsonSerializable(typeof(VictorOpsNotificationConfig))]
[JsonSerializable(typeof(WebHookNotificationConfig))]
[JsonSerializable(typeof(XMattersNotificationConfig))]
[JsonSerializable(typeof(GenericNotificationConfig))]
[JsonSerializable(typeof(MetricEventAutoAdaptiveBaselineMonitoringStrategy))]
[JsonSerializable(typeof(MetricEventStaticThresholdMonitoringStrategy))]
[JsonSerializable(typeof(GenericMetricEventMonitoringStrategy))]
internal sealed partial class ConfigurationV1JsonContext : JsonSerializerContext
{
}

using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Tests.Coverage;

/// <summary>
/// Maps every recorded response file to the .NET response type its operation returns. Fixtures of
/// operations whose .NET method returns no result only need to be empty or valid JSON.
/// </summary>
internal static class FixtureMap
{
    /// <summary>Deserializes a fixture; returns <see langword="null"/> for fixtures without a .NET result.</summary>
    internal delegate object? Deserializer(string json);

    internal static IReadOnlyDictionary<string, Deserializer> Entries { get; } = new Dictionary<string, Deserializer>(StringComparer.Ordinal)
    {
        ["DELETE_api_v2_credentials_CREDENTIALS_VAULT-123.json"] = NoResult,
        ["DELETE_api_v2_synthetic_monitors_MULTIPROTOCOL_MONITOR-63653CB579F573D1.json"] = NoResult,
        ["DELETE_api_v2_tags_bfb7a4f8c7f839c.json"] = Read(E2.DeletedEntityTags),
        ["GET_api_config_v1_alertingProfiles.json"] = Read(C1.ValuesPageEntityShortRepresentation),
        ["GET_api_config_v1_alertingProfiles_b1f379d9-98b4-4efe-be38-0289609c9295.json"] = Read(C1.AlertingProfile),
        ["GET_api_config_v1_anomalyDetection_metricEvents.json"] = Read(C1.ValuesPageEntityShortRepresentation),
        ["GET_api_config_v1_anomalyDetection_metricEvents_d3baaaed-3441-4931-bf24-25c4e12e137f.json"] = Read(C1.MetricEvent),
        ["GET_api_config_v1_anomalyDetection_metricEvents_ruxit_python_rabbitmq_node_status_node_failed.json"] = Read(C1.MetricEvent),
        ["GET_api_config_v1_autoTags_403e033b-7324-4bfe-bef1-b3f367de42f2.json"] = Read(C1.AutoTag),
        ["GET_api_config_v1_autoTags_76f44b03d6ff371.json"] = Read(C1.ValuesPageEntityShortRepresentation),
        ["GET_api_config_v1_extensions_76f44b03d6ff371.json"] = Read(C1.ExtensionsPageExtensionDto),
        ["GET_api_config_v1_extensions_activeGateExtensionModules.json"] = Read(C1.ValuesPageEntityShortRepresentation),
        ["GET_api_config_v1_extensions_custom_python_citrixAgent.json"] = Read(C1.Extension),
        ["GET_api_config_v1_extensions_custom_python_citrixAgent_global.json"] = Read(C1.GlobalExtensionConfiguration),
        ["GET_api_config_v1_extensions_custom_remote_python_salesforce_eventstream_instances_5649014104314746667.json"] = Read(C1.ExtensionConfigurationDto),
        ["GET_api_config_v1_extensions_custom_remote_python_salesforce_eventstream_states.json"] = Read(C1.StatesPageExtensionState),
        ["GET_api_config_v1_hostgroups_HOST_GROUP-ABC123DEF456GHI7.json"] = Read(C1.OneAgentHostGroupConfig),
        ["GET_api_config_v1_hostgroups_HOST_GROUP-ABC123DEF456GHI7_autoupdate.json"] = Read(C1.HostGroupAutoUpdateConfig),
        ["GET_api_config_v1_hosts_HOST-abcd123457.json"] = Read(C1.HostConfig),
        ["GET_api_config_v1_hosts_HOST-abcd123457_autoupdate.json"] = Read(C1.HostAutoUpdateConfig),
        ["GET_api_config_v1_hosts_HOST-abcd123457_monitoring.json"] = Read(C1.MonitoringConfig),
        ["GET_api_config_v1_hosts_HOST-abcd123457_technologies.json"] = Read(C1.TechMonitoringList),
        ["GET_api_config_v1_hosts_autoupdate.json"] = Read(C1.EnvironmentAutoUpdateConfig),
        ["GET_api_config_v1_maintenanceWindows.json"] = Read(C1.ValuesPageMaintenanceWindowStub),
        ["GET_api_config_v1_maintenanceWindows_b6376a12-0b82-4069-9a41-0e55ef9a1f44.json"] = Read(C1.MaintenanceWindow),
        ["GET_api_config_v1_managementZones_6507829326603756920.json"] = Read(C1.ManagementZone),
        ["GET_api_config_v1_managementZones_76f44b03d6ff371.json"] = Read(C1.ValuesPageEntityShortRepresentation),
        ["GET_api_config_v1_notifications.json"] = Read(C1.ValuesPageNotificationConfigStub),
        ["GET_api_config_v1_notifications_0d06c889-4cea-4b45-aefa-a277790e784d.json"] = Read(C1.NotificationConfig),
        ["GET_api_config_v1_technologies.json"] = Read(C1.TechMonitoringList),
        ["GET_api_v1_deployment_boshrelease_agent_unix_version_1_215_159_20210428-145534_checksum_fad478b86718411.json"] = Read(E1.BoshReleaseChecksum),
        ["GET_api_v1_deployment_boshrelease_versions_unix.json"] = Read(E1.BoshReleaseAvailableVersions),
        ["GET_api_v1_deployment_installer_agent_connectioninfo_5cfedcf2b045507.json"] = Read(E1.ConnectionInfo),
        ["GET_api_v1_deployment_installer_agent_unix_paas_latest_metainfo_162a156059a3150.json"] = Read(E1.InstallerMetaInfoDto),
        ["GET_api_v1_deployment_installer_agent_versions_unix_paas_37c730b12310340.json"] = Read(E1.AgentInstallerVersions),
        ["GET_api_v1_deployment_installer_gateway_connectioninfo_5e7bba15048d70e.json"] = Read(E1.ActiveGateConnectionInfo),
        ["GET_api_v1_deployment_installer_gateway_versions_unix.json"] = Read(E1.ActiveGateInstallerVersions),
        ["GET_api_v1_deployment_lambda_agent_latest.json"] = Read(E1.LatestLambdaLayerNames),
        ["GET_api_v1_entity_infrastructure_hosts_2c7c3f4daf2bc97.json"] = Read(E1.IReadOnlyListSmartscapeHost),
        ["GET_api_v1_entity_infrastructure_hosts_eb6d39453f5207d.json"] = Read(E1.IReadOnlyListSmartscapeHost),
        ["GET_api_v1_synthetic_monitors_5a712d431f0dc23.json"] = Read(E1.MonitorsPageMonitorCollectionElement),
        ["GET_api_v1_synthetic_monitors_SYNTHETIC_TEST-7639A3AED66940FA.json"] = Read(E1.SyntheticMonitor),
        ["GET_api_v2_activeGates_-1556499193_updateJobs_5b76ac60bd217e9.json"] = Read(E2.UpdateJobList),
        ["GET_api_v2_activeGates_1513404008_autoUpdate.json"] = Read(E2.ActiveGateAutoUpdateConfig),
        ["GET_api_v2_activeGates_autoUpdate.json"] = Read(E2.ActiveGateGlobalAutoUpdateConfig),
        ["GET_api_v2_activeGates_remoteConfigurationManagement_2e5fcbd2c8d0e63.json"] = Read(E2.JobsPageRemoteConfigurationManagementJobSummary),
        ["GET_api_v2_activeGates_remoteConfigurationManagement_7974003406714390819.json"] = Read(E2.RemoteConfigurationManagementJob),
        ["GET_api_v2_activeGates_remoteConfigurationManagement_current.json"] = Read(E2.RemoteConfigurationManagementJob),
        ["GET_api_v2_activeGates_remoteConfigurationManagement_preview_4cfaf0a9b26d2dd.json"] = Read(E2.PreviewsPageRemoteConfigurationManagementJobPreview),
        ["GET_api_v2_activeGates_updateJobs_5b76ac60bd217e9.json"] = Read(E2.AllUpdateJobsPageUpdateJobList),
        ["GET_api_v2_apiTokens_ca4f773d77d3bb7.json"] = Read(E2.ApiTokensPageApiToken),
        ["GET_api_v2_auditlogs_162100314800090003.json"] = Read(E2.AuditLogEntry),
        ["GET_api_v2_auditlogs_cc1c21092884f6e.json"] = Read(E2.AuditLogsPageAuditLogEntry),
        ["GET_api_v2_credentials_5ff15d91dcae2f9.json"] = Read(E2.CredentialsPageCredentialsResponseElement),
        ["GET_api_v2_credentials_CREDENTIALS_VAULT-123.json"] = Read(E2.CredentialsResponseElement),
        ["GET_api_v2_entities_64b5e3b6872892e.json"] = Read(E2.EntitiesPageEntity),
        ["GET_api_v2_entities_HOST-82F576674F19AC16_eeb2d99e8563a18.json"] = Read(E2.Entity),
        ["GET_api_v2_entityTypes_DISK.json"] = Read(E2.EntityType),
        ["GET_api_v2_entityTypes_e0d8c23ec365525.json"] = Read(E2.TypesPageEntityType),
        ["GET_api_v2_eventProperties.json"] = Read(E2.EventPropertiesPageEventPropertyDetails),
        ["GET_api_v2_eventProperties_dt_event_description.json"] = Read(E2.EventPropertyDetails),
        ["GET_api_v2_eventTypes_3540f77a223c618.json"] = Read(E2.EventTypeInfosPageEventTypeInfo),
        ["GET_api_v2_eventTypes_APPLICATION_OVERLOAD_PREVENTION.json"] = Read(E2.EventTypeInfo),
        ["GET_api_v2_events_4578933396576863909_1631255744265.json"] = Read(E2.Event),
        ["GET_api_v2_events_92a68db488c79f5.json"] = Read(E2.EventsPageEvent),
        ["GET_api_v2_extensions_094e243469d892d.json"] = Read(E2.ExtensionsPageMinimalExtension),
        ["GET_api_v2_extensions_1b00aa5e4518062.json"] = Read(E2.ExtensionsPageMinimalExtension),
        ["GET_api_v2_extensions_com_dynatrace_extension_snmp-generic.json"] = Read(E2.ExtensionsPageMinimalExtension),
        ["GET_api_v2_extensions_com_dynatrace_extension_snmp-generic_0_2_5.json"] = Read(E2.Extension),
        ["GET_api_v2_extensions_ibmmq_environmentConfiguration.json"] = Read(E2.ExtensionEnvironmentConfigurationVersion),
        ["GET_api_v2_logs_export_8b3579556e13525.json"] = Read(E2.ResultsPageLogRecord),
        ["GET_api_v2_metrics_b9525a59df51eee.json"] = Read(E2.MetricsPageMetricDescriptor),
        ["GET_api_v2_metrics_builtin_host_cpu_idle.json"] = Read(E2.MetricDescriptor),
        ["GET_api_v2_metrics_c1510d03fd2e55e.json"] = Read(E2.MetricsPageMetricDescriptor),
        ["GET_api_v2_metrics_c2452ee3448e535.json"] = Read(E2.MetricsPageMetricDescriptor),
        ["GET_api_v2_metrics_query_0f81e686e69f013.json"] = Read(E2.ResultPageMetricSeriesCollection),
        ["GET_api_v2_metrics_query_3b31d1b7859b9a7.json"] = Read(E2.ResultPageMetricSeriesCollection),
        ["GET_api_v2_metrics_query_4fa21773411125d.json"] = Read(E2.ResultPageMetricSeriesCollection),
        ["GET_api_v2_networkZones.json"] = Read(E2.NetworkZonesPageNetworkZone),
        ["GET_api_v2_networkZones_default.json"] = Read(E2.NetworkZone),
        ["GET_api_v2_networkZonesdefault.json"] = Read(E2.NetworkZone),
        ["GET_api_v2_oneagents_remoteConfigurationManagement_2e5fcbd2c8d0e63.json"] = Read(E2.JobsPageRemoteConfigurationManagementJobSummary),
        ["GET_api_v2_oneagents_remoteConfigurationManagement_7974003406714390819.json"] = Read(E2.RemoteConfigurationManagementJob),
        ["GET_api_v2_oneagents_remoteConfigurationManagement_current.json"] = Read(E2.RemoteConfigurationManagementJob),
        ["GET_api_v2_oneagents_remoteConfigurationManagement_preview_4cfaf0a9b26d2dd.json"] = Read(E2.PreviewsPageRemoteConfigurationManagementJobPreview),
        ["GET_api_v2_problems_-1719139739592062093_1623004451641V2_8913ec9c57d7960.json"] = Read(E2.Problem),
        ["GET_api_v2_problems_-1719139739592062093_1623004451641V2_comments_-7228967546616810529_1623004451641.json"] = Read(E2.Comment),
        ["GET_api_v2_problems_-1719139739592062093_1623004451641V2_comments_0fe92b50cb1bdcb.json"] = Read(E2.Comment),
        ["GET_api_v2_problems_-1719139739592062093_1623004451641V2_comments_adba23bf24edbcc.json"] = Read(E2.CommentsPageComment),
        ["GET_api_v2_problems_0d7ed4db1cd91c2.json"] = Read(E2.ProblemsPageProblem),
        ["GET_api_v2_securityProblems.json"] = Read(E2.SecurityProblemsPageSecurityProblem),
        ["GET_api_v2_securityProblems_12544152654387159360.json"] = Read(E2.SecurityProblem),
        ["GET_api_v2_securityProblems_12544152654387159360_events.json"] = Read(E2.EventsPageSecurityProblemEvent),
        ["GET_api_v2_securityProblems_12544152654387159360_remediationItems.json"] = Read(E2.RemediationItemList),
        ["GET_api_v2_securityProblems_12544152654387159360_remediationItems_ri-1.json"] = Read(E2.RemediationItem),
        ["GET_api_v2_securityProblems_12544152654387159360_remediationItems_ri-1_remediationProgressEntities.json"] = Read(E2.RemediationProgressEntityList),
        ["GET_api_v2_securityProblems_12544152654387159360_remediationItems_ri_1.json"] = Read(E2.RemediationItem),
        ["GET_api_v2_securityProblems_12544152654387159360_remediationItems_ri_1_remediationProgressEntities.json"] = Read(E2.RemediationProgressEntityList),
        ["GET_api_v2_securityProblems_12544152654387159360_vulnerableFunctions.json"] = Read(E2.VulnerableFunctionsContainer),
        ["GET_api_v2_settings_managementZones_MANAGEMENT-ZONE-SETTING-ID.json"] = Read(E2.ManagementZoneDetails),
        ["GET_api_v2_settings_objects_accb155250dbcbb.json"] = Read(E2.ItemsPageSettingsObject),
        ["GET_api_v2_settings_objects_vu9U3hXa3q0AAAABACdidWlsdGluOmFub21hbHktZGV0ZWN0aW9uLm1ldHJpYy1ldmVudHMABnRlbmFudAAGdGVuYW50ACRiYmYzZWNhNy0zMmZmLTM2ZTEtOTFiOS05Y2QxZjE3OTc0YjC-71TeFdrerQ.json"] = Read(E2.SettingsObject),
        ["GET_api_v2_settings_schemas.json"] = Read(E2.ItemsPageSchemaStub),
        ["GET_api_v2_slo_711a4ada1bbd672.json"] = Read(E2.SloPageSlo),
        ["GET_api_v2_slo_88991da4-be17-3d57-aada-cfb3977767f4_a3b5130244d7cfb.json"] = Read(E2.Slo),
        ["GET_api_v2_synthetic_monitors.json"] = Read(E2.MonitorsPageSyntheticMonitorSummary),
        ["GET_api_v2_synthetic_monitors_MULTIPROTOCOL_MONITOR-63653CB579F573D1.json"] = Read(E2.SyntheticMonitor),
        ["GET_api_v2_synthetic_monitors_SYNTHETIC_TEST-3724112C5023ADB4.json"] = Read(E2.SyntheticMonitor),
        ["GET_api_v2_tags_3d3d3b0ff3c48c2.json"] = Read(E2.TagsPageMeTag),
        ["GETapi_v2_-1719139739592062093_1623004451641V2_comments_adba23bf24edbcc.json"] = Read(E2.CommentsPageComment),
        ["POST_api_config_v1_alertingProfiles_615cf1488e623d7.json"] = Read(C1.EntityShortRepresentation),
        ["POST_api_config_v1_maintenanceWindows_b701f87f95f4e57.json"] = Read(C1.MaintenanceWindowCreated),
        ["POST_api_config_v1_managementZones_7942f5740137a74.json"] = Read(C1.EntityShortRepresentation),
        ["POST_api_v2_activeGates_remoteConfigurationManagement_4cfaf0a9b26d2dd.json"] = Read(E2.RemoteConfigurationManagementJob),
        ["POST_api_v2_activeGates_remoteConfigurationManagement_validator_4cfaf0a9b26d2dd.json"] = NoResult,
        ["POST_api_v2_credentials_d6a6f433eeff0dc.json"] = Read(E2.CredentialsId),
        ["POST_api_v2_events_ingest_3dfc47521cd78f3.json"] = Read(E2.JsonElement),
        ["POST_api_v2_metrics_ingest.json"] = Read(E2.JsonElement),
        ["POST_api_v2_oneagents_remoteConfigurationManagement_4cfaf0a9b26d2dd.json"] = Read(E2.RemoteConfigurationManagementJob),
        ["POST_api_v2_oneagents_remoteConfigurationManagement_validator_4cfaf0a9b26d2dd.json"] = NoResult,
        ["POST_api_v2_problems_-1719139739592062093_1623004451641V2_close_91e97b2b99926eb.json"] = Read(E2.ProblemCloseResult),
        ["POST_api_v2_securityProblems_12544152654387159360_mute.json"] = NoResult,
        ["POST_api_v2_securityProblems_12544152654387159360_remediationItems_mute.json"] = Read(E2.BulkMuteResponse),
        ["POST_api_v2_securityProblems_12544152654387159360_remediationItems_trackingLinks.json"] = NoResult,
        ["POST_api_v2_securityProblems_12544152654387159360_remediationItems_unmute.json"] = Read(E2.BulkMuteResponse),
        ["POST_api_v2_securityProblems_12544152654387159360_unmute.json"] = NoResult,
        ["POST_api_v2_securityProblems_mute.json"] = Read(E2.BulkMuteResponse),
        ["POST_api_v2_securityProblems_unmute.json"] = Read(E2.BulkMuteResponse),
        ["POST_api_v2_settings_objects_48f5d7ab33b29d3.json"] = Read(E2.IReadOnlyListJsonElement),
        ["POST_api_v2_synthetic_monitors_0086c5a16efc6ec.json"] = Read(E2.MonitorEntityId),
        ["POST_api_v2_tags_4f8375bfcb42058.json"] = Read(E2.AddedEntityTags),
        ["POST_api_v2_tags_fe7d869df4dac8b.json"] = Read(E2.AddedEntityTags),
        ["POST_api_v2_tenantTokenRotation_cancel.json"] = Read(E2.TenantTokenConfig),
        ["POST_api_v2_tenantTokenRotation_finish.json"] = Read(E2.TenantTokenConfig),
        ["POST_api_v2_tenantTokenRotation_start.json"] = Read(E2.TenantTokenConfig),
        ["PUT_api_v2_credentials_CREDENTIALS_VAULT-123_cb9cb7fe737e1e6.json"] = Read(E2.CredentialsId),
        ["PUT_api_v2_securityProblems_12544152654387159360_remediationItems_ri-1_muteState.json"] = NoResult,
        ["PUT_api_v2_securityProblems_12544152654387159360_remediationItems_ri_1_muteState.json"] = NoResult,
        ["PUT_api_v2_settings_objects_vu9U3hXa3q0AAAABACdidWlsdGluOmFub21hbHktZGV0ZWN0aW9uLm1ldHJpYy1ldmVudHMABnRlbmFudAAGdGVuYW50ACRiYmYzZWNhNy0zMmZmLTM2ZTEtOTFiOS05Y2QxZjE3OTc0YjC-71TeFdrerQ_193f82b398660c4.json"] = NoResult,
        ["PUT_api_v2_synthetic_monitors_MULTIPROTOCOL_MONITOR-63653CB579F573D1_93e0ff5a3ec143b.json"] = NoResult,
    };

    private static ConfigurationV1JsonContext C1 => ConfigurationV1JsonContext.Default;

    private static EnvironmentV1JsonContext E1 => EnvironmentV1JsonContext.Default;

    private static EnvironmentV2JsonContext E2 => EnvironmentV2JsonContext.Default;

    private static Deserializer NoResult => ValidJsonOrEmpty;

    private static object? ValidJsonOrEmpty(string json)
    {
        if (!string.IsNullOrWhiteSpace(json))
        {
            using var document = JsonDocument.Parse(json);
        }

        return null;
    }

    private static Deserializer Read<T>(JsonTypeInfo<T> typeInfo)
        => json => JsonSerializer.Deserialize(json, typeInfo) ?? throw new JsonException($"The fixture deserialized to null as {typeof(T).Name}.");
}

using Dynatrace.Api.Client.Internal.Http;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>
/// Configuration API v1 (<c>/api/config/v1</c>), available with an access token only. Get it from
/// <see cref="DynatraceEnvironmentClient.ConfigurationV1"/>.
/// </summary>
public sealed class ConfigurationV1Client
{
    internal ConfigurationV1Client(DynatraceTransport transport)
    {
        AlertingProfiles = new AlertingProfilesClient(transport);
        ProcessGroupAnomalyDetection = new ProcessGroupAnomalyDetectionClient(transport);
        MetricEvents = new MetricEventsClient(transport);
        AutoTags = new AutoTagsClient(transport);
        ManagementZones = new ManagementZonesClient(transport);
        Dashboards = new DashboardsClient(transport);
        Extensions = new ExtensionsClient(transport);
        GeographicRegions = new GeographicRegionsClient(transport);
        Notifications = new NotificationsClient(transport);
        MaintenanceWindows = new MaintenanceWindowsClient(transport);
        OneAgent = new OneAgentClient(transport);
        Plugins = new PluginsClient(transport);
    }

    /// <summary>Gets alerting profile operations.</summary>
    public AlertingProfilesClient AlertingProfiles { get; }

    /// <summary>Gets process group anomaly detection operations.</summary>
    public ProcessGroupAnomalyDetectionClient ProcessGroupAnomalyDetection { get; }

    /// <summary>Gets metric event operations.</summary>
    public MetricEventsClient MetricEvents { get; }

    /// <summary>Gets auto tag operations.</summary>
    public AutoTagsClient AutoTags { get; }

    /// <summary>Gets management zone operations.</summary>
    public ManagementZonesClient ManagementZones { get; }

    /// <summary>Gets dashboard operations.</summary>
    public DashboardsClient Dashboards { get; }

    /// <summary>Gets extension operations.</summary>
    public ExtensionsClient Extensions { get; }

    /// <summary>Gets geographic region IP address mapping operations.</summary>
    public GeographicRegionsClient GeographicRegions { get; }

    /// <summary>Gets problem notification operations.</summary>
    public NotificationsClient Notifications { get; }

    /// <summary>Gets maintenance window operations.</summary>
    public MaintenanceWindowsClient MaintenanceWindows { get; }

    /// <summary>Gets OneAgent configuration operations (environment-wide, host groups, hosts).</summary>
    public OneAgentClient OneAgent { get; }

    /// <summary>Gets plugin operations.</summary>
    public PluginsClient Plugins { get; }
}

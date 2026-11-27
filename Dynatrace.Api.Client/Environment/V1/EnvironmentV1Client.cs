using Dynatrace.Api.Client.Internal.Http;

namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>
/// Environment API v1 (<c>/api/v1</c>), available with an access token only. Get it from
/// <see cref="DynatraceEnvironmentClient.EnvironmentV1"/>.
/// </summary>
public sealed class EnvironmentV1Client
{
    internal EnvironmentV1Client(DynatraceTransport transport)
    {
        ClusterTime = new ClusterTimeClient(transport);
        CustomDevices = new CustomDevicesClient(transport);
        Deployment = new DeploymentClient(transport);
        Events = new EventsClient(transport);
        OneAgents = new OneAgentsClient(transport);
        SmartscapeHosts = new SmartscapeHostsClient(transport);
        SyntheticMonitors = new SyntheticMonitorsClient(transport);
        ThirdPartySynthetic = new ThirdPartySyntheticClient(transport);
        Timeseries = new TimeseriesClient(transport);
    }

    /// <summary>Gets cluster time operations.</summary>
    public ClusterTimeClient ClusterTime { get; }

    /// <summary>Gets custom device push operations.</summary>
    public CustomDevicesClient CustomDevices { get; }

    /// <summary>Gets deployment operations (installers, connection information, downloads).</summary>
    public DeploymentClient Deployment { get; }

    /// <summary>Gets event operations.</summary>
    public EventsClient Events { get; }

    /// <summary>Gets OneAgent-on-host operations.</summary>
    public OneAgentsClient OneAgents { get; }

    /// <summary>Gets Smartscape host operations.</summary>
    public SmartscapeHostsClient SmartscapeHosts { get; }

    /// <summary>Gets synthetic monitor operations.</summary>
    public SyntheticMonitorsClient SyntheticMonitors { get; }

    /// <summary>Gets third-party synthetic operations.</summary>
    public ThirdPartySyntheticClient ThirdPartySynthetic { get; }

    /// <summary>Gets custom metric registration operations.</summary>
    public TimeseriesClient Timeseries { get; }
}

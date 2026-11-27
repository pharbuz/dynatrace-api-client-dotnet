using Dynatrace.Api.Client.Internal.Http;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>
/// Environment API v2 (<c>/api/v2</c>), available with an access token or OAuth credentials. Get it from
/// <see cref="DynatraceEnvironmentClient.EnvironmentV2"/>.
/// </summary>
public sealed class EnvironmentV2Client
{
    internal EnvironmentV2Client(DynatraceTransport transport)
    {
        ActiveGates = new ActiveGatesClient(transport);
        ActiveGateAutoUpdateConfiguration = new ActiveGateAutoUpdateConfigurationClient(transport);
        ActiveGateAutoUpdateJobs = new ActiveGateAutoUpdateJobsClient(transport);
        ActiveGatesRemoteConfiguration = new RemoteConfigurationClient(transport, "activeGates");
        AuditLogs = new AuditLogsClient(transport);
        CredentialVault = new CredentialVaultClient(transport);
        CustomTags = new CustomTagsClient(transport);
        Entities = new EntitiesClient(transport);
        Events = new EventsClient(transport);
        Extensions = new ExtensionsClient(transport);
        Hub = new HubClient(transport);
        Logs = new LogsClient(transport);
        ManagementZones = new ManagementZonesClient(transport);
        Metrics = new MetricsClient(transport);
        MonitoringState = new MonitoringStateClient(transport);
        NetworkZones = new NetworkZonesClient(transport);
        OneAgentsRemoteConfiguration = new RemoteConfigurationClient(transport, "oneagents");
        Problems = new ProblemsClient(transport);
        SecurityProblems = new SecurityProblemsClient(transport);
        Settings = new SettingsClient(transport);
        Slos = new SlosClient(transport);
        SyntheticMonitors = new SyntheticMonitorsClient(transport);
        ApiTokens = new ApiTokensClient(transport);
        TenantTokens = new TenantTokensClient(transport);
    }

    /// <summary>Gets ActiveGate operations.</summary>
    public ActiveGatesClient ActiveGates { get; }

    /// <summary>Gets ActiveGate auto-update configuration operations.</summary>
    public ActiveGateAutoUpdateConfigurationClient ActiveGateAutoUpdateConfiguration { get; }

    /// <summary>Gets ActiveGate update job operations.</summary>
    public ActiveGateAutoUpdateJobsClient ActiveGateAutoUpdateJobs { get; }

    /// <summary>Gets ActiveGate remote configuration operations.</summary>
    public RemoteConfigurationClient ActiveGatesRemoteConfiguration { get; }

    /// <summary>Gets audit log operations.</summary>
    public AuditLogsClient AuditLogs { get; }

    /// <summary>Gets credential vault operations.</summary>
    public CredentialVaultClient CredentialVault { get; }

    /// <summary>Gets custom tag operations.</summary>
    public CustomTagsClient CustomTags { get; }

    /// <summary>Gets monitored entity operations.</summary>
    public EntitiesClient Entities { get; }

    /// <summary>Gets event operations.</summary>
    public EventsClient Events { get; }

    /// <summary>Gets Extensions 2.0 operations.</summary>
    public ExtensionsClient Extensions { get; }

    /// <summary>Gets Hub operations.</summary>
    public HubClient Hub { get; }

    /// <summary>Gets log operations.</summary>
    public LogsClient Logs { get; }

    /// <summary>Gets management zone (settings) operations.</summary>
    public ManagementZonesClient ManagementZones { get; }

    /// <summary>Gets metric operations.</summary>
    public MetricsClient Metrics { get; }

    /// <summary>Gets monitoring state operations.</summary>
    public MonitoringStateClient MonitoringState { get; }

    /// <summary>Gets network zone operations.</summary>
    public NetworkZonesClient NetworkZones { get; }

    /// <summary>Gets OneAgent remote configuration operations.</summary>
    public RemoteConfigurationClient OneAgentsRemoteConfiguration { get; }

    /// <summary>Gets problem operations.</summary>
    public ProblemsClient Problems { get; }

    /// <summary>Gets security problem operations.</summary>
    public SecurityProblemsClient SecurityProblems { get; }

    /// <summary>Gets Settings 2.0 operations.</summary>
    public SettingsClient Settings { get; }

    /// <summary>Gets SLO operations.</summary>
    public SlosClient Slos { get; }

    /// <summary>Gets synthetic monitor operations.</summary>
    public SyntheticMonitorsClient SyntheticMonitors { get; }

    /// <summary>Gets API token operations.</summary>
    public ApiTokensClient ApiTokens { get; }

    /// <summary>Gets tenant token rotation operations.</summary>
    public TenantTokensClient TenantTokens { get; }
}

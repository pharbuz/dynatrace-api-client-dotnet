namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>Values of the <c>AutoUpdate</c> enumeration.</summary>
public static class AutoUpdateValues
{
    /// <summary><c>ENABLED</c>.</summary>
    public const string Enabled = "ENABLED";

    /// <summary><c>DISABLED</c>.</summary>
    public const string Disabled = "DISABLED";
}

/// <summary>Values of the <c>AvailabilityState</c> enumeration.</summary>
public static class AvailabilityStateValues
{
    /// <summary><c>MONITORED</c>.</summary>
    public const string Monitored = "MONITORED";

    /// <summary><c>UNMONITORED</c>.</summary>
    public const string Unmonitored = "UNMONITORED";

    /// <summary><c>CRASHED</c>.</summary>
    public const string Crashed = "CRASHED";

    /// <summary><c>LOST</c>.</summary>
    public const string Lost = "LOST";

    /// <summary><c>PRE_MONITORED</c>.</summary>
    public const string PreMonitored = "PRE_MONITORED";

    /// <summary><c>SHUTDOWN</c>.</summary>
    public const string Shutdown = "SHUTDOWN";

    /// <summary><c>UNEXPECTED_SHUTDOWN</c>.</summary>
    public const string UnexpectedShutdown = "UNEXPECTED_SHUTDOWN";

    /// <summary><c>UNKNOWN</c>.</summary>
    public const string Unknown = "UNKNOWN";
}

/// <summary>Values of the <c>ConfiguredMonitoringMode</c> enumeration.</summary>
public static class ConfiguredMonitoringModeValues
{
    /// <summary><c>CLOUD_INFRASTRUCTURE</c>.</summary>
    public const string CloudInfrastructure = "CLOUD_INFRASTRUCTURE";

    /// <summary><c>DISCOVERY</c>.</summary>
    public const string Discovery = "DISCOVERY";

    /// <summary><c>FULL_STACK</c>.</summary>
    public const string FullStack = "FULL_STACK";
}

/// <summary>Values of the <c>CreatedFrom</c> enumeration.</summary>
public static class CreatedFromValues
{
    /// <summary><c>API</c>.</summary>
    public const string Api = "API";

    /// <summary><c>GUI</c>.</summary>
    public const string Gui = "GUI";
}

/// <summary>Values of the <c>DetailedAvailabilityState</c> enumeration.</summary>
public static class DetailedAvailabilityStateValues
{
    /// <summary><c>CRASHED_FAILURE</c>.</summary>
    public const string CrashedFailure = "CRASHED_FAILURE";

    /// <summary><c>CRASHED_UNKNOWN</c>.</summary>
    public const string CrashedUnknown = "CRASHED_UNKNOWN";

    /// <summary><c>LOST_AGENT_UPGRADE_FAILED</c>.</summary>
    public const string LostAgentUpgradeFailed = "LOST_AGENT_UPGRADE_FAILED";

    /// <summary><c>LOST_CONNECTION</c>.</summary>
    public const string LostConnection = "LOST_CONNECTION";

    /// <summary><c>LOST_UNKNOWN</c>.</summary>
    public const string LostUnknown = "LOST_UNKNOWN";

    /// <summary><c>MONITORED</c>.</summary>
    public const string Monitored = "MONITORED";

    /// <summary><c>MONITORED_AGENT_ENABLED</c>.</summary>
    public const string MonitoredAgentEnabled = "MONITORED_AGENT_ENABLED";

    /// <summary><c>MONITORED_AGENT_REGISTERED</c>.</summary>
    public const string MonitoredAgentRegistered = "MONITORED_AGENT_REGISTERED";

    /// <summary><c>MONITORED_AGENT_UPGRADE_STARTED</c>.</summary>
    public const string MonitoredAgentUpgradeStarted = "MONITORED_AGENT_UPGRADE_STARTED";

    /// <summary><c>MONITORED_AGENT_VERSION_ACCEPTED</c>.</summary>
    public const string MonitoredAgentVersionAccepted = "MONITORED_AGENT_VERSION_ACCEPTED";

    /// <summary><c>MONITORED_ENABLED</c>.</summary>
    public const string MonitoredEnabled = "MONITORED_ENABLED";

    /// <summary><c>PRE_MONITORED</c>.</summary>
    public const string PreMonitored = "PRE_MONITORED";

    /// <summary><c>SHUTDOWN_AGENT_LOST</c>.</summary>
    public const string ShutdownAgentLost = "SHUTDOWN_AGENT_LOST";

    /// <summary><c>SHUTDOWN_GRACEFUL</c>.</summary>
    public const string ShutdownGraceful = "SHUTDOWN_GRACEFUL";

    /// <summary><c>SHUTDOWN_K8S_NODE_SHUTDOWN</c>.</summary>
    public const string ShutdownK8sNodeShutdown = "SHUTDOWN_K8S_NODE_SHUTDOWN";

    /// <summary><c>SHUTDOWN_SPOT_INSTANCE</c>.</summary>
    public const string ShutdownSpotInstance = "SHUTDOWN_SPOT_INSTANCE";

    /// <summary><c>SHUTDOWN_STOPPED</c>.</summary>
    public const string ShutdownStopped = "SHUTDOWN_STOPPED";

    /// <summary><c>SHUTDOWN_UNKNOWN</c>.</summary>
    public const string ShutdownUnknown = "SHUTDOWN_UNKNOWN";

    /// <summary><c>SHUTDOWN_UNKNOWN_UNEXPECTED</c>.</summary>
    public const string ShutdownUnknownUnexpected = "SHUTDOWN_UNKNOWN_UNEXPECTED";

    /// <summary><c>UNKNOWN</c>.</summary>
    public const string Unknown = "UNKNOWN";

    /// <summary><c>UNMONITORED_AGENT_DISABLED</c>.</summary>
    public const string UnmonitoredAgentDisabled = "UNMONITORED_AGENT_DISABLED";

    /// <summary><c>UNMONITORED_AGENT_LOST</c>.</summary>
    public const string UnmonitoredAgentLost = "UNMONITORED_AGENT_LOST";

    /// <summary><c>UNMONITORED_AGENT_MIGRATED</c>.</summary>
    public const string UnmonitoredAgentMigrated = "UNMONITORED_AGENT_MIGRATED";

    /// <summary><c>UNMONITORED_AGENT_RESTART_TRIGGERED</c>.</summary>
    public const string UnmonitoredAgentRestartTriggered = "UNMONITORED_AGENT_RESTART_TRIGGERED";

    /// <summary><c>UNMONITORED_AGENT_STOPPED</c>.</summary>
    public const string UnmonitoredAgentStopped = "UNMONITORED_AGENT_STOPPED";

    /// <summary><c>UNMONITORED_AGENT_UNINSTALLED</c>.</summary>
    public const string UnmonitoredAgentUninstalled = "UNMONITORED_AGENT_UNINSTALLED";

    /// <summary><c>UNMONITORED_AGENT_UNREGISTERED</c>.</summary>
    public const string UnmonitoredAgentUnregistered = "UNMONITORED_AGENT_UNREGISTERED";

    /// <summary><c>UNMONITORED_AGENT_UPGRADE_FAILED</c>.</summary>
    public const string UnmonitoredAgentUpgradeFailed = "UNMONITORED_AGENT_UPGRADE_FAILED";

    /// <summary><c>UNMONITORED_AGENT_VERSION_REJECTED</c>.</summary>
    public const string UnmonitoredAgentVersionRejected = "UNMONITORED_AGENT_VERSION_REJECTED";

    /// <summary><c>UNMONITORED_DISABLED</c>.</summary>
    public const string UnmonitoredDisabled = "UNMONITORED_DISABLED";

    /// <summary><c>UNMONITORED_ID_CHANGED</c>.</summary>
    public const string UnmonitoredIdChanged = "UNMONITORED_ID_CHANGED";

    /// <summary><c>UNMONITORED_TERMINATED</c>.</summary>
    public const string UnmonitoredTerminated = "UNMONITORED_TERMINATED";

    /// <summary><c>UNMONITORED_UNKNOWN</c>.</summary>
    public const string UnmonitoredUnknown = "UNMONITORED_UNKNOWN";
}

/// <summary>Values of the <c>LoadingTimeThresholdType</c> enumeration.</summary>
public static class LoadingTimeThresholdTypeValues
{
    /// <summary><c>ACTION</c>.</summary>
    public const string Action = "ACTION";

    /// <summary><c>TOTAL</c>.</summary>
    public const string Total = "TOTAL";
}

/// <summary>Values of the <c>ModuleType</c> enumeration.</summary>
public static class ModuleTypeValues
{
    /// <summary><c>APACHE</c>.</summary>
    public const string Apache = "APACHE";

    /// <summary><c>DOT_NET</c>.</summary>
    public const string DotNet = "DOT_NET";

    /// <summary><c>DUMPPROC</c>.</summary>
    public const string Dumpproc = "DUMPPROC";

    /// <summary><c>GO</c>.</summary>
    public const string Go = "GO";

    /// <summary><c>IBM_INTEGRATION_BUS</c>.</summary>
    public const string IbmIntegrationBus = "IBM_INTEGRATION_BUS";

    /// <summary><c>IIS</c>.</summary>
    public const string Iis = "IIS";

    /// <summary><c>JAVA</c>.</summary>
    public const string Java = "JAVA";

    /// <summary><c>LOG_ANALYTICS</c>.</summary>
    public const string LogAnalytics = "LOG_ANALYTICS";

    /// <summary><c>NETTRACER</c>.</summary>
    public const string Nettracer = "NETTRACER";

    /// <summary><c>NETWORK</c>.</summary>
    public const string Network = "NETWORK";

    /// <summary><c>NGINX</c>.</summary>
    public const string Nginx = "NGINX";

    /// <summary><c>NODE_JS</c>.</summary>
    public const string NodeJs = "NODE_JS";

    /// <summary><c>OPENTRACINGNATIVE</c>.</summary>
    public const string Opentracingnative = "OPENTRACINGNATIVE";

    /// <summary><c>PHP</c>.</summary>
    public const string Php = "PHP";

    /// <summary><c>PROCESS</c>.</summary>
    public const string Process = "PROCESS";

    /// <summary><c>PYTHON</c>.</summary>
    public const string Python = "PYTHON";

    /// <summary><c>RUBY</c>.</summary>
    public const string Ruby = "RUBY";

    /// <summary><c>SDK</c>.</summary>
    public const string Sdk = "SDK";

    /// <summary><c>UPDATER</c>.</summary>
    public const string Updater = "UPDATER";

    /// <summary><c>VARNISH</c>.</summary>
    public const string Varnish = "VARNISH";

    /// <summary><c>Z_OS</c>.</summary>
    public const string ZOs = "Z_OS";
}

/// <summary>Values of the <c>MonitorType</c> enumeration.</summary>
public static class MonitorTypeValues
{
    /// <summary><c>BROWSER</c>.</summary>
    public const string Browser = "BROWSER";

    /// <summary><c>HTTP</c>.</summary>
    public const string Http = "HTTP";
}

/// <summary>Values of the <c>MonitoringMode</c> enumeration.</summary>
public static class MonitoringModeValues
{
    /// <summary><c>FULL_STACK</c>.</summary>
    public const string FullStack = "FULL_STACK";

    /// <summary><c>INFRASTRUCTURE</c>.</summary>
    public const string Infrastructure = "INFRASTRUCTURE";

    /// <summary><c>OFF</c>.</summary>
    public const string Off = "OFF";
}

/// <summary>Values of the <c>MonitoringType</c> enumeration.</summary>
public static class MonitoringTypeValues
{
    /// <summary><c>CLOUD_INFRASTRUCTURE</c>.</summary>
    public const string CloudInfrastructure = "CLOUD_INFRASTRUCTURE";

    /// <summary><c>DISCOVERY</c>.</summary>
    public const string Discovery = "DISCOVERY";

    /// <summary><c>FULL_STACK</c>.</summary>
    public const string FullStack = "FULL_STACK";

    /// <summary><c>STANDALONE</c>.</summary>
    public const string Standalone = "STANDALONE";
}

/// <summary>Values of the <c>OSArchitecture</c> enumeration.</summary>
public static class OSArchitectureValues
{
    /// <summary><c>ARM</c>.</summary>
    public const string Arm = "ARM";

    /// <summary><c>IA64</c>.</summary>
    public const string Ia64 = "IA64";

    /// <summary><c>PARISC</c>.</summary>
    public const string Parisc = "PARISC";

    /// <summary><c>PPC</c>.</summary>
    public const string Ppc = "PPC";

    /// <summary><c>PPCLE</c>.</summary>
    public const string Ppcle = "PPCLE";

    /// <summary><c>S390</c>.</summary>
    public const string S390 = "S390";

    /// <summary><c>SPARC</c>.</summary>
    public const string Sparc = "SPARC";

    /// <summary><c>X86</c>.</summary>
    public const string X86 = "X86";

    /// <summary><c>ZOS</c>.</summary>
    public const string Zos = "ZOS";
}

/// <summary>Values of the <c>OsType</c> enumeration.</summary>
public static class OsTypeValues
{
    /// <summary><c>AIX</c>.</summary>
    public const string Aix = "AIX";

    /// <summary><c>DARWIN</c>.</summary>
    public const string Darwin = "DARWIN";

    /// <summary><c>HPUX</c>.</summary>
    public const string Hpux = "HPUX";

    /// <summary><c>LINUX</c>.</summary>
    public const string Linux = "LINUX";

    /// <summary><c>WINDOWS</c>.</summary>
    public const string Windows = "WINDOWS";

    /// <summary><c>SOLARIS</c>.</summary>
    public const string Solaris = "SOLARIS";

    /// <summary><c>ZOS</c>.</summary>
    public const string Zos = "ZOS";
}

/// <summary>Values of the <c>PluginState</c> enumeration.</summary>
public static class PluginStateValues
{
    /// <summary><c>DISABLED</c>.</summary>
    public const string Disabled = "DISABLED";

    /// <summary><c>ERROR_AUTH</c>.</summary>
    public const string ErrorAuth = "ERROR_AUTH";

    /// <summary><c>ERROR_COMMUNICATION_FAILURE</c>.</summary>
    public const string ErrorCommunicationFailure = "ERROR_COMMUNICATION_FAILURE";

    /// <summary><c>ERROR_CONFIG</c>.</summary>
    public const string ErrorConfig = "ERROR_CONFIG";

    /// <summary><c>ERROR_TIMEOUT</c>.</summary>
    public const string ErrorTimeout = "ERROR_TIMEOUT";

    /// <summary><c>ERROR_UNKNOWN</c>.</summary>
    public const string ErrorUnknown = "ERROR_UNKNOWN";

    /// <summary><c>INCOMPATIBLE</c>.</summary>
    public const string Incompatible = "INCOMPATIBLE";

    /// <summary><c>LIMIT_REACHED</c>.</summary>
    public const string LimitReached = "LIMIT_REACHED";

    /// <summary><c>NOTHING_TO_REPORT</c>.</summary>
    public const string NothingToReport = "NOTHING_TO_REPORT";

    /// <summary><c>OK</c>.</summary>
    public const string Ok = "OK";

    /// <summary><c>STATE_TYPE_UNKNOWN</c>.</summary>
    public const string StateTypeUnknown = "STATE_TYPE_UNKNOWN";

    /// <summary><c>UNINITIALIZED</c>.</summary>
    public const string Uninitialized = "UNINITIALIZED";

    /// <summary><c>UNSUPPORTED</c>.</summary>
    public const string Unsupported = "UNSUPPORTED";

    /// <summary><c>WAITING_FOR_STATE</c>.</summary>
    public const string WaitingForState = "WAITING_FOR_STATE";
}

/// <summary>Values of the <c>RelativeTime</c> enumeration.</summary>
public static class RelativeTimeValues
{
    /// <summary><c>min</c>.</summary>
    public const string Min = "min";

    /// <summary><c>5mins</c>.</summary>
    public const string FiveMins = "5mins";

    /// <summary><c>10mins</c>.</summary>
    public const string TenMins = "10mins";

    /// <summary><c>15mins</c>.</summary>
    public const string FifteenMins = "15mins";

    /// <summary><c>30mins</c>.</summary>
    public const string ThirtyMins = "30mins";

    /// <summary><c>hour</c>.</summary>
    public const string Hour = "hour";

    /// <summary><c>2hours</c>.</summary>
    public const string TwoHours = "2hours";

    /// <summary><c>6hours</c>.</summary>
    public const string SixHours = "6hours";

    /// <summary><c>day</c>.</summary>
    public const string Day = "day";

    /// <summary><c>3days</c>.</summary>
    public const string ThreeDays = "3days";
}

/// <summary>Values of the <c>TagContext</c> enumeration.</summary>
public static class TagContextValues
{
    /// <summary><c>AWS</c>.</summary>
    public const string Aws = "AWS";

    /// <summary><c>AWS_GENERIC</c>.</summary>
    public const string AwsGeneric = "AWS_GENERIC";

    /// <summary><c>AZURE</c>.</summary>
    public const string Azure = "AZURE";

    /// <summary><c>CLOUD_FOUNDRY</c>.</summary>
    public const string CloudFoundry = "CLOUD_FOUNDRY";

    /// <summary><c>CONTEXTLESS</c>.</summary>
    public const string Contextless = "CONTEXTLESS";

    /// <summary><c>ENVIRONMENT</c>.</summary>
    public const string Environment = "ENVIRONMENT";

    /// <summary><c>GOOGLE_CLOUD</c>.</summary>
    public const string GoogleCloud = "GOOGLE_CLOUD";

    /// <summary><c>KUBERNETES</c>.</summary>
    public const string Kubernetes = "KUBERNETES";
}

/// <summary>Values of the <c>TagSource</c> enumeration.</summary>
public static class TagSourceValues
{
    /// <summary><c>AUTO</c>.</summary>
    public const string Auto = "AUTO";

    /// <summary><c>RULE_BASED</c>.</summary>
    public const string RuleBased = "RULE_BASED";

    /// <summary><c>USER</c>.</summary>
    public const string User = "USER";
}

/// <summary>Values of the <c>UpdateStatus</c> enumeration.</summary>
public static class UpdateStatusValues
{
    /// <summary><c>INCOMPATIBLE</c>.</summary>
    public const string Incompatible = "INCOMPATIBLE";

    /// <summary><c>OUTDATED</c>.</summary>
    public const string Outdated = "OUTDATED";

    /// <summary><c>SCHEDULED</c>.</summary>
    public const string Scheduled = "SCHEDULED";

    /// <summary><c>SUPPRESSED</c>.</summary>
    public const string Suppressed = "SUPPRESSED";

    /// <summary><c>UNKNOWN</c>.</summary>
    public const string Unknown = "UNKNOWN";

    /// <summary><c>UP2DATE</c>.</summary>
    public const string Up2date = "UP2DATE";

    /// <summary><c>UPDATE_IN_PROGRESS</c>.</summary>
    public const string UpdateInProgress = "UPDATE_IN_PROGRESS";

    /// <summary><c>UPDATE_PENDING</c>.</summary>
    public const string UpdatePending = "UPDATE_PENDING";

    /// <summary><c>UPDATE_PROBLEM</c>.</summary>
    public const string UpdateProblem = "UPDATE_PROBLEM";
}

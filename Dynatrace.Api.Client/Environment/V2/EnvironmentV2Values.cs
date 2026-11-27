namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Values of the <c>ActivegateType</c> enumeration.</summary>
public static class ActivegateTypeValues
{
    /// <summary><c>ENVIRONMENT</c>.</summary>
    public const string Environment = "ENVIRONMENT";

    /// <summary><c>ENVIRONMENT_MULTI</c>.</summary>
    public const string EnvironmentMulti = "ENVIRONMENT_MULTI";
}

/// <summary>Values of the <c>AggregationType</c> enumeration.</summary>
public static class AggregationTypeValues
{
    /// <summary><c>auto</c>.</summary>
    public const string Auto = "auto";

    /// <summary><c>avg</c>.</summary>
    public const string Avg = "avg";

    /// <summary><c>count</c>.</summary>
    public const string Count = "count";

    /// <summary><c>max</c>.</summary>
    public const string Max = "max";

    /// <summary><c>median</c>.</summary>
    public const string Median = "median";

    /// <summary><c>min</c>.</summary>
    public const string Min = "min";

    /// <summary><c>percentile</c>.</summary>
    public const string Percentile = "percentile";

    /// <summary><c>sum</c>.</summary>
    public const string Sum = "sum";

    /// <summary><c>value</c>.</summary>
    public const string Value = "value";
}

/// <summary>Values of the <c>AttributeType</c> enumeration.</summary>
public static class AttributeTypeValues
{
    /// <summary><c>group</c>.</summary>
    public const string Group = "group";

    /// <summary><c>hostGroup</c>.</summary>
    public const string HostGroup = "hostGroup";

    /// <summary><c>hostProperty</c>.</summary>
    public const string HostProperty = "hostProperty";

    /// <summary><c>hostTag</c>.</summary>
    public const string HostTag = "hostTag";

    /// <summary><c>networkZone</c>.</summary>
    public const string NetworkZone = "networkZone";
}

/// <summary>Values of the <c>AutoUpdate</c> enumeration.</summary>
public static class AutoUpdateValues
{
    /// <summary><c>ENABLED</c>.</summary>
    public const string Enabled = "ENABLED";

    /// <summary><c>DISABLED</c>.</summary>
    public const string Disabled = "DISABLED";
}

/// <summary>Values of the <c>CodeLevelVulnerabilityType</c> enumeration.</summary>
public static class CodeLevelVulnerabilityTypeValues
{
    /// <summary><c>CMD_INJECTION</c>.</summary>
    public const string CmdInjection = "CMD_INJECTION";

    /// <summary><c>IMPROPER_INPUT_VALIDATION</c>.</summary>
    public const string ImproperInputValidation = "IMPROPER_INPUT_VALIDATION";

    /// <summary><c>SQL_INJECTION</c>.</summary>
    public const string SqlInjection = "SQL_INJECTION";

    /// <summary><c>SSRF</c>.</summary>
    public const string Ssrf = "SSRF";
}

/// <summary>Values of the <c>EntityType</c> enumeration.</summary>
public static class EntityTypeValues
{
    /// <summary><c>ACTIVE_GATE</c>.</summary>
    public const string ActiveGate = "ACTIVE_GATE";

    /// <summary><c>ONE_AGENT</c>.</summary>
    public const string OneAgent = "ONE_AGENT";
}

/// <summary>Values of the <c>EventSeverity</c> enumeration.</summary>
public static class EventSeverityValues
{
    /// <summary><c>AVAILABILITY</c>.</summary>
    public const string Availability = "AVAILABILITY";

    /// <summary><c>CUSTOM_ALERT</c>.</summary>
    public const string CustomAlert = "CUSTOM_ALERT";

    /// <summary><c>ERROR</c>.</summary>
    public const string Error = "ERROR";

    /// <summary><c>INFO</c>.</summary>
    public const string Info = "INFO";

    /// <summary><c>MONITORING_UNAVAILABLE</c>.</summary>
    public const string MonitoringUnavailable = "MONITORING_UNAVAILABLE";

    /// <summary><c>PERFORMANCE</c>.</summary>
    public const string Performance = "PERFORMANCE";

    /// <summary><c>RESOURCE_CONTENTION</c>.</summary>
    public const string ResourceContention = "RESOURCE_CONTENTION";
}

/// <summary>Values of the <c>EventStatus</c> enumeration.</summary>
public static class EventStatusValues
{
    /// <summary><c>OPEN</c>.</summary>
    public const string Open = "OPEN";

    /// <summary><c>CLOSED</c>.</summary>
    public const string Closed = "CLOSED";
}

/// <summary>Values of the <c>EventType</c> enumeration.</summary>
public static class AuditLogEventTypeValues
{
    /// <summary><c>CREATE</c>.</summary>
    public const string Create = "CREATE";

    /// <summary><c>DELETE</c>.</summary>
    public const string Delete = "DELETE";

    /// <summary><c>GENERAL</c>.</summary>
    public const string General = "GENERAL";

    /// <summary><c>GET</c>.</summary>
    public const string Get = "GET";

    /// <summary><c>LOGIN</c>.</summary>
    public const string Login = "LOGIN";

    /// <summary><c>LOGOUT</c>.</summary>
    public const string Logout = "LOGOUT";

    /// <summary><c>REORDER</c>.</summary>
    public const string Reorder = "REORDER";

    /// <summary><c>REVOKE</c>.</summary>
    public const string Revoke = "REVOKE";

    /// <summary><c>TAG_ADD</c>.</summary>
    public const string TagAdd = "TAG_ADD";

    /// <summary><c>TAG_REMOVE</c>.</summary>
    public const string TagRemove = "TAG_REMOVE";

    /// <summary><c>TAG_UPDATE</c>.</summary>
    public const string TagUpdate = "TAG_UPDATE";

    /// <summary><c>UPDATE</c>.</summary>
    public const string Update = "UPDATE";
}

/// <summary>Values of the <c>EvidenceType</c> enumeration.</summary>
public static class EvidenceTypeValues
{
    /// <summary><c>EVENT</c>.</summary>
    public const string Event = "EVENT";

    /// <summary><c>METRIC</c>.</summary>
    public const string Metric = "METRIC";

    /// <summary><c>TRANSACTIONAL</c>.</summary>
    public const string Transactional = "TRANSACTIONAL";

    /// <summary><c>MAINTENANCE_WINDOW</c>.</summary>
    public const string MaintenanceWindow = "MAINTENANCE_WINDOW";

    /// <summary><c>AVAILABILITY_EVIDENCE</c>.</summary>
    public const string Availability = "AVAILABILITY_EVIDENCE";
}

/// <summary>Values of the <c>ImpactLevel</c> enumeration.</summary>
public static class ImpactLevelValues
{
    /// <summary><c>APPLICATION</c>.</summary>
    public const string Application = "APPLICATION";

    /// <summary><c>ENVIRONMENT</c>.</summary>
    public const string Environment = "ENVIRONMENT";

    /// <summary><c>INFRASTRUCTURE</c>.</summary>
    public const string Infrastructure = "INFRASTRUCTURE";

    /// <summary><c>SERVICES</c>.</summary>
    public const string Services = "SERVICES";
}

/// <summary>Values of the <c>ImpactType</c> enumeration.</summary>
public static class ImpactTypeValues
{
    /// <summary><c>SERVICE</c>.</summary>
    public const string Service = "SERVICE";

    /// <summary><c>APPLICATION</c>.</summary>
    public const string Application = "APPLICATION";

    /// <summary><c>MOBILE</c>.</summary>
    public const string Mobile = "MOBILE";

    /// <summary><c>CUSTOM_APPLICATION</c>.</summary>
    public const string CustomApplication = "CUSTOM_APPLICATION";
}

/// <summary>Values of the <c>LogRecordStatus</c> enumeration.</summary>
public static class LogRecordStatusValues
{
    /// <summary><c>ERROR</c>.</summary>
    public const string Error = "ERROR";

    /// <summary><c>INFO</c>.</summary>
    public const string Info = "INFO";

    /// <summary><c>NONE</c>.</summary>
    public const string None = "NONE";

    /// <summary><c>NOT_APPLICABLE</c>.</summary>
    public const string NotApplicable = "NOT_APPLICABLE";

    /// <summary><c>WARN</c>.</summary>
    public const string Warn = "WARN";
}

/// <summary>Values of the <c>MessageType</c> enumeration.</summary>
public static class MessageTypeValues
{
    /// <summary><c>CUSTOM_DEVICE</c>.</summary>
    public const string CustomDevice = "CUSTOM_DEVICE";

    /// <summary><c>DELETE_ENTITY_PER_TYPE</c>.</summary>
    public const string DeleteEntityPerType = "DELETE_ENTITY_PER_TYPE";

    /// <summary><c>FILTER_VALUE_SUGGESTIONS</c>.</summary>
    public const string FilterValueSuggestions = "FILTER_VALUE_SUGGESTIONS";

    /// <summary><c>MULTI</c>.</summary>
    public const string Multi = "MULTI";

    /// <summary><c>MULTI_TYPE</c>.</summary>
    public const string MultiType = "MULTI_TYPE";

    /// <summary><c>SINGLE</c>.</summary>
    public const string SingleValue = "SINGLE";

    /// <summary><c>SINGLE_TYPE</c>.</summary>
    public const string SingleType = "SINGLE_TYPE";
}

/// <summary>Values of the <c>Module</c> enumeration.</summary>
public static class ModuleValues
{
    /// <summary><c>AWS</c>.</summary>
    public const string Aws = "AWS";

    /// <summary><c>AZURE</c>.</summary>
    public const string Azure = "AZURE";

    /// <summary><c>BEACON_FORWARDER</c>.</summary>
    public const string BeaconForwarder = "BEACON_FORWARDER";

    /// <summary><c>CLOUD_FOUNDRY</c>.</summary>
    public const string CloudFoundry = "CLOUD_FOUNDRY";

    /// <summary><c>DB_INSIGHT</c>.</summary>
    public const string DbInsight = "DB_INSIGHT";

    /// <summary><c>EXTENSIONS_V1</c>.</summary>
    public const string ExtensionsV1 = "EXTENSIONS_V1";

    /// <summary><c>EXTENSIONS_V2</c>.</summary>
    public const string ExtensionsV2 = "EXTENSIONS_V2";

    /// <summary><c>KUBERNETES</c>.</summary>
    public const string Kubernetes = "KUBERNETES";

    /// <summary><c>LOGS</c>.</summary>
    public const string Logs = "LOGS";

    /// <summary><c>MEMORY_DUMPS</c>.</summary>
    public const string MemoryDumps = "MEMORY_DUMPS";

    /// <summary><c>METRIC_API</c>.</summary>
    public const string MetricApi = "METRIC_API";

    /// <summary><c>ONE_AGENT_ROUTING</c>.</summary>
    public const string OneAgentRouting = "ONE_AGENT_ROUTING";

    /// <summary><c>OTLP_INGEST</c>.</summary>
    public const string OtlpIngest = "OTLP_INGEST";

    /// <summary><c>REST_API</c>.</summary>
    public const string RestApi = "REST_API";

    /// <summary><c>SYNTHETIC</c>.</summary>
    public const string Synthetic = "SYNTHETIC";
}

/// <summary>Values of the <c>MuteReason</c> enumeration.</summary>
public static class MuteReasonValues
{
    /// <summary><c>AFFECTED</c>.</summary>
    public const string Affected = "AFFECTED";

    /// <summary><c>CONFIGURATION_NOT_AFFECTED</c>.</summary>
    public const string ConfigurationNotAffected = "CONFIGURATION_NOT_AFFECTED";

    /// <summary><c>FALSE_POSITIVE</c>.</summary>
    public const string FalsePositive = "FALSE_POSITIVE";

    /// <summary><c>IGNORE</c>.</summary>
    public const string Ignore = "IGNORE";

    /// <summary><c>INITIAL_STATE</c>.</summary>
    public const string InitialState = "INITIAL_STATE";

    /// <summary><c>OTHER</c>.</summary>
    public const string Other = "OTHER";

    /// <summary><c>VULNERABLE_CODE_NOT_IN_USE</c>.</summary>
    public const string VulnerableCodeNotInUse = "VULNERABLE_CODE_NOT_IN_USE";
}

/// <summary>Values of the <c>OperationType</c> enumeration.</summary>
public static class OperationTypeValues
{
    /// <summary><c>clear</c>.</summary>
    public const string Clear = "clear";

    /// <summary><c>set</c>.</summary>
    public const string Set = "set";
}

/// <summary>Values of the <c>OsType</c> enumeration.</summary>
public static class OsTypeValues
{
    /// <summary><c>LINUX</c>.</summary>
    public const string Linux = "LINUX";

    /// <summary><c>WINDOWS</c>.</summary>
    public const string Windows = "WINDOWS";
}

/// <summary>Values of the <c>RemediationProgressEntityState</c> enumeration.</summary>
public static class RemediationProgressEntityStateValues
{
    /// <summary><c>AFFECTED</c>.</summary>
    public const string Affected = "AFFECTED";

    /// <summary><c>UNAFFECTED</c>.</summary>
    public const string Unaffected = "UNAFFECTED";
}

/// <summary>Values of the <c>SecurityProblemEventReason</c> enumeration.</summary>
public static class SecurityProblemEventReasonValues
{
    /// <summary><c>ASSESSMENT_CHANGED</c>.</summary>
    public const string AssessmentChanged = "ASSESSMENT_CHANGED";

    /// <summary><c>SECURITY_PROBLEM_CREATED</c>.</summary>
    public const string SecurityProblemCreated = "SECURITY_PROBLEM_CREATED";

    /// <summary><c>SECURITY_PROBLEM_MUTED</c>.</summary>
    public const string SecurityProblemMuted = "SECURITY_PROBLEM_MUTED";

    /// <summary><c>SECURITY_PROBLEM_REOPENED</c>.</summary>
    public const string SecurityProblemReopened = "SECURITY_PROBLEM_REOPENED";

    /// <summary><c>SECURITY_PROBLEM_RESOLVED</c>.</summary>
    public const string SecurityProblemResolved = "SECURITY_PROBLEM_RESOLVED";

    /// <summary><c>SECURITY_PROBLEM_UNMUTED</c>.</summary>
    public const string SecurityProblemUnmuted = "SECURITY_PROBLEM_UNMUTED";

    /// <summary><c>VULNERABILITY_DEPRECATED</c>.</summary>
    public const string VulnerabilityDeprecated = "VULNERABILITY_DEPRECATED";

    /// <summary><c>VULNERABILITY_ID_CHANGED</c>.</summary>
    public const string VulnerabilityIdChanged = "VULNERABILITY_ID_CHANGED";
}

/// <summary>Values of the <c>SecurityProblemRiskLevel</c> enumeration.</summary>
public static class SecurityProblemRiskLevelValues
{
    /// <summary><c>CRITICAL</c>.</summary>
    public const string Critical = "CRITICAL";

    /// <summary><c>HIGH</c>.</summary>
    public const string High = "HIGH";

    /// <summary><c>MEDIUM</c>.</summary>
    public const string Medium = "MEDIUM";

    /// <summary><c>LOW</c>.</summary>
    public const string Low = "LOW";

    /// <summary><c>NONE</c>.</summary>
    public const string None = "NONE";
}

/// <summary>Values of the <c>SecurityProblemStatus</c> enumeration.</summary>
public static class SecurityProblemStatusValues
{
    /// <summary><c>OPEN</c>.</summary>
    public const string Open = "OPEN";

    /// <summary><c>RESOLVED</c>.</summary>
    public const string Resolved = "RESOLVED";
}

/// <summary>Values of the <c>SecurityProblemTechnology</c> enumeration.</summary>
public static class SecurityProblemTechnologyValues
{
    /// <summary><c>DOTNET</c>.</summary>
    public const string Dotnet = "DOTNET";

    /// <summary><c>GO</c>.</summary>
    public const string Go = "GO";

    /// <summary><c>JAVA</c>.</summary>
    public const string Java = "JAVA";

    /// <summary><c>KUBERNETES</c>.</summary>
    public const string Kubernetes = "KUBERNETES";

    /// <summary><c>NODE_JS</c>.</summary>
    public const string NodeJs = "NODE_JS";

    /// <summary><c>PHP</c>.</summary>
    public const string Php = "PHP";

    /// <summary><c>PYTHON</c>.</summary>
    public const string Python = "PYTHON";
}

/// <summary>Values of the <c>SeverityLevel</c> enumeration.</summary>
public static class SeverityLevelValues
{
    /// <summary><c>AVAILABILITY</c>.</summary>
    public const string Availability = "AVAILABILITY";

    /// <summary><c>CUSTOM_ALERT</c>.</summary>
    public const string CustomAlert = "CUSTOM_ALERT";

    /// <summary><c>ERROR</c>.</summary>
    public const string Error = "ERROR";

    /// <summary><c>INFO</c>.</summary>
    public const string Info = "INFO";

    /// <summary><c>MONITORING_UNAVAILABLE</c>.</summary>
    public const string MonitoringUnavailable = "MONITORING_UNAVAILABLE";

    /// <summary><c>PERFORMANCE</c>.</summary>
    public const string Performance = "PERFORMANCE";

    /// <summary><c>RESOURCE_CONTENTION</c>.</summary>
    public const string ResourceContention = "RESOURCE_CONTENTION";
}

/// <summary>Values of the <c>SloEvaluationType</c> enumeration.</summary>
public static class SloEvaluationTypeValues
{
    /// <summary><c>AGGREGATE</c>.</summary>
    public const string Aggregate = "AGGREGATE";
}

/// <summary>Values of the <c>SloStatus</c> enumeration.</summary>
public static class SloStatusValues
{
    /// <summary><c>FAILURE</c>.</summary>
    public const string Failure = "FAILURE";

    /// <summary><c>SUCCESS</c>.</summary>
    public const string Success = "SUCCESS";

    /// <summary><c>WARNING</c>.</summary>
    public const string Warning = "WARNING";
}

/// <summary>Values of the <c>Status</c> enumeration.</summary>
public static class StatusValues
{
    /// <summary><c>OPEN</c>.</summary>
    public const string Open = "OPEN";

    /// <summary><c>CLOSED</c>.</summary>
    public const string Closed = "CLOSED";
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

    /// <summary><c>GOOGLE_COMPUTE_ENGINE</c>.</summary>
    public const string GoogleComputeEngine = "GOOGLE_COMPUTE_ENGINE";
}

/// <summary>Values of the <c>Transformation</c> enumeration.</summary>
public static class TransformationValues
{
    /// <summary><c>asGauge</c>.</summary>
    public const string Asgauge = "asGauge";

    /// <summary><c>default</c>.</summary>
    public const string Default = "default";

    /// <summary><c>delta</c>.</summary>
    public const string Delta = "delta";

    /// <summary><c>evaluateModel</c>.</summary>
    public const string Evaluatemodel = "evaluateModel";

    /// <summary><c>filter</c>.</summary>
    public const string Filter = "filter";

    /// <summary><c>fold</c>.</summary>
    public const string Fold = "fold";

    /// <summary><c>histogram</c>.</summary>
    public const string Histogram = "histogram";

    /// <summary><c>last</c>.</summary>
    public const string Last = "last";

    /// <summary><c>limit</c>.</summary>
    public const string Limit = "limit";

    /// <summary><c>merge</c>.</summary>
    public const string Merge = "merge";

    /// <summary><c>names</c>.</summary>
    public const string Names = "names";

    /// <summary><c>parents</c>.</summary>
    public const string Parents = "parents";

    /// <summary><c>partition</c>.</summary>
    public const string Partition = "partition";

    /// <summary><c>rate</c>.</summary>
    public const string Rate = "rate";

    /// <summary><c>rollup</c>.</summary>
    public const string Rollup = "rollup";

    /// <summary><c>sort</c>.</summary>
    public const string Sort = "sort";

    /// <summary><c>smooth</c>.</summary>
    public const string Smooth = "smooth";

    /// <summary><c>splitBy</c>.</summary>
    public const string Splitby = "splitBy";

    /// <summary><c>timeshift</c>.</summary>
    public const string Timeshift = "timeshift";

    /// <summary><c>lastReal</c>.</summary>
    public const string Lastreal = "lastReal";

    /// <summary><c>setUnit</c>.</summary>
    public const string Setunit = "setUnit";

    /// <summary><c>toUnit</c>.</summary>
    public const string Tounit = "toUnit";
}

/// <summary>Values of the <c>UpdateStatus</c> enumeration.</summary>
public static class UpdateStatusValues
{
    /// <summary><c>INCOMPATIBLE</c>.</summary>
    public const string Incompatible = "INCOMPATIBLE";

    /// <summary><c>OUTDATED</c>.</summary>
    public const string Outdated = "OUTDATED";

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

/// <summary>Values of the <c>UpdateType</c> enumeration.</summary>
public static class UpdateTypeValues
{
    /// <summary><c>ACTIVE_GATE</c>.</summary>
    public const string ActiveGate = "ACTIVE_GATE";

    /// <summary><c>REMOTE_PLUGIN_AGENT</c>.</summary>
    public const string RemotePluginAgent = "REMOTE_PLUGIN_AGENT";

    /// <summary><c>SYNTHETIC</c>.</summary>
    public const string Synthetic = "SYNTHETIC";

    /// <summary><c>Z_REMOTE</c>.</summary>
    public const string ZRemote = "Z_REMOTE";
}

/// <summary>Values of the <c>UserType</c> enumeration.</summary>
public static class UserTypeValues
{
    /// <summary><c>PUBLIC_TOKEN_IDENTIFIER</c>.</summary>
    public const string PublicTokenIdentifier = "PUBLIC_TOKEN_IDENTIFIER";

    /// <summary><c>REQUEST_ID</c>.</summary>
    public const string RequestId = "REQUEST_ID";

    /// <summary><c>SERVICE_NAME</c>.</summary>
    public const string ServiceName = "SERVICE_NAME";

    /// <summary><c>TOKEN_HASH</c>.</summary>
    public const string TokenHash = "TOKEN_HASH";

    /// <summary><c>USER_NAME</c>.</summary>
    public const string UserName = "USER_NAME";
}

/// <summary>Values of the <c>ValueType</c> enumeration.</summary>
public static class ValueTypeValues
{
    /// <summary><c>error</c>.</summary>
    public const string Error = "error";

    /// <summary><c>score</c>.</summary>
    public const string Score = "score";

    /// <summary><c>unknown</c>.</summary>
    public const string Unknown = "unknown";
}

/// <summary>Values of the <c>VersionCompareType</c> enumeration.</summary>
public static class VersionCompareTypeValues
{
    /// <summary><c>EQUAL</c>.</summary>
    public const string Equal = "EQUAL";

    /// <summary><c>GREATER</c>.</summary>
    public const string Greater = "GREATER";

    /// <summary><c>GREATER_EQUAL</c>.</summary>
    public const string GreaterEqual = "GREATER_EQUAL";

    /// <summary><c>LOWER</c>.</summary>
    public const string Lower = "LOWER";

    /// <summary><c>LOWER_EQUAL</c>.</summary>
    public const string LowerEqual = "LOWER_EQUAL";
}

/// <summary>Values of the <c>VulnerabilityState</c> enumeration.</summary>
public static class VulnerabilityStateValues
{
    /// <summary><c>RESOLVED</c>.</summary>
    public const string Resolved = "RESOLVED";

    /// <summary><c>VULNERABLE</c>.</summary>
    public const string Vulnerable = "VULNERABLE";
}

/// <summary>Values of the <c>VulnerabilityType</c> enumeration.</summary>
public static class VulnerabilityTypeValues
{
    /// <summary><c>CODE_LEVEL</c>.</summary>
    public const string CodeLevel = "CODE_LEVEL";

    /// <summary><c>RUNTIME</c>.</summary>
    public const string Runtime = "RUNTIME";

    /// <summary><c>THIRD_PARTY</c>.</summary>
    public const string ThirdParty = "THIRD_PARTY";
}

/// <summary>Values of the <c>VulnerableFunctionInputSegmentType</c> enumeration.</summary>
public static class VulnerableFunctionInputSegmentTypeValues
{
    /// <summary><c>MALICIOUS_INPUT</c>.</summary>
    public const string MaliciousInput = "MALICIOUS_INPUT";

    /// <summary><c>REGULAR_INPUT</c>.</summary>
    public const string RegularInput = "REGULAR_INPUT";

    /// <summary><c>TAINTED_INPUT</c>.</summary>
    public const string TaintedInput = "TAINTED_INPUT";
}

/// <summary>Values of the <c>VulnerableFunctionInputType</c> enumeration.</summary>
public static class VulnerableFunctionInputTypeValues
{
    /// <summary><c>COMMAND</c>.</summary>
    public const string Command = "COMMAND";

    /// <summary><c>HTTP_CLIENT</c>.</summary>
    public const string HttpClient = "HTTP_CLIENT";

    /// <summary><c>JNDI</c>.</summary>
    public const string Jndi = "JNDI";

    /// <summary><c>SQL_STATEMENT</c>.</summary>
    public const string SqlStatement = "SQL_STATEMENT";
}

/// <summary>Values of the <c>logs.EventType</c> enumeration.</summary>
public static class LogEventTypeValues
{
    /// <summary><c>K8S</c>.</summary>
    public const string K8s = "K8S";

    /// <summary><c>LOG</c>.</summary>
    public const string Log = "LOG";

    /// <summary><c>SFM</c>.</summary>
    public const string Sfm = "SFM";
}

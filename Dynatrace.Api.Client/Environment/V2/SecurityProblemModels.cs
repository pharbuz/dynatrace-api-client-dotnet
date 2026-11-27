using System.Text.Json;
using System.Text.Json.Serialization;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents a security problem.</summary>
public sealed class SecurityProblem : DynatraceModel
{
    /// <summary>Gets <c>securityProblemId</c>.</summary>
    public string? SecurityProblemId { get; init; }

    /// <summary>Gets <c>displayId</c>.</summary>
    public string? DisplayId { get; init; }

    /// <summary>Gets <c>title</c>.</summary>
    public string? Title { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }

    /// <summary>Gets <c>externalVulnerabilityId</c>.</summary>
    public string? ExternalVulnerabilityId { get; init; }

    /// <summary>Gets <c>packageName</c>.</summary>
    public string? PackageName { get; init; }

    /// <summary>Gets <c>url</c>.</summary>
    public string? Url { get; init; }

    /// <summary>Gets <c>cveIds</c>.</summary>
    public IReadOnlyList<string> CveIds { get; set; } = [];

    /// <summary>Gets <c>muted</c>.</summary>
    public bool? Muted { get; init; }

    /// <summary>Gets <c>muteStateChangeInProgress</c>.</summary>
    public bool? MuteStateChangeInProgress { get; init; }

    /// <summary>Gets <c>remediationDescription</c>.</summary>
    public string? RemediationDescription { get; init; }

    /// <summary>Gets <c>affectedEntities</c>.</summary>
    public IReadOnlyList<string> AffectedEntities { get; set; } = [];

    /// <summary>Gets <c>exposedEntities</c>.</summary>
    public IReadOnlyList<string> ExposedEntities { get; set; } = [];

    /// <summary>Gets <c>reachableDataAssets</c>.</summary>
    public IReadOnlyList<string> ReachableDataAssets { get; set; } = [];

    /// <summary>Gets <c>status</c>.</summary>
    public string? Status { get; init; }

    /// <summary>Gets <c>technology</c>.</summary>
    public string? Technology { get; init; }

    /// <summary>Gets <c>vulnerabilityType</c>.</summary>
    public string? VulnerabilityType { get; init; }

    /// <summary>Gets <c>firstSeenTimestamp</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? FirstSeenTimestamp { get; init; }

    /// <summary>Gets <c>lastOpenedTimestamp</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? LastOpenedTimestamp { get; init; }

    /// <summary>Gets <c>lastUpdatedTimestamp</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? LastUpdatedTimestamp { get; init; }

    /// <summary>Gets <c>lastResolvedTimestamp</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? LastResolvedTimestamp { get; init; }

    /// <summary>Gets <c>riskAssessment</c>.</summary>
    public RiskAssessment? RiskAssessment { get; init; }

    /// <summary>Gets <c>managementZones</c>.</summary>
    public IReadOnlyList<ManagementZone> ManagementZones { get; set; } = [];

    /// <summary>Gets <c>globalCounts</c>.</summary>
    public Counts? GlobalCounts { get; init; }

    /// <summary>Gets <c>filteredCounts</c>.</summary>
    public Counts? FilteredCounts { get; init; }

    /// <summary>Gets <c>codeLevelVulnerabilityDetails</c>.</summary>
    public CodeLevelVulnerabilityDetails? CodeLevelVulnerabilityDetails { get; init; }

    /// <summary>Gets <c>events</c>.</summary>
    public IReadOnlyList<SecurityProblemEvent>? Events { get; init; }

    /// <summary>Gets <c>relatedAttacks</c>.</summary>
    public RelatedAttacksList? RelatedAttacks { get; init; }

    /// <summary>Gets <c>relatedContainerImages</c>.</summary>
    public RelatedContainerList? RelatedContainerImages { get; init; }

    /// <summary>Gets <c>relatedEntities</c>.</summary>
    public RelatedEntitiesList? RelatedEntities { get; init; }

    /// <summary>Gets <c>vulnerableComponents</c>.</summary>
    public IReadOnlyList<VulnerableComponent>? VulnerableComponents { get; init; }

    /// <summary>Gets <c>entryPoints</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? EntryPoints { get; init; }
}

/// <summary>Represents a risk assessment.</summary>
public sealed class RiskAssessment : DynatraceModel
{
    /// <summary>Gets <c>riskLevel</c>.</summary>
    public string? RiskLevel { get; init; }

    /// <summary>Gets <c>riskScore</c>.</summary>
    public double? RiskScore { get; init; }

    /// <summary>Gets <c>baseRiskLevel</c>.</summary>
    public string? BaseRiskLevel { get; init; }

    /// <summary>Gets <c>baseRiskScore</c>.</summary>
    public double? BaseRiskScore { get; init; }

    /// <summary>Gets <c>exposure</c>.</summary>
    public string? Exposure { get; init; }

    /// <summary>Gets <c>dataAssets</c>.</summary>
    public string? DataAssets { get; init; }

    /// <summary>Gets <c>publicExploit</c>.</summary>
    public string? PublicExploit { get; init; }

    /// <summary>Gets <c>vulnerableFunctionUsage</c>.</summary>
    public string? VulnerableFunctionUsage { get; init; }

    /// <summary>Gets <c>vulnerableFunctionRestartRequired</c>.</summary>
    public bool? VulnerableFunctionRestartRequired { get; init; }

    /// <summary>Gets <c>assessmentAccuracy</c>.</summary>
    public string? AssessmentAccuracy { get; init; }

    /// <summary>Gets <c>assessmentAccuracyDetails</c>.</summary>
    public AssessmentAccuracyDetails? AssessmentAccuracyDetails { get; init; }

    /// <summary>Gets <c>riskVector</c>.</summary>
    public string? RiskVector { get; init; }

    /// <summary>Gets <c>baseRiskVector</c>.</summary>
    public string? BaseRiskVector { get; init; }
}

/// <summary>Represents assessment accuracy details.</summary>
public sealed class AssessmentAccuracyDetails : DynatraceModel
{
    /// <summary>Gets <c>reducedReasons</c>.</summary>
    public IReadOnlyList<string> ReducedReasons { get; set; } = [];
}

/// <summary>Represents counts.</summary>
public sealed class Counts : DynatraceModel
{
    /// <summary>Gets <c>affectedNodes</c>.</summary>
    public long? AffectedNodes { get; init; }

    /// <summary>Gets <c>affectedProcessGroupInstances</c>.</summary>
    public long? AffectedProcessGroupInstances { get; init; }

    /// <summary>Gets <c>affectedProcessGroups</c>.</summary>
    public long? AffectedProcessGroups { get; init; }

    /// <summary>Gets <c>exposedProcessGroups</c>.</summary>
    public long? ExposedProcessGroups { get; init; }

    /// <summary>Gets <c>reachableDataAssets</c>.</summary>
    public long? ReachableDataAssets { get; init; }

    /// <summary>Gets <c>relatedApplications</c>.</summary>
    public long? RelatedApplications { get; init; }

    /// <summary>Gets <c>relatedAttacks</c>.</summary>
    public long? RelatedAttacks { get; init; }

    /// <summary>Gets <c>relatedDatabases</c>.</summary>
    public long? RelatedDatabases { get; init; }

    /// <summary>Gets <c>relatedHosts</c>.</summary>
    public long? RelatedHosts { get; init; }

    /// <summary>Gets <c>relatedKubernetesClusters</c>.</summary>
    public long? RelatedKubernetesClusters { get; init; }

    /// <summary>Gets <c>relatedKubernetesWorkloads</c>.</summary>
    public long? RelatedKubernetesWorkloads { get; init; }

    /// <summary>Gets <c>relatedServices</c>.</summary>
    public long? RelatedServices { get; init; }

    /// <summary>Gets <c>vulnerableComponents</c>.</summary>
    public long? VulnerableComponents { get; init; }
}

/// <summary>Represents code level vulnerability details.</summary>
public sealed class CodeLevelVulnerabilityDetails : DynatraceModel
{
    /// <summary>Gets <c>processGroupIds</c>.</summary>
    public IReadOnlyList<string> ProcessGroupIds { get; set; } = [];

    /// <summary>Gets <c>processGroups</c>.</summary>
    public IReadOnlyList<string> ProcessGroups { get; set; } = [];

    /// <summary>Gets <c>shortVulnerabilityLocation</c>.</summary>
    public string? ShortVulnerabilityLocation { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>vulnerabilityLocation</c>.</summary>
    public string? VulnerabilityLocation { get; init; }

    /// <summary>Gets <c>vulnerableFunction</c>.</summary>
    public string? VulnerableFunction { get; init; }

    /// <summary>Gets <c>vulnerableFunctionInput</c>.</summary>
    public VulnerableFunctionInput? VulnerableFunctionInput { get; init; }
}

/// <summary>Represents a security problem event.</summary>
public sealed class SecurityProblemEvent : DynatraceModel
{
    /// <summary>Gets <c>timestamp</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>Gets <c>reason</c>.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets <c>muteState</c>.</summary>
    public MuteState? MuteState { get; init; }

    /// <summary>Gets <c>riskAssessmentSnapshot</c>.</summary>
    public RiskAssessmentSnapshot? RiskAssessmentSnapshot { get; init; }
}

/// <summary>Represents a mute state.</summary>
public sealed class MuteState : DynatraceModel
{
    /// <summary>Gets <c>comment</c>.</summary>
    public string? Comment { get; init; }

    /// <summary>Gets <c>reason</c>.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets <c>user</c>.</summary>
    public string? User { get; init; }
}

/// <summary>Represents risk assessment changes.</summary>
public sealed class RiskAssessmentChanges : DynatraceModel
{
    /// <summary>Gets <c>deltaBaseRiskScore</c>.</summary>
    public double? DeltaBaseRiskScore { get; init; }

    /// <summary>Gets <c>deltaNumberOfAffectedNodes</c>.</summary>
    public long? DeltaNumberOfAffectedNodes { get; init; }

    /// <summary>Gets <c>deltaNumberOfAffectedProcessGroups</c>.</summary>
    public long? DeltaNumberOfAffectedProcessGroups { get; init; }

    /// <summary>Gets <c>deltaNumberOfReachableDataAssets</c>.</summary>
    public long? DeltaNumberOfReachableDataAssets { get; init; }

    /// <summary>Gets <c>deltaNumberOfRelatedAttacks</c>.</summary>
    public long? DeltaNumberOfRelatedAttacks { get; init; }

    /// <summary>Gets <c>deltaRiskScore</c>.</summary>
    public double? DeltaRiskScore { get; init; }

    /// <summary>Gets <c>previousExposure</c>.</summary>
    public string? PreviousExposure { get; init; }

    /// <summary>Gets <c>previousPublicExploit</c>.</summary>
    public string? PreviousPublicExploit { get; init; }

    /// <summary>Gets <c>previousVulnerableFunctionUsage</c>.</summary>
    public string? PreviousVulnerableFunctionUsage { get; init; }
}

/// <summary>Represents a risk assessment snapshot.</summary>
public sealed class RiskAssessmentSnapshot : DynatraceModel
{
    /// <summary>Gets <c>baseRiskScore</c>.</summary>
    public double? BaseRiskScore { get; init; }

    /// <summary>Gets <c>exposure</c>.</summary>
    public string? Exposure { get; init; }

    /// <summary>Gets <c>numberOfAffectedEntities</c>.</summary>
    public long? NumberOfAffectedEntities { get; init; }

    /// <summary>Gets <c>numberOfAffectedNodes</c>.</summary>
    public long? NumberOfAffectedNodes { get; init; }

    /// <summary>Gets <c>numberOfAffectedProcessGroups</c>.</summary>
    public long? NumberOfAffectedProcessGroups { get; init; }

    /// <summary>Gets <c>numberOfReachableDataAssets</c>.</summary>
    public long? NumberOfReachableDataAssets { get; init; }

    /// <summary>Gets <c>numberOfRelatedAttacks</c>.</summary>
    public long? NumberOfRelatedAttacks { get; init; }

    /// <summary>Gets <c>publicExploit</c>.</summary>
    public string? PublicExploit { get; init; }

    /// <summary>Gets <c>riskLevel</c>.</summary>
    public string? RiskLevel { get; init; }

    /// <summary>Gets <c>riskScore</c>.</summary>
    public double? RiskScore { get; init; }

    /// <summary>Gets <c>vulnerableFunctionUsage</c>.</summary>
    public string? VulnerableFunctionUsage { get; init; }

    /// <summary>Gets <c>changes</c>.</summary>
    public RiskAssessmentChanges? Changes { get; init; }
}

/// <summary>Represents a remediation item.</summary>
public sealed class RemediationItem : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>entityIds</c>.</summary>
    public IReadOnlyList<string> EntityIds { get; set; } = [];

    /// <summary>Gets <c>firstAffectedTimestamp</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? FirstAffectedTimestamp { get; init; }

    /// <summary>Gets <c>resolvedTimestamp</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? ResolvedTimestamp { get; init; }

    /// <summary>Gets <c>vulnerabilityState</c>.</summary>
    public string? VulnerabilityState { get; init; }

    /// <summary>Gets <c>assessment</c>.</summary>
    public RemediationAssessment? Assessment { get; init; }

    /// <summary>Gets <c>muteState</c>.</summary>
    public RemediationItemMuteState? MuteState { get; init; }

    /// <summary>Gets <c>remediationProgress</c>.</summary>
    public RemediationProgress? RemediationProgress { get; init; }

    /// <summary>Gets <c>trackingLink</c>.</summary>
    public TrackingLink? TrackingLink { get; init; }

    /// <summary>Gets <c>vulnerableComponents</c>.</summary>
    public IReadOnlyList<VulnerableComponent>? VulnerableComponents { get; init; }
}

/// <summary>Represents a remediation assessment.</summary>
public sealed class RemediationAssessment : DynatraceModel
{
    /// <summary>Gets <c>assessmentAccuracy</c>.</summary>
    public string? AssessmentAccuracy { get; init; }

    /// <summary>Gets <c>assessmentAccuracyDetails</c>.</summary>
    public AssessmentAccuracyDetails? AssessmentAccuracyDetails { get; init; }

    /// <summary>Gets <c>dataAssets</c>.</summary>
    public string? DataAssets { get; init; }

    /// <summary>Gets <c>exposure</c>.</summary>
    public string? Exposure { get; init; }

    /// <summary>Gets <c>numberOfDataAssets</c>.</summary>
    public long? NumberOfDataAssets { get; init; }

    /// <summary>Gets <c>vulnerableFunctionRestartRequired</c>.</summary>
    public bool? VulnerableFunctionRestartRequired { get; init; }

    /// <summary>Gets <c>vulnerableFunctionUsage</c>.</summary>
    public string? VulnerableFunctionUsage { get; init; }

    /// <summary>Gets <c>vulnerableFunctionsInUse</c>.</summary>
    public IReadOnlyList<VulnerableFunction>? VulnerableFunctionsInUse { get; init; }

    /// <summary>Gets <c>vulnerableFunctionsNotAvailable</c>.</summary>
    public IReadOnlyList<VulnerableFunction>? VulnerableFunctionsNotAvailable { get; init; }

    /// <summary>Gets <c>vulnerableFunctionsNotInUse</c>.</summary>
    public IReadOnlyList<VulnerableFunction>? VulnerableFunctionsNotInUse { get; init; }
}

/// <summary>Represents a remediation item mute state.</summary>
public sealed class RemediationItemMuteState : DynatraceModel
{
    /// <summary>Gets <c>comment</c>.</summary>
    public string? Comment { get; init; }

    /// <summary>Gets <c>lastUpdatedTimestamp</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? LastUpdatedTimestamp { get; init; }

    /// <summary>Gets <c>muted</c>.</summary>
    public bool? Muted { get; init; }

    /// <summary>Gets <c>reason</c>.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets <c>user</c>.</summary>
    public string? User { get; init; }
}

/// <summary>Represents a remediation progress.</summary>
public sealed class RemediationProgress : DynatraceModel
{
    /// <summary>Gets <c>affectedEntities</c>.</summary>
    public IReadOnlyList<string> AffectedEntities { get; set; } = [];

    /// <summary>Gets <c>unaffectedEntities</c>.</summary>
    public IReadOnlyList<string> UnaffectedEntities { get; set; } = [];
}

/// <summary>Represents a tracking link.</summary>
public sealed class TrackingLink : DynatraceModel
{
    /// <summary>Gets <c>displayName</c>.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>lastUpdatedTimestamp</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? LastUpdatedTimestamp { get; init; }

    /// <summary>Gets <c>url</c>.</summary>
    public string? Url { get; init; }

    /// <summary>Gets <c>user</c>.</summary>
    public string? User { get; init; }
}

/// <summary>Represents a remediation progress entity.</summary>
public sealed class RemediationProgressEntity : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>firstAffectedTimestamp</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? FirstAffectedTimestamp { get; init; }

    /// <summary>Gets <c>state</c>.</summary>
    public string? State { get; init; }

    /// <summary>Gets <c>assessment</c>.</summary>
    public RemediationProgressEntityAssessment? Assessment { get; init; }

    /// <summary>Gets <c>vulnerableComponents</c>.</summary>
    public IReadOnlyList<RemediationProgressVulnerableComponent>? VulnerableComponents { get; init; }
}

/// <summary>Represents a remediation progress entity assessment.</summary>
public sealed class RemediationProgressEntityAssessment : DynatraceModel
{
    /// <summary>Gets <c>vulnerableFunctionRestartRequired</c>.</summary>
    public bool? VulnerableFunctionRestartRequired { get; init; }

    /// <summary>Gets <c>vulnerableFunctionUsage</c>.</summary>
    public string? VulnerableFunctionUsage { get; init; }

    /// <summary>Gets <c>vulnerableFunctionsInUse</c>.</summary>
    public IReadOnlyList<VulnerableFunction>? VulnerableFunctionsInUse { get; init; }

    /// <summary>Gets <c>vulnerableFunctionsNotAvailable</c>.</summary>
    public IReadOnlyList<VulnerableFunction>? VulnerableFunctionsNotAvailable { get; init; }

    /// <summary>Gets <c>vulnerableFunctionsNotInUse</c>.</summary>
    public IReadOnlyList<VulnerableFunction>? VulnerableFunctionsNotInUse { get; init; }
}

/// <summary>Represents a vulnerable functions container.</summary>
public sealed class VulnerableFunctionsContainer : DynatraceModel
{
    /// <summary>Gets <c>vulnerableFunctions</c>.</summary>
    public IReadOnlyList<VulnerableFunctionProcessGroups>? VulnerableFunctions { get; init; }

    /// <summary>Gets <c>vulnerableFunctionsByProcessGroup</c>.</summary>
    public IReadOnlyList<ProcessGroupVulnerableFunctions>? VulnerableFunctionsByProcessGroup { get; init; }
}

/// <summary>Represents a vulnerable function.</summary>
public sealed class VulnerableFunction : DynatraceModel
{
    /// <summary>Gets <c>className</c>.</summary>
    public string? ClassName { get; init; }

    /// <summary>Gets <c>filePath</c>.</summary>
    public string? FilePath { get; init; }

    /// <summary>Gets <c>functionName</c>.</summary>
    public string? FunctionName { get; init; }
}

/// <summary>Represents vulnerable function process groups.</summary>
public sealed class VulnerableFunctionProcessGroups : DynatraceModel
{
    /// <summary>Gets <c>function</c>.</summary>
    public VulnerableFunction? Function { get; init; }

    /// <summary>Gets <c>processGroupsInUse</c>.</summary>
    public IReadOnlyList<string> ProcessGroupsInUse { get; set; } = [];

    /// <summary>Gets <c>processGroupsNotAvailable</c>.</summary>
    public IReadOnlyList<string> ProcessGroupsNotAvailable { get; set; } = [];

    /// <summary>Gets <c>processGroupsNotInUse</c>.</summary>
    public IReadOnlyList<string> ProcessGroupsNotInUse { get; set; } = [];

    /// <summary>Gets <c>usage</c>.</summary>
    public string? Usage { get; init; }
}

/// <summary>Represents process group vulnerable functions.</summary>
public sealed class ProcessGroupVulnerableFunctions : DynatraceModel
{
    /// <summary>Gets <c>processGroup</c>.</summary>
    public string? ProcessGroup { get; init; }

    /// <summary>Gets <c>functionsInUse</c>.</summary>
    public IReadOnlyList<VulnerableFunction>? FunctionsInUse { get; init; }

    /// <summary>Gets <c>functionsNotAvailable</c>.</summary>
    public IReadOnlyList<VulnerableFunction>? FunctionsNotAvailable { get; init; }

    /// <summary>Gets <c>functionsNotInUse</c>.</summary>
    public IReadOnlyList<VulnerableFunction>? FunctionsNotInUse { get; init; }
}

/// <summary>Represents a vulnerable function input.</summary>
public sealed class VulnerableFunctionInput : DynatraceModel
{
    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>inputSegments</c>.</summary>
    public IReadOnlyList<VulnerableFunctionInputSegment>? InputSegments { get; init; }
}

/// <summary>Represents a vulnerable function input segment.</summary>
public sealed class VulnerableFunctionInputSegment : DynatraceModel
{
    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    public string? Value { get; init; }
}

/// <summary>Represents a vulnerable component.</summary>
public sealed class VulnerableComponent : DynatraceModel
{
    /// <summary>Gets <c>affectedEntities</c>.</summary>
    public IReadOnlyList<string> AffectedEntities { get; set; } = [];

    /// <summary>Gets <c>displayName</c>.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>fileName</c>.</summary>
    public string? FileName { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>loadOrigins</c>.</summary>
    public IReadOnlyList<string> LoadOrigins { get; set; } = [];

    /// <summary>Gets <c>numberOfAffectedEntities</c>.</summary>
    public long? NumberOfAffectedEntities { get; init; }

    /// <summary>Gets <c>shortName</c>.</summary>
    public string? ShortName { get; init; }
}

/// <summary>Represents a remediation progress vulnerable component.</summary>
public sealed class RemediationProgressVulnerableComponent : DynatraceModel
{
    /// <summary>Gets <c>displayName</c>.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>fileName</c>.</summary>
    public string? FileName { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>loadOrigins</c>.</summary>
    public IReadOnlyList<string> LoadOrigins { get; set; } = [];

    /// <summary>Gets <c>shortName</c>.</summary>
    public string? ShortName { get; init; }
}

/// <summary>Represents a related attacks list.</summary>
public sealed class RelatedAttacksList : DynatraceModel
{
    /// <summary>Gets <c>attacks</c>.</summary>
    public IReadOnlyList<string> Attacks { get; set; } = [];
}

/// <summary>Represents a related container list.</summary>
public sealed class RelatedContainerList : DynatraceModel
{
    /// <summary>Gets <c>containerImages</c>.</summary>
    public IReadOnlyList<RelatedContainerImage>? ContainerImages { get; init; }
}

/// <summary>Represents a related container image.</summary>
public sealed class RelatedContainerImage : DynatraceModel
{
    /// <summary>Gets <c>affectedEntities</c>.</summary>
    public IReadOnlyList<string> AffectedEntities { get; set; } = [];

    /// <summary>Gets <c>imageId</c>.</summary>
    public string? ImageId { get; init; }

    /// <summary>Gets <c>imageName</c>.</summary>
    public string? ImageName { get; init; }

    /// <summary>Gets <c>numberOfAffectedEntities</c>.</summary>
    public long? NumberOfAffectedEntities { get; init; }
}

/// <summary>Represents a related entities list.</summary>
public sealed class RelatedEntitiesList : DynatraceModel
{
    /// <summary>Gets <c>applications</c>.</summary>
    public IReadOnlyList<RelatedEntity>? Applications { get; init; }

    /// <summary>Gets <c>databases</c>.</summary>
    public IReadOnlyList<string> Databases { get; set; } = [];

    /// <summary>Gets <c>hosts</c>.</summary>
    public IReadOnlyList<RelatedEntity>? Hosts { get; init; }

    /// <summary>Gets <c>kubernetesClusters</c>.</summary>
    public IReadOnlyList<RelatedEntity>? KubernetesClusters { get; init; }

    /// <summary>Gets <c>kubernetesWorkloads</c>.</summary>
    public IReadOnlyList<RelatedEntity>? KubernetesWorkloads { get; init; }

    /// <summary>Gets <c>services</c>.</summary>
    public IReadOnlyList<RelatedService>? Services { get; init; }
}

/// <summary>Represents a related entity.</summary>
public class RelatedEntity : DynatraceModel
{
    /// <summary>Gets <c>affectedEntities</c>.</summary>
    public IReadOnlyList<string> AffectedEntities { get; set; } = [];

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>numberOfAffectedEntities</c>.</summary>
    public long? NumberOfAffectedEntities { get; init; }
}

/// <summary>Represents a bulk mute summary.</summary>
public sealed class BulkMuteSummary : DynatraceModel
{
    /// <summary>Gets <c>muteStateChangeTriggered</c>.</summary>
    public bool? MuteStateChangeTriggered { get; init; }

    /// <summary>Gets <c>reason</c>.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets <c>securityProblemId</c>.</summary>
    public string? SecurityProblemId { get; init; }

    /// <summary>Gets <c>remediationItemId</c>.</summary>
    public string? RemediationItemId { get; init; }
}

/// <summary>Represents a bulk mute response.</summary>
public sealed class BulkMuteResponse : DynatraceModel
{
    /// <summary>Gets <c>summary</c>.</summary>
    public IReadOnlyList<BulkMuteSummary> Summary { get; set; } = [];
}

/// <summary>A related service with its exposure.</summary>
public sealed class RelatedService : RelatedEntity
{
    /// <summary>Gets <c>exposure</c>.</summary>
    public string? Exposure { get; init; }
}

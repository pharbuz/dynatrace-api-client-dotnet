using System.Text.Json.Serialization;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents a problem.</summary>
public sealed class Problem : DynatraceModel
{
    /// <summary>Gets <c>displayId</c>.</summary>
    [JsonRequired]
    public string? DisplayId { get; init; }

    /// <summary>Gets <c>problemId</c>.</summary>
    [JsonRequired]
    public string? ProblemId { get; init; }

    /// <summary>Gets <c>title</c>.</summary>
    [JsonRequired]
    public string? Title { get; init; }

    /// <summary>Gets <c>status</c>.</summary>
    [JsonRequired]
    public string? Status { get; init; }

    /// <summary>Gets <c>severityLevel</c>.</summary>
    [JsonRequired]
    public string? SeverityLevel { get; init; }

    /// <summary>Gets <c>impactLevel</c>.</summary>
    [JsonRequired]
    public string? ImpactLevel { get; init; }

    /// <summary>Gets <c>startTime</c>.</summary>
    [JsonRequired]
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>Gets <c>endTime</c>.</summary>
    [JsonConverter(typeof(OpenEndMillisecondsConverter))]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>Gets <c>managementZones</c>.</summary>
    public IReadOnlyList<ManagementZone> ManagementZones { get; set; } = [];

    /// <summary>Gets <c>affectedEntities</c>.</summary>
    public IReadOnlyList<EntityStub> AffectedEntities { get; set; } = [];

    /// <summary>Gets <c>recentComments</c>.</summary>
    public CommentList? RecentComments { get; init; }

    /// <summary>Gets <c>impactedEntities</c>.</summary>
    public IReadOnlyList<EntityStub> ImpactedEntities { get; set; } = [];

    /// <summary>Gets <c>linkedProblemInfo</c>.</summary>
    public LinkedProblem? LinkedProblemInfo { get; init; }

    /// <summary>Gets <c>rootCauseEntity</c>.</summary>
    public EntityStub? RootCauseEntity { get; init; }

    /// <summary>Gets <c>problemFilters</c>.</summary>
    public IReadOnlyList<EntityShortRepresentation> ProblemFilters { get; set; } = [];

    /// <summary>Gets <c>evidenceDetails</c>.</summary>
    public EvidenceDetails? EvidenceDetails { get; init; }

    /// <summary>Gets <c>impactAnalysis</c>.</summary>
    public ImpactAnalysis? ImpactAnalysis { get; init; }

    /// <summary>Gets <c>entityTags</c>.</summary>
    public IReadOnlyList<MeTag> EntityTags { get; set; } = [];

    /// <summary>Gets <c>k8s.cluster.name</c>.</summary>
    [JsonPropertyName("k8s.cluster.name")]
    public IReadOnlyList<string> K8sClusterName { get; set; } = [];

    /// <summary>Gets <c>k8s.cluster.uid</c>.</summary>
    [JsonPropertyName("k8s.cluster.uid")]
    public IReadOnlyList<string> K8sClusterUid { get; set; } = [];

    /// <summary>Gets <c>k8s.namespace.name</c>.</summary>
    [JsonPropertyName("k8s.namespace.name")]
    public IReadOnlyList<string> K8sNamespaceName { get; set; } = [];
}

/// <summary>Represents a problem close result.</summary>
public sealed class ProblemCloseResult : DynatraceModel
{
    /// <summary>Gets <c>problemId</c>.</summary>
    [JsonRequired]
    public string? ProblemId { get; init; }

    /// <summary>Gets <c>closing</c>.</summary>
    [JsonRequired]
    public bool? Closing { get; init; }

    /// <summary>Gets <c>closeTimestamp</c>.</summary>
    [JsonRequired]
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? CloseTimestamp { get; init; }

    /// <summary>Gets <c>comment</c>.</summary>
    public Comment? Comment { get; init; }
}

/// <summary>Represents a linked problem.</summary>
public sealed class LinkedProblem : DynatraceModel
{
    /// <summary>Gets <c>displayId</c>.</summary>
    [JsonRequired]
    public string? DisplayId { get; init; }

    /// <summary>Gets <c>problemId</c>.</summary>
    [JsonRequired]
    public string? ProblemId { get; init; }
}

/// <summary>Represents a comment list.</summary>
public sealed class CommentList : DynatraceModel
{
    /// <summary>Gets <c>totalCount</c>.</summary>
    [JsonRequired]
    public long? TotalCount { get; init; }

    /// <summary>Gets <c>nextPageKey</c>.</summary>
    public string? NextPageKey { get; init; }

    /// <summary>Gets <c>pageSize</c>.</summary>
    public long? PageSize { get; init; }

    /// <summary>Gets <c>comments</c>.</summary>
    public IReadOnlyList<Comment> Comments { get; set; } = [];
}

/// <summary>Represents a comment.</summary>
public sealed class Comment : DynatraceModel
{
    /// <summary>Gets <c>createdAtTimestamp</c>.</summary>
    [JsonRequired]
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? CreatedAtTimestamp { get; init; }

    /// <summary>Gets <c>authorName</c>.</summary>
    public string? AuthorName { get; init; }

    /// <summary>Gets <c>context</c>.</summary>
    public string? Context { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>content</c>.</summary>
    public string? Content { get; init; }
}

/// <summary>Represents evidence details.</summary>
public sealed class EvidenceDetails : DynatraceModel
{
    /// <summary>Gets <c>details</c>; each item is the class for its <c>evidenceType</c>.</summary>
    public IReadOnlyList<Evidence> Details { get; set; } = [];

    /// <summary>Gets <c>totalCount</c>.</summary>
    [JsonRequired]
    public long? TotalCount { get; init; }
}

/// <summary>Represents an evidence.</summary>
public abstract class Evidence : DynatraceModel
{
    /// <summary>Gets <c>evidenceType</c>.</summary>
    [JsonRequired]
    public string? EvidenceType { get; init; }

    /// <summary>Gets <c>displayName</c>.</summary>
    [JsonRequired]
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>entity</c>.</summary>
    public EntityStub? Entity { get; init; }

    /// <summary>Gets <c>rootCauseRelevant</c>.</summary>
    [JsonRequired]
    public bool? RootCauseRelevant { get; init; }

    /// <summary>Gets <c>startTime</c>.</summary>
    [JsonRequired]
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>Gets <c>groupingEntity</c>.</summary>
    public EntityStub? GroupingEntity { get; init; }
}

/// <summary>Represents an event evidence.</summary>
public sealed class EventEvidence : Evidence
{
    /// <summary>Gets <c>eventId</c>.</summary>
    public string? EventId { get; init; }

    /// <summary>Gets <c>eventType</c>.</summary>
    public string? EventType { get; init; }

    /// <summary>Gets <c>endTime</c>.</summary>
    [JsonConverter(typeof(OpenEndMillisecondsConverter))]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>Gets <c>data</c>.</summary>
    public Event? Data { get; init; }
}

/// <summary>Represents a transactional evidence.</summary>
public sealed class TransactionalEvidence : Evidence
{
    /// <summary>Gets <c>valueBeforeChangePoint</c>.</summary>
    public double? ValueBeforeChangePoint { get; init; }

    /// <summary>Gets <c>valueAfterChangePoint</c>.</summary>
    public double? ValueAfterChangePoint { get; init; }

    /// <summary>Gets <c>endTime</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>Gets <c>unit</c>.</summary>
    public string? Unit { get; init; }
}

/// <summary>Represents a metric evidence.</summary>
public sealed class MetricEvidence : Evidence
{
    /// <summary>Gets <c>valueBeforeChangePoint</c>.</summary>
    public double? ValueBeforeChangePoint { get; init; }

    /// <summary>Gets <c>valueAfterChangePoint</c>.</summary>
    public double? ValueAfterChangePoint { get; init; }

    /// <summary>Gets <c>endTime</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>Gets <c>unit</c>.</summary>
    public string? Unit { get; init; }

    /// <summary>Gets <c>metricId</c>.</summary>
    public string? MetricId { get; init; }
}

/// <summary>Represents an availability evidence.</summary>
public sealed class AvailabilityEvidence : Evidence
{
    /// <summary>Gets <c>endTime</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? EndTime { get; init; }
}

/// <summary>Represents a maintenance window evidence.</summary>
public sealed class MaintenanceWindowEvidence : Evidence
{
    /// <summary>Gets <c>maintenanceWindowConfigId</c>.</summary>
    public string? MaintenanceWindowConfigId { get; init; }

    /// <summary>Gets <c>endTime</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? EndTime { get; init; }
}

/// <summary>Represents an impact analysis.</summary>
public sealed class ImpactAnalysis : DynatraceModel
{
    /// <summary>Gets <c>impacts</c>; each item is the class for its <c>impactType</c>.</summary>
    public IReadOnlyList<Impact> Impacts { get; set; } = [];
}

/// <summary>Represents an impact.</summary>
public abstract class Impact : DynatraceModel
{
    /// <summary>Gets <c>impactType</c>.</summary>
    [JsonRequired]
    public string? ImpactType { get; init; }

    /// <summary>Gets <c>impactedEntity</c>.</summary>
    public EntityStub? ImpactedEntity { get; init; }

    /// <summary>Gets <c>estimatedAffectedUsers</c>.</summary>
    [JsonRequired]
    public long? EstimatedAffectedUsers { get; init; }
}

/// <summary>Represents a service impact.</summary>
public sealed class ServiceImpact : Impact
{
    /// <summary>Gets <c>numberOfPotentiallyAffectedServiceCalls</c>.</summary>
    public long? NumberOfPotentiallyAffectedServiceCalls { get; init; }
}

/// <summary>Represents an application impact.</summary>
public sealed class ApplicationImpact : Impact
{
}

/// <summary>Represents a mobile impact.</summary>
public sealed class MobileImpact : Impact
{
}

/// <summary>Represents a custom application impact.</summary>
public sealed class CustomApplicationImpact : Impact
{
}

/// <summary>Evidence whose type has no dedicated class.</summary>
public sealed class GenericEvidence : Evidence
{
}

/// <summary>An impact whose type has no dedicated class.</summary>
public sealed class GenericImpact : Impact
{
}

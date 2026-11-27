using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents a remote configuration management operation.</summary>
public sealed class RemoteConfigurationManagementOperation : DynatraceModel
{
    /// <summary>Gets <c>attribute</c>.</summary>
    [JsonRequired]
    public string? Attribute { get; init; }

    /// <summary>Gets <c>operation</c>.</summary>
    [JsonRequired]
    public string? Operation { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    public string? Value { get; init; }
}

/// <summary>Represents a remote configuration management job.</summary>
public sealed class RemoteConfigurationManagementJob : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    [JsonRequired]
    public string? Id { get; init; }

    /// <summary>Gets <c>entityType</c>.</summary>
    [JsonRequired]
    public string? EntityType { get; init; }

    /// <summary>Gets <c>startTime</c>.</summary>
    [JsonRequired]
    public string? StartTime { get; init; }

    /// <summary>Gets <c>endTime</c>.</summary>
    public string? EndTime { get; init; }

    /// <summary>Gets <c>timeoutTime</c>.</summary>
    public string? TimeoutTime { get; init; }

    /// <summary>Gets <c>totalEntitiesCount</c>.</summary>
    [JsonRequired]
    public long? TotalEntitiesCount { get; init; }

    /// <summary>Gets <c>processedEntitiesCount</c>.</summary>
    [JsonRequired]
    public long? ProcessedEntitiesCount { get; init; }

    /// <summary>Gets <c>operations</c>.</summary>
    public IReadOnlyList<RemoteConfigurationManagementOperation> Operations { get; set; } = [];
}

/// <summary>Represents a remote configuration management job summary.</summary>
public sealed class RemoteConfigurationManagementJobSummary : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    [JsonRequired]
    public string? Id { get; init; }

    /// <summary>Gets <c>entityType</c>.</summary>
    [JsonRequired]
    public string? EntityType { get; init; }

    /// <summary>Gets <c>startTime</c>.</summary>
    [JsonRequired]
    public string? StartTime { get; init; }

    /// <summary>Gets <c>endTime</c>.</summary>
    public string? EndTime { get; init; }
}

/// <summary>Represents a remote configuration management job preview.</summary>
public sealed class RemoteConfigurationManagementJobPreview : DynatraceModel
{
    /// <summary>Gets <c>attribute</c>.</summary>
    [JsonRequired]
    public string? Attribute { get; init; }

    /// <summary>Gets <c>operation</c>.</summary>
    [JsonRequired]
    public string? Operation { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    public string? Value { get; init; }

    /// <summary>Gets <c>alreadyConfiguredEntitiesCount</c>.</summary>
    [JsonRequired]
    public long? AlreadyConfiguredEntitiesCount { get; init; }

    /// <summary>Gets <c>targetEntitiesCount</c>.</summary>
    [JsonRequired]
    public long? TargetEntitiesCount { get; init; }
}

/// <summary>Represents a remote configuration management validation result.</summary>
public sealed class RemoteConfigurationManagementValidationResult : DynatraceModel
{
    /// <summary>Gets <c>invalidEntities</c>.</summary>
    public IReadOnlyList<RemoteConfigurationManagementEntityValidationError> InvalidEntities { get; set; } = [];

    /// <summary>Gets <c>invalidOperations</c>.</summary>
    public IReadOnlyList<RemoteConfigurationManagementOperationValidationError> InvalidOperations { get; set; } = [];
}

/// <summary>Represents a remote configuration management entity validation error.</summary>
public sealed class RemoteConfigurationManagementEntityValidationError : DynatraceModel
{
    /// <summary>Gets <c>entity</c>.</summary>
    [JsonRequired]
    public string? Entity { get; init; }

    /// <summary>Gets <c>reasons</c>.</summary>
    public IReadOnlyList<string> Reasons { get; set; } = [];
}

/// <summary>Represents a remote configuration management operation validation error.</summary>
public sealed class RemoteConfigurationManagementOperationValidationError : DynatraceModel
{
    /// <summary>Gets <c>attribute</c>.</summary>
    [JsonRequired]
    public string? Attribute { get; init; }

    /// <summary>Gets <c>operation</c>.</summary>
    [JsonRequired]
    public string? Operation { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    public string? Value { get; init; }

    /// <summary>Gets <c>reason</c>.</summary>
    [JsonRequired]
    public string? Reason { get; init; }
}

using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>Represents a monitor collection element.</summary>
public sealed class MonitorCollectionElement : DynatraceModel
{
    /// <summary>Gets <c>name</c>.</summary>
    [JsonRequired]
    public string? Name { get; init; }

    /// <summary>Gets <c>entityId</c>.</summary>
    [JsonRequired]
    public string? EntityId { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    [JsonRequired]
    public string? Type { get; init; }

    /// <summary>Gets <c>enabled</c>.</summary>
    [JsonRequired]
    public bool? Enabled { get; init; }
}

/// <summary>Represents a local outage policy.</summary>
public sealed class LocalOutagePolicy : DynatraceModel
{
    /// <summary>Gets <c>affectedLocations</c>.</summary>
    [JsonRequired]
    public long? AffectedLocations { get; init; }

    /// <summary>Gets <c>consecutiveRuns</c>.</summary>
    [JsonRequired]
    public long? ConsecutiveRuns { get; init; }
}

/// <summary>Represents an outage handling policy.</summary>
public sealed class OutageHandlingPolicy : DynatraceModel
{
    /// <summary>Gets <c>globalOutage</c>.</summary>
    [JsonRequired]
    public bool? GlobalOutage { get; init; }

    /// <summary>Gets <c>localOutage</c>.</summary>
    [JsonRequired]
    public bool? LocalOutage { get; init; }

    /// <summary>Gets <c>localOutagePolicy</c>.</summary>
    [JsonRequired]
    public LocalOutagePolicy? LocalOutagePolicy { get; init; }

    /// <summary>Gets <c>retryOnError</c>.</summary>
    public bool? RetryOnError { get; init; }
}

/// <summary>Represents a loading time threshold.</summary>
public sealed class LoadingTimeThreshold : DynatraceModel
{
    /// <summary>Gets <c>type</c>.</summary>
    [JsonRequired]
    public string? Type { get; init; }

    /// <summary>Gets <c>valueMs</c>.</summary>
    [JsonRequired]
    public long? ValueMs { get; init; }

    /// <summary>Gets <c>requestIndex</c>.</summary>
    public long? RequestIndex { get; init; }

    /// <summary>Gets <c>eventIndex</c>.</summary>
    public long? EventIndex { get; init; }
}

/// <summary>Represents a loading time thresholds policy DTO.</summary>
public sealed class LoadingTimeThresholdsPolicyDto : DynatraceModel
{
    /// <summary>Gets <c>enabled</c>.</summary>
    [JsonRequired]
    public bool? Enabled { get; init; }

    /// <summary>Gets <c>thresholds</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<LoadingTimeThreshold>? Thresholds { get; init; }
}

/// <summary>Represents an anomaly detection.</summary>
public sealed class AnomalyDetection : DynatraceModel
{
    /// <summary>Gets <c>outageHandling</c>.</summary>
    public OutageHandlingPolicy? OutageHandling { get; init; }

    /// <summary>Gets <c>loadingTimeThresholds</c>.</summary>
    public LoadingTimeThresholdsPolicyDto? LoadingTimeThresholds { get; init; }
}

/// <summary>Represents a tag with source info.</summary>
public sealed class TagWithSourceInfo : DynatraceModel
{
    /// <summary>Gets <c>source</c>.</summary>
    public string? Source { get; init; }

    /// <summary>Gets <c>context</c>.</summary>
    [JsonRequired]
    public string? Context { get; init; }

    /// <summary>Gets <c>key</c>.</summary>
    [JsonRequired]
    public string? Key { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    public string? Value { get; init; }
}

/// <summary>Represents a synthetic monitor management zone.</summary>
public sealed class SyntheticMonitorManagementZone : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    [JsonRequired]
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    [JsonRequired]
    public string? Name { get; init; }
}

/// <summary>Represents a synthetic monitor.</summary>
public sealed class SyntheticMonitor : DynatraceModel
{
    /// <summary>Gets <c>entityId</c>.</summary>
    [JsonRequired]
    public string? EntityId { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    [JsonRequired]
    public string? Name { get; init; }

    /// <summary>Gets <c>frequencyMin</c>.</summary>
    [JsonRequired]
    public long? FrequencyMin { get; init; }

    /// <summary>Gets <c>enabled</c>.</summary>
    [JsonRequired]
    public bool? Enabled { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    [JsonRequired]
    public string? Type { get; init; }

    /// <summary>Gets <c>createdFrom</c>.</summary>
    [JsonRequired]
    public string? CreatedFrom { get; init; }

    /// <summary>Gets <c>script</c>.</summary>
    [JsonRequired]
    public IReadOnlyDictionary<string, JsonElement>? Script { get; init; }

    /// <summary>Gets <c>locations</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<string>? Locations { get; init; }

    /// <summary>Gets <c>anomalyDetection</c>.</summary>
    public AnomalyDetection? AnomalyDetection { get; init; }

    /// <summary>Gets <c>tags</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<TagWithSourceInfo>? Tags { get; init; }

    /// <summary>Gets <c>managementZones</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<SyntheticMonitorManagementZone>? ManagementZones { get; init; }

    /// <summary>Gets <c>automaticallyAssignedApps</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<string>? AutomaticallyAssignedApps { get; init; }

    /// <summary>Gets <c>manuallyAssignedApps</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<string>? ManuallyAssignedApps { get; init; }
}

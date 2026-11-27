using System.Text.Json;
using System.Text.Json.Serialization;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents a synthetic monitor summary.</summary>
public sealed class SyntheticMonitorSummary : DynatraceModel
{
    /// <summary>Gets <c>enabled</c>.</summary>
    public bool? Enabled { get; init; }

    /// <summary>Gets <c>entityId</c>.</summary>
    [JsonRequired]
    public string? EntityId { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    [JsonRequired]
    public string? Name { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    [JsonRequired]
    public string? Type { get; init; }
}

/// <summary>Represents a monitor entity ID.</summary>
public sealed class MonitorEntityId : DynatraceModel
{
    /// <summary>Gets <c>entityId</c>.</summary>
    [JsonRequired]
    public string? EntityId { get; init; }
}

/// <summary>
/// A synthetic monitor; read as
/// <see cref="SyntheticBrowserMonitor"/> when <c>type</c> is <c>BROWSER</c>, otherwise as
/// <see cref="SyntheticMultiProtocolMonitor"/>.
/// </summary>
public abstract class SyntheticMonitor : DynatraceModel
{
    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }

    /// <summary>Gets <c>enabled</c>.</summary>
    public bool? Enabled { get; init; }

    /// <summary>Gets <c>entityId</c>.</summary>
    [JsonRequired]
    public string? EntityId { get; init; }

    /// <summary>Gets <c>frequencyMin</c>.</summary>
    [JsonRequired]
    public long? FrequencyMin { get; init; }

    /// <summary>Gets <c>locations</c>.</summary>
    public IReadOnlyList<string> Locations { get; set; } = [];

    /// <summary>Gets <c>modificationTimestamp</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? ModificationTimestamp { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>performanceThresholds</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? PerformanceThresholds { get; init; }

    /// <summary>Gets <c>primaryGrailTags</c>.</summary>
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? PrimaryGrailTags { get; init; }

    /// <summary>Gets <c>steps</c>.</summary>
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>> Steps { get; set; } = [];

    /// <summary>Gets <c>syntheticMonitorOutageHandlingSettings</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? SyntheticMonitorOutageHandlingSettings { get; init; }

    /// <summary>Gets <c>tags</c>.</summary>
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>> Tags { get; set; } = [];

    /// <summary>Gets <c>type</c>.</summary>
    [JsonRequired]
    public string? Type { get; init; }
}

/// <summary>A browser monitor.</summary>
public sealed class SyntheticBrowserMonitor : SyntheticMonitor
{
    /// <summary>Gets <c>automaticallyAssignedEntities</c>.</summary>
    public IReadOnlyList<string>? AutomaticallyAssignedEntities { get; init; }

    /// <summary>Gets <c>configuration</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Configuration { get; init; }

    /// <summary>Gets <c>keyPerformanceMetrics</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? KeyPerformanceMetrics { get; init; }

    /// <summary>Gets <c>manuallyAssignedEntities</c>.</summary>
    public IReadOnlyList<string>? ManuallyAssignedEntities { get; init; }

    /// <summary>Gets <c>cookies</c>.</summary>
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>> Cookies { get; set; } = [];
}

/// <summary>A multi-protocol monitor.</summary>
public sealed class SyntheticMultiProtocolMonitor : SyntheticMonitor
{

}

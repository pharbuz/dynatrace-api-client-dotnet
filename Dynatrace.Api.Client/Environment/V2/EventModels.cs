using System.Text.Json.Serialization;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents an event.</summary>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Keeps the Dynatrace API name.")]
public sealed class Event : DynatraceModel
{
    /// <summary>Gets <c>eventId</c>.</summary>
    [JsonRequired]
    public string? EventId { get; init; }

    /// <summary>Gets <c>eventType</c>.</summary>
    [JsonRequired]
    public string? EventType { get; init; }

    /// <summary>Gets <c>startTime</c>.</summary>
    [JsonRequired]
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>Gets <c>entityTags</c>.</summary>
    public IReadOnlyList<MeTag> EntityTags { get; set; } = [];

    /// <summary>Gets <c>suppressAlert</c>.</summary>
    public bool? SuppressAlert { get; init; }

    /// <summary>Gets <c>frequentEvent</c>.</summary>
    public bool? FrequentEvent { get; init; }

    /// <summary>Gets <c>suppressProblem</c>.</summary>
    public bool? SuppressProblem { get; init; }

    /// <summary>Gets <c>underMaintenance</c>.</summary>
    public bool? UnderMaintenance { get; init; }

    /// <summary>Gets <c>entityId</c>.</summary>
    public EntityStub? EntityId { get; init; }

    /// <summary>Gets <c>managementZones</c>.</summary>
    public IReadOnlyList<ManagementZone> ManagementZones { get; set; } = [];

    /// <summary>Gets <c>properties</c>.</summary>
    public IReadOnlyList<EventProperty> Properties { get; set; } = [];

    /// <summary>Gets <c>status</c>.</summary>
    public string? Status { get; init; }

    /// <summary>Gets <c>title</c>.</summary>
    public string? Title { get; init; }

    /// <summary>Gets <c>correlationId</c>.</summary>
    public string? CorrelationId { get; init; }

    /// <summary>Gets <c>endTime</c>.</summary>
    [JsonRequired]
    [JsonConverter(typeof(OpenEndMillisecondsConverter))]
    public DateTimeOffset? EndTime { get; init; }
}

/// <summary>Represents an event property.</summary>
public sealed class EventProperty : DynatraceModel
{
    /// <summary>Gets <c>key</c>.</summary>
    public string? Key { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    public string? Value { get; init; }
}

/// <summary>Represents event property details.</summary>
public sealed class EventPropertyDetails : DynatraceModel
{
    /// <summary>Gets <c>key</c>.</summary>
    [JsonRequired]
    public string? Key { get; init; }

    /// <summary>Gets <c>displayName</c>.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>filterable</c>.</summary>
    public bool? Filterable { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }

    /// <summary>Gets <c>writable</c>.</summary>
    public bool? Writable { get; init; }
}

/// <summary>Represents an event type info.</summary>
public sealed class EventTypeInfo : DynatraceModel
{
    /// <summary>Gets <c>type</c>.</summary>
    [JsonRequired]
    public string? Type { get; init; }

    /// <summary>Gets <c>displayName</c>.</summary>
    [JsonRequired]
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>severityLevel</c>.</summary>
    public string? SeverityLevel { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }
}

using System.Text.Json;
using System.Text.Json.Serialization;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents an entity.</summary>
public sealed class Entity : DynatraceModel
{
    /// <summary>Gets <c>lastSeenTms</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? LastSeenTms { get; init; }

    /// <summary>Gets <c>firstSeenTms</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? FirstSeenTms { get; init; }

    /// <summary>Gets <c>fromRelationships</c>.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<EntityId>>? FromRelationships { get; init; }

    /// <summary>Gets <c>toRelationships</c>.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<EntityId>>? ToRelationships { get; init; }

    /// <summary>Gets <c>managementZones</c>.</summary>
    public IReadOnlyList<ManagementZone> ManagementZones { get; set; } = [];

    /// <summary>Gets <c>icon</c>.</summary>
    public EntityIcon? Icon { get; init; }

    /// <summary>Gets <c>displayName</c>.</summary>
    [JsonRequired]
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>entityId</c>.</summary>
    [JsonRequired]
    public string? EntityId { get; init; }

    /// <summary>Gets <c>properties</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Properties { get; init; }

    /// <summary>Gets <c>tags</c>.</summary>
    public IReadOnlyList<MeTag> Tags { get; set; } = [];
}

/// <summary>Represents an entity stub.</summary>
public sealed class EntityStub : DynatraceModel
{
    /// <summary>Gets <c>entityId</c>.</summary>
    [JsonRequired]
    public EntityId? EntityId { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }
}

/// <summary>Represents an entity ID.</summary>
public sealed class EntityId : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    [JsonRequired]
    public string? Id { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    [JsonRequired]
    public string? Type { get; init; }
}

/// <summary>Represents an entity icon.</summary>
public sealed class EntityIcon : DynatraceModel
{
    /// <summary>Gets <c>primaryIconType</c>.</summary>
    public string? PrimaryIconType { get; init; }

    /// <summary>Gets <c>secondaryIconType</c>.</summary>
    public string? SecondaryIconType { get; init; }

    /// <summary>Gets <c>customIconPath</c>.</summary>
    public string? CustomIconPath { get; init; }
}

/// <summary>Represents a custom device creation.</summary>
public sealed class CustomDeviceCreation : DynatraceModel
{
    /// <summary>Gets <c>customDeviceId</c>.</summary>
    [JsonRequired]
    public string? CustomDeviceId { get; init; }

    /// <summary>Gets <c>displayName</c>.</summary>
    [JsonRequired]
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>group</c>.</summary>
    public string? Group { get; init; }

    /// <summary>Gets <c>ipAddresses</c>.</summary>
    public IReadOnlyList<string>? IpAddresses { get; init; }

    /// <summary>Gets <c>listenPorts</c>.</summary>
    public IReadOnlyList<long>? ListenPorts { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>faviconUrl</c>.</summary>
    public string? FaviconUrl { get; init; }

    /// <summary>Gets <c>configUrl</c>.</summary>
    public string? ConfigUrl { get; init; }

    /// <summary>Gets <c>properties</c>.</summary>
    public IReadOnlyDictionary<string, string>? Properties { get; init; }

    /// <summary>Gets <c>dnsNames</c>.</summary>
    public IReadOnlyList<string>? DnsNames { get; init; }

    /// <summary>Gets <c>messageType</c>.</summary>
    public string? MessageType { get; init; }
}

/// <summary>Represents an entity type.</summary>
public sealed class EntityType : DynatraceModel
{
    /// <summary>Gets <c>type</c>.</summary>
    [JsonRequired]
    public string? Type { get; init; }

    /// <summary>Gets <c>displayName</c>.</summary>
    [JsonRequired]
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>entityLimitExceeded</c>.</summary>
    public bool? EntityLimitExceeded { get; init; }

    /// <summary>Gets <c>properties</c>.</summary>
    public IReadOnlyList<EntityTypePropertyDto> Properties { get; set; } = [];

    /// <summary>Gets <c>fromRelationships</c>.</summary>
    public IReadOnlyList<FromPosition> FromRelationships { get; set; } = [];

    /// <summary>Gets <c>toRelationships</c>.</summary>
    public IReadOnlyList<ToPosition> ToRelationships { get; set; } = [];

    /// <summary>Gets <c>dimensionKey</c>.</summary>
    public string? DimensionKey { get; init; }

    /// <summary>Gets <c>managementZones</c>.</summary>
    public string? ManagementZones { get; init; }

    /// <summary>Gets <c>tags</c>.</summary>
    public string? Tags { get; init; }
}

/// <summary>Represents a security context result.</summary>
public sealed class SecurityContextResult : DynatraceModel
{
    /// <summary>Gets <c>entityIds</c>.</summary>
    public IReadOnlyList<string> EntityIds { get; set; } = [];

    /// <summary>Gets <c>managementZoneIds</c>.</summary>
    public IReadOnlyList<long>? ManagementZoneIds { get; init; }
}

/// <summary>Represents an entity type property DTO.</summary>
public sealed class EntityTypePropertyDto : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    [JsonRequired]
    public string? Id { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    [JsonRequired]
    public string? Type { get; init; }

    /// <summary>Gets <c>displayName</c>.</summary>
    public string? DisplayName { get; init; }
}

/// <summary>Represents a to position.</summary>
public sealed class ToPosition : DynatraceModel
{
    /// <summary>Gets <c>fromTypes</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<string>? FromTypes { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    [JsonRequired]
    public string? Id { get; init; }
}

/// <summary>Represents a from position.</summary>
public sealed class FromPosition : DynatraceModel
{
    /// <summary>Gets <c>toTypes</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<string>? ToTypes { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    [JsonRequired]
    public string? Id { get; init; }
}

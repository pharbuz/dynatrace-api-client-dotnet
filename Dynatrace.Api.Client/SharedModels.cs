using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client;

/// <summary>Configuration metadata returned with Configuration API objects.</summary>
public sealed class ConfigurationMetadata : DynatraceModel
{
    /// <summary>Gets <c>clusterVersion</c>.</summary>
    public string? ClusterVersion { get; init; }

    /// <summary>Gets <c>configurationVersions</c>.</summary>
    public IReadOnlyList<long>? ConfigurationVersions { get; init; }

    /// <summary>Gets <c>currentConfigurationVersions</c>.</summary>
    public IReadOnlyList<string>? CurrentConfigurationVersions { get; init; }
}

/// <summary>A tag of a monitored entity.</summary>
public sealed class MeTag : DynatraceModel
{
    /// <summary>Gets <c>context</c>.</summary>
    [JsonRequired]
    public string? Context { get; init; }

    /// <summary>Gets <c>key</c>.</summary>
    [JsonRequired]
    public string? Key { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    public string? Value { get; init; }

    /// <summary>Gets <c>stringRepresentation</c>.</summary>
    public string? StringRepresentation { get; init; }
}

/// <summary>The identifier, name and description of an object.</summary>
public sealed class EntityShortRepresentation : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }
}

using System.Text.Json;
using System.Text.Json.Serialization;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Represents an extension property.</summary>
public sealed class ExtensionProperty : DynatraceModel
{
    /// <summary>Gets <c>key</c>.</summary>
    public string? Key { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>defaultValue</c>.</summary>
    public string? DefaultValue { get; init; }

    /// <summary>Gets <c>dropdownValues</c>.</summary>
    public IReadOnlyList<string>? DropdownValues { get; init; }
}

/// <summary>Represents an extension configuration DTO.</summary>
public sealed class ExtensionConfigurationDto : DynatraceModel
{
    /// <summary>Gets <c>extensionId</c>.</summary>
    public string? ExtensionId { get; init; }

    /// <summary>Gets <c>enabled</c>.</summary>
    [JsonRequired]
    public bool? Enabled { get; init; }

    /// <summary>Gets <c>useGlobal</c>.</summary>
    [JsonRequired]
    public bool? UseGlobal { get; init; }

    /// <summary>Gets <c>properties</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Properties { get; init; }

    /// <summary>Gets <c>hostId</c>.</summary>
    public string? HostId { get; init; }

    /// <summary>Gets <c>activeGate</c>.</summary>
    public EntityShortRepresentation? ActiveGate { get; init; }

    /// <summary>Gets <c>endpointId</c>.</summary>
    public string? EndpointId { get; init; }

    /// <summary>Gets <c>endpointName</c>.</summary>
    public string? EndpointName { get; init; }

    /// <summary>Creates an instance configuration with the default settings.</summary>
    /// <param name="extensionId">The extension identifier.</param>
    /// <param name="properties">The extension properties.</param>
    /// <param name="enabled">Whether the instance is enabled.</param>
    /// <param name="useGlobal">Whether the instance uses the global configuration.</param>
    /// <param name="hostId">The host identifier, for OneAgent extensions.</param>
    /// <param name="activeGate">The ActiveGate, for remote extensions; an empty object is sent when <see langword="null"/>.</param>
    /// <param name="endpointId">The endpoint identifier.</param>
    /// <param name="endpointName">The endpoint name.</param>
    /// <returns>The configuration.</returns>
    public static ExtensionConfigurationDto Create(
        string extensionId,
        IReadOnlyDictionary<string, JsonElement>? properties = null,
        bool enabled = true,
        bool useGlobal = true,
        string? hostId = null,
        EntityShortRepresentation? activeGate = null,
        string? endpointId = null,
        string? endpointName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(extensionId);
        return new()
        {
            ExtensionId = extensionId,
            Enabled = enabled,
            UseGlobal = useGlobal,
            Properties = properties,
            HostId = hostId,
            ActiveGate = activeGate ?? new EntityShortRepresentation(),
            EndpointId = endpointId,
            EndpointName = endpointName,
        };
    }
}

/// <summary>Represents an extension.</summary>
public sealed class Extension : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>version</c>.</summary>
    public string? Version { get; init; }

    /// <summary>Gets <c>metricGroup</c>.</summary>
    public string? MetricGroup { get; init; }

    /// <summary>Gets <c>metadata</c>.</summary>
    public ConfigurationMetadata? Metadata { get; init; }

    /// <summary>Gets <c>properties</c>.</summary>
    public IReadOnlyList<ExtensionProperty>? Properties { get; init; }
}

/// <summary>Represents an extension DTO.</summary>
public sealed class ExtensionDto : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Represents a global extension configuration.</summary>
public sealed class GlobalExtensionConfiguration : DynatraceModel
{
    /// <summary>Gets <c>enabled</c>.</summary>
    [JsonRequired]
    public bool? Enabled { get; init; }

    /// <summary>Gets <c>extensionId</c>.</summary>
    public string? ExtensionId { get; init; }

    /// <summary>Gets <c>infraOnlyEnabled</c>.</summary>
    public bool? InfraOnlyEnabled { get; init; }

    /// <summary>Gets <c>properties</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Properties { get; init; }
}

/// <summary>Represents an extension state.</summary>
public sealed class ExtensionState : DynatraceModel
{
    /// <summary>Gets <c>extensionId</c>.</summary>
    public string? ExtensionId { get; init; }

    /// <summary>Gets <c>version</c>.</summary>
    public string? Version { get; init; }

    /// <summary>Gets <c>endpointId</c>.</summary>
    public string? EndpointId { get; init; }

    /// <summary>Gets <c>state</c>.</summary>
    public string? State { get; init; }

    /// <summary>Gets <c>stateDescription</c>.</summary>
    public string? StateDescription { get; init; }

    /// <summary>Gets <c>hostId</c>.</summary>
    public string? HostId { get; init; }

    /// <summary>Gets <c>processId</c>.</summary>
    public string? ProcessId { get; init; }

    /// <summary>Gets <c>timestamp</c> (Unix milliseconds) as a UTC instant.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? Timestamp { get; init; }
}

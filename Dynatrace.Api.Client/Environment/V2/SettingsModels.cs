using System.Text.Json;
using System.Text.Json.Serialization;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents a modification info.</summary>
public sealed class ModificationInfo : DynatraceModel
{
    /// <summary>Gets <c>deletable</c>.</summary>
    [JsonRequired]
    public bool? Deletable { get; init; }

    /// <summary>Gets <c>first</c>.</summary>
    public bool? First { get; init; }

    /// <summary>Gets <c>modifiable</c>.</summary>
    [JsonRequired]
    public bool? Modifiable { get; init; }

    /// <summary>Gets <c>modifiablePaths</c>.</summary>
    public IReadOnlyList<string> ModifiablePaths { get; set; } = [];

    /// <summary>Gets <c>movable</c>.</summary>
    [JsonRequired]
    public bool? Movable { get; init; }

    /// <summary>Gets <c>nonModifiablePaths</c>.</summary>
    public IReadOnlyList<string> NonModifiablePaths { get; set; } = [];
}

/// <summary>Represents a settings object.</summary>
public sealed class SettingsObject : DynatraceModel
{
    /// <summary>Gets <c>objectId</c>.</summary>
    public string? ObjectId { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    public JsonElement? Value { get; init; }

    /// <summary>Gets <c>author</c>.</summary>
    public string? Author { get; init; }

    /// <summary>Gets <c>created</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? Created { get; init; }

    /// <summary>Gets <c>createdBy</c>.</summary>
    public string? CreatedBy { get; init; }

    /// <summary>Gets <c>externalId</c>.</summary>
    public string? ExternalId { get; init; }

    /// <summary>Gets <c>modificationInfo</c>.</summary>
    public ModificationInfo? ModificationInfo { get; init; }

    /// <summary>Gets <c>modified</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? Modified { get; init; }

    /// <summary>Gets <c>modifiedBy</c>.</summary>
    public string? ModifiedBy { get; init; }

    /// <summary>Gets <c>schemaId</c>.</summary>
    public string? SchemaId { get; init; }

    /// <summary>Gets <c>schemaVersion</c>.</summary>
    public string? SchemaVersion { get; init; }

    /// <summary>Gets <c>scope</c>.</summary>
    public string? Scope { get; init; }

    /// <summary>Gets <c>searchSummary</c>.</summary>
    public string? SearchSummary { get; init; }

    /// <summary>Gets <c>summary</c>.</summary>
    public string? Summary { get; init; }

    /// <summary>Gets <c>updateToken</c>.</summary>
    public string? UpdateToken { get; init; }
}

/// <summary>Represents a schema stub.</summary>
public sealed class SchemaStub : DynatraceModel
{
    /// <summary>Gets <c>displayName</c>.</summary>
    [JsonRequired]
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>latestSchemaVersion</c>.</summary>
    [JsonRequired]
    public string? LatestSchemaVersion { get; init; }

    /// <summary>Gets <c>schemaId</c>.</summary>
    [JsonRequired]
    public string? SchemaId { get; init; }
}

/// <summary>Represents an effective settings value.</summary>
public sealed class EffectiveSettingsValue : DynatraceModel
{
    /// <summary>Gets <c>author</c>.</summary>
    public string? Author { get; init; }

    /// <summary>Gets <c>created</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? Created { get; init; }

    /// <summary>Gets <c>createdBy</c>.</summary>
    public string? CreatedBy { get; init; }

    /// <summary>Gets <c>externalId</c>.</summary>
    public string? ExternalId { get; init; }

    /// <summary>Gets <c>modified</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? Modified { get; init; }

    /// <summary>Gets <c>modifiedBy</c>.</summary>
    public string? ModifiedBy { get; init; }

    /// <summary>Gets <c>origin</c>.</summary>
    public string? Origin { get; init; }

    /// <summary>Gets <c>schemaId</c>.</summary>
    public string? SchemaId { get; init; }

    /// <summary>Gets <c>schemaVersion</c>.</summary>
    public string? SchemaVersion { get; init; }

    /// <summary>Gets <c>searchSummary</c>.</summary>
    public string? SearchSummary { get; init; }

    /// <summary>Gets <c>summary</c>.</summary>
    public string? Summary { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    public JsonElement? Value { get; init; }
}

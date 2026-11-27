using System.Text.Json;
using System.Text.Json.Serialization;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents an audit log entry.</summary>
public sealed class AuditLogEntry : DynatraceModel
{
    /// <summary>Gets <c>category</c>.</summary>
    [JsonRequired]
    public string? Category { get; init; }

    /// <summary>Gets <c>environmentId</c>.</summary>
    [JsonRequired]
    public string? EnvironmentId { get; init; }

    /// <summary>Gets <c>eventType</c>.</summary>
    [JsonRequired]
    public string? EventType { get; init; }

    /// <summary>Gets <c>logId</c>.</summary>
    [JsonRequired]
    public string? LogId { get; init; }

    /// <summary>Gets <c>success</c>.</summary>
    [JsonRequired]
    public bool? Success { get; init; }

    /// <summary>Gets <c>timestamp</c>.</summary>
    [JsonRequired]
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>Gets <c>user</c>.</summary>
    [JsonRequired]
    public string? User { get; init; }

    /// <summary>Gets <c>userType</c>.</summary>
    [JsonRequired]
    public string? UserType { get; init; }

    /// <summary>Gets <c>entityId</c>.</summary>
    public string? EntityId { get; init; }

    /// <summary>Gets <c>userOrigin</c>.</summary>
    public string? UserOrigin { get; init; }

    /// <summary>Gets <c>message</c>.</summary>
    public string? Message { get; init; }

    /// <summary>Gets <c>patch</c>.</summary>
    public JsonElement? Patch { get; init; }

    /// <summary>Gets <c>dt.settings.key</c>.</summary>
    [JsonPropertyName("dt.settings.key")]
    public string? DtSettingsKey { get; init; }

    /// <summary>Gets <c>dt.settings.object_id</c>.</summary>
    [JsonPropertyName("dt.settings.object_id")]
    public string? DtSettingsObjectId { get; init; }

    /// <summary>Gets <c>dt.settings.object_summary</c>.</summary>
    [JsonPropertyName("dt.settings.object_summary")]
    public string? DtSettingsObjectSummary { get; init; }

    /// <summary>Gets <c>dt.settings.schema_id</c>.</summary>
    [JsonPropertyName("dt.settings.schema_id")]
    public string? DtSettingsSchemaId { get; init; }

    /// <summary>Gets <c>dt.settings.scope_id</c>.</summary>
    [JsonPropertyName("dt.settings.scope_id")]
    public string? DtSettingsScopeId { get; init; }

    /// <summary>Gets <c>dt.settings.scope_name</c>.</summary>
    [JsonPropertyName("dt.settings.scope_name")]
    public string? DtSettingsScopeName { get; init; }
}

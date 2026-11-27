using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Account.Iam;

/// <summary>Policies of a level.</summary>
public sealed class PolicyList : DynatraceModel
{
    /// <summary>Gets the policies.</summary>
    public IReadOnlyList<JsonElement> Policies { get; set; } = [];
}

/// <summary>A policy.</summary>
public sealed class Policy : DynatraceModel
{
    /// <summary>Gets the policy UUID.</summary>
    public string? Uuid { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the tags.</summary>
    public IReadOnlyList<string> Tags { get; set; } = [];

    /// <summary>Gets the statement query.</summary>
    public string? StatementQuery { get; init; }

    /// <summary>Gets the parsed statements.</summary>
    public IReadOnlyList<PolicyStatement> Statements { get; set; } = [];
}

/// <summary>A policy statement.</summary>
public sealed class PolicyStatement : DynatraceModel
{
    /// <summary>Gets the effect.</summary>
    public string? Effect { get; init; }

    /// <summary>Gets the permissions.</summary>
    public IReadOnlyList<string> Permissions { get; set; } = [];

    /// <summary>Gets the conditions as raw JSON.</summary>
    public IReadOnlyList<JsonElement> Conditions { get; set; } = [];
}

/// <summary>Policy overviews of a level.</summary>
public sealed class PolicyOverviewList : DynatraceModel
{
    /// <summary>Gets the overviews (JSON <c>policyOverviewList</c>).</summary>
    [JsonPropertyName("policyOverviewList")]
    public IReadOnlyList<PolicyOverview> Overviews { get; set; } = [];
}

/// <summary>A policy overview.</summary>
public sealed class PolicyOverview : DynatraceModel
{
    /// <summary>Gets the policy UUID.</summary>
    public string? Uuid { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the level identifier.</summary>
    public string? LevelId { get; init; }

    /// <summary>Gets the level type.</summary>
    public string? LevelType { get; init; }
}

/// <summary>Policy bindings of a level.</summary>
public sealed class PolicyBindings : DynatraceModel
{
    /// <summary>Gets the level type.</summary>
    public string? LevelType { get; init; }

    /// <summary>Gets the level identifier.</summary>
    public string? LevelId { get; init; }

    /// <summary>Gets the bindings (JSON <c>policyBindings</c>).</summary>
    [JsonPropertyName("policyBindings")]
    public IReadOnlyList<PolicyBinding> Bindings { get; set; } = [];
}

/// <summary>A binding of a policy to groups.</summary>
public sealed class PolicyBinding : DynatraceModel
{
    /// <summary>Gets the policy UUID.</summary>
    public string? PolicyUuid { get; init; }

    /// <summary>Gets the group UUIDs.</summary>
    public IReadOnlyList<string> Groups { get; set; } = [];

    /// <summary>Gets the binding parameters.</summary>
    public IReadOnlyDictionary<string, JsonElement> Parameters { get; set; } = new Dictionary<string, JsonElement>();

    /// <summary>Gets the binding metadata.</summary>
    public IReadOnlyDictionary<string, JsonElement> Metadata { get; set; } = new Dictionary<string, JsonElement>();

    /// <summary>Gets the boundary UUIDs.</summary>
    public IReadOnlyList<string> Boundaries { get; set; } = [];
}

/// <summary>Policy UUIDs bound to a group.</summary>
public sealed class PolicyUuids : DynatraceModel
{
    /// <summary>Gets the policy UUIDs (JSON <c>policyUuids</c>).</summary>
    [JsonPropertyName("policyUuids")]
    public IReadOnlyList<string> Uuids { get; set; } = [];
}

/// <summary>Effective permissions of a user or group.</summary>
public sealed class EffectivePermissions : DynatraceModel
{
    /// <summary>Gets the permissions (JSON <c>effectivePermissions</c>).</summary>
    [JsonPropertyName("effectivePermissions")]
    public IReadOnlyList<EffectivePermission> Permissions { get; set; } = [];
}

/// <summary>An effective permission.</summary>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "Dynatrace domain term.")]
public sealed class EffectivePermission : DynatraceModel
{
    /// <summary>Gets the permission.</summary>
    public string? Permission { get; init; }

    /// <summary>Gets the effects as raw JSON.</summary>
    public IReadOnlyList<JsonElement> Effects { get; set; } = [];
}

/// <summary>A policy to create or the new state of a policy.</summary>
public sealed class PolicyCreateRequest
{
    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the description.</summary>
    public required string Description { get; init; }

    /// <summary>Gets the statement query, for example <c>ALLOW settings:objects:read;</c>.</summary>
    public required string StatementQuery { get; init; }

    /// <summary>Gets the tags; sent as an empty array when not set.</summary>
    public IReadOnlyList<string> Tags { get; set; } = [];
}

/// <summary>Groups to bind to a policy.</summary>
public sealed class PolicyBindingsCreateRequest
{
    /// <summary>Gets the group UUIDs.</summary>
    public required IReadOnlyList<string> Groups { get; init; }

    /// <summary>Gets the boundary UUIDs; sent as an empty array when not set.</summary>
    public IReadOnlyList<string> Boundaries { get; set; } = [];
}

internal sealed class PolicyUuidsBody
{
    public IReadOnlyList<string> PolicyUuids { get; set; } = [];
}

using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Represents an entity selector based management zone rule.</summary>
public sealed class EntitySelectorBasedManagementZoneRule : DynatraceModel
{
    /// <summary>Gets <c>enabled</c>.</summary>
    public bool? Enabled { get; init; }

    /// <summary>Gets <c>entitySelector</c>.</summary>
    [JsonRequired]
    public string? EntitySelector { get; init; }

    /// <summary>Gets <c>valueFormat</c>.</summary>
    public string? ValueFormat { get; init; }
}

/// <summary>Represents a management zone rule.</summary>
public sealed class ManagementZoneRule : DynatraceModel
{
    /// <summary>Gets <c>type</c>.</summary>
    [JsonRequired]
    public string? Type { get; init; }

    /// <summary>Gets <c>enabled</c>.</summary>
    [JsonRequired]
    public bool? Enabled { get; init; }

    /// <summary>Gets <c>valueFormat</c>.</summary>
    public string? ValueFormat { get; init; }

    /// <summary>Gets <c>propagationTypes</c>.</summary>
    public IReadOnlyList<string> PropagationTypes { get; set; } = [];

    /// <summary>Gets <c>conditions</c>.</summary>
    public IReadOnlyList<EntityRuleEngineCondition> Conditions { get; set; } = [];
}

/// <summary>Represents a management zone.</summary>
public sealed class ManagementZone : DynatraceModel
{
    /// <summary>Gets <c>metadata</c>.</summary>
    public ConfigurationMetadata? Metadata { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    [JsonRequired]
    public string? Name { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }

    /// <summary>Gets <c>rules</c>.</summary>
    public IReadOnlyList<ManagementZoneRule> Rules { get; set; } = [];

    /// <summary>Gets <c>entitySelectorBasedRules</c>.</summary>
    public IReadOnlyList<EntitySelectorBasedManagementZoneRule> EntitySelectorBasedRules { get; set; } = [];
}

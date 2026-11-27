using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Represents a comparison basic.</summary>
public sealed class ComparisonBasic : DynatraceModel
{
    /// <summary>Gets <c>operator</c>.</summary>
    [JsonRequired]
    public string? Operator { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    public JsonElement? Value { get; init; }

    /// <summary>Gets <c>negate</c>.</summary>
    [JsonRequired]
    public bool? Negate { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    [JsonRequired]
    public string? Type { get; init; }

    /// <summary>Gets <c>caseSensitive</c>.</summary>
    public bool? CaseSensitive { get; init; }
}

/// <summary>Represents a condition key.</summary>
public sealed class ConditionKey : DynatraceModel
{
    /// <summary>Gets <c>attribute</c>.</summary>
    public string? Attribute { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Represents an entity rule engine condition.</summary>
public sealed class EntityRuleEngineCondition : DynatraceModel
{
    /// <summary>Gets <c>key</c>.</summary>
    public ConditionKey? Key { get; init; }

    /// <summary>Gets <c>comparisonInfo</c>.</summary>
    public ComparisonBasic? ComparisonInfo { get; init; }
}

/// <summary>Represents an entity selector based auto tag rule.</summary>
public sealed class EntitySelectorBasedAutoTagRule : DynatraceModel
{
    /// <summary>Gets <c>enabled</c>.</summary>
    public bool? Enabled { get; init; }

    /// <summary>Gets <c>entitySelector</c>.</summary>
    [JsonRequired]
    public string? EntitySelector { get; init; }

    /// <summary>Gets <c>valueFormat</c>.</summary>
    public string? ValueFormat { get; init; }
}

/// <summary>Represents an auto tag rule.</summary>
public sealed class AutoTagRule : DynatraceModel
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

/// <summary>Represents an auto tag.</summary>
public sealed class AutoTag : DynatraceModel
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
    public IReadOnlyList<AutoTagRule> Rules { get; set; } = [];

    /// <summary>Gets <c>entitySelectorBasedRules</c>.</summary>
    public IReadOnlyList<EntitySelectorBasedAutoTagRule> EntitySelectorBasedRules { get; set; } = [];
}

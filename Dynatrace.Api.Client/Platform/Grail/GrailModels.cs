using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Platform.Grail;

/// <summary>Represents a position info.</summary>
public sealed class PositionInfo : DynatraceModel
{
    /// <summary>Gets <c>column</c>.</summary>
    public long? Column { get; init; }

    /// <summary>Gets <c>index</c>.</summary>
    public long? Index { get; init; }

    /// <summary>Gets <c>line</c>.</summary>
    public long? Line { get; init; }
}

/// <summary>Represents a token position.</summary>
public sealed class TokenPosition : DynatraceModel
{
    /// <summary>Gets <c>start</c>.</summary>
    public PositionInfo? Start { get; init; }

    /// <summary>Gets <c>end</c>.</summary>
    public PositionInfo? End { get; init; }
}

/// <summary>Represents a metadata notification.</summary>
public sealed class MetadataNotification : DynatraceModel
{
    /// <summary>Gets <c>arguments</c>.</summary>
    public IReadOnlyList<string>? Arguments { get; init; }

    /// <summary>Gets <c>message</c>.</summary>
    public string? Message { get; init; }

    /// <summary>Gets <c>messageFormat</c>.</summary>
    public string? MessageFormat { get; init; }

    /// <summary>Gets <c>messageFormatSpecifierTypes</c>.</summary>
    public IReadOnlyList<string>? MessageFormatSpecifierTypes { get; init; }

    /// <summary>Gets <c>notificationType</c>.</summary>
    public string? NotificationType { get; init; }

    /// <summary>Gets <c>severity</c>.</summary>
    public string? Severity { get; init; }

    /// <summary>Gets <c>syntaxPosition</c>.</summary>
    public TokenPosition? SyntaxPosition { get; init; }
}

/// <summary>Represents a verify response.</summary>
public sealed class VerifyResponse : DynatraceModel
{
    /// <summary>Gets <c>valid</c>.</summary>
    public bool? Valid { get; init; }

    /// <summary>Gets <c>canonicalQuery</c>.</summary>
    public string? CanonicalQuery { get; init; }

    /// <summary>Gets <c>notifications</c>.</summary>
    public IReadOnlyList<MetadataNotification> Notifications { get; set; } = [];
}

/// <summary>Represents an autocomplete suggestion part.</summary>
public sealed class AutocompleteSuggestionPart : DynatraceModel
{
    /// <summary>Gets <c>info</c>.</summary>
    public string? Info { get; init; }

    /// <summary>Gets <c>suggestion</c>.</summary>
    public string? Suggestion { get; init; }

    /// <summary>Gets <c>synopsis</c>.</summary>
    public string? Synopsis { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Represents an autocomplete suggestion.</summary>
public sealed class AutocompleteSuggestion : DynatraceModel
{
    /// <summary>Gets <c>alreadyTypedCharacters</c>.</summary>
    public long? AlreadyTypedCharacters { get; init; }

    /// <summary>Gets <c>parts</c>.</summary>
    public IReadOnlyList<AutocompleteSuggestionPart> Parts { get; set; } = [];

    /// <summary>Gets <c>suggestion</c>.</summary>
    public string? Suggestion { get; init; }
}

/// <summary>Represents an autocomplete response.</summary>
public sealed class AutocompleteResponse : DynatraceModel
{
    /// <summary>Gets <c>optional</c>.</summary>
    public bool? Optional { get; init; }

    /// <summary>Gets <c>suggestedTtlSeconds</c>.</summary>
    public long? SuggestedTtlSeconds { get; init; }

    /// <summary>Gets <c>suggestions</c>.</summary>
    public IReadOnlyList<AutocompleteSuggestion> Suggestions { get; set; } = [];
}

/// <summary>Represents a DQL node.</summary>
public abstract class DQLNode : DynatraceModel
{
    /// <summary>Gets <c>isOptional</c>.</summary>
    public bool? IsOptional { get; init; }

    /// <summary>Gets <c>nodeType</c>.</summary>
    public string? NodeType { get; init; }

    /// <summary>Gets <c>tokenPosition</c>.</summary>
    public TokenPosition? TokenPosition { get; init; }
}

/// <summary>Represents a DQL terminal node.</summary>
public sealed class DQLTerminalNode : DQLNode
{
    /// <summary>Gets <c>canonicalString</c>.</summary>
    public string? CanonicalString { get; init; }

    /// <summary>Gets <c>isMandatoryOnUserOrder</c>.</summary>
    public bool? IsMandatoryOnUserOrder { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Represents a DQL container node.</summary>
public sealed class DQLContainerNode : DQLNode
{
    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>children</c>.</summary>
    public IReadOnlyList<DQLNode> Children { get; set; } = [];
}

/// <summary>Represents a DQL alternative node.</summary>
public sealed class DQLAlternativeNode : DQLNode
{
    /// <summary>Gets <c>alternatives</c>; each node is the class for its <c>nodeType</c>.</summary>
    public IReadOnlyDictionary<string, DQLNode>? Alternatives { get; init; }

}

/// <summary>Represents a timeframe.</summary>
public sealed class Timeframe : DynatraceModel
{
    /// <summary>Gets <c>start</c>.</summary>
    public string? Start { get; init; }

    /// <summary>Gets <c>end</c>.</summary>
    public string? End { get; init; }
}

/// <summary>Represents a geo point.</summary>
public sealed class GeoPoint : DynatraceModel
{
    /// <summary>Gets <c>latitude</c>.</summary>
    public double? Latitude { get; init; }

    /// <summary>Gets <c>longitude</c>.</summary>
    public double? Longitude { get; init; }
}

/// <summary>Represents a field type.</summary>
public sealed class FieldType : DynatraceModel
{
    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>types</c>.</summary>
    public IReadOnlyList<RangedFieldTypes> Types { get; set; } = [];
}

/// <summary>Represents ranged field types.</summary>
public sealed class RangedFieldTypes : DynatraceModel
{
    /// <summary>Gets <c>indexRange</c>.</summary>
    public IReadOnlyList<long>? IndexRange { get; init; }

    /// <summary>Gets <c>mappings</c>.</summary>
    public IReadOnlyDictionary<string, FieldType>? Mappings { get; init; }
}

/// <summary>Represents a metric metadata.</summary>
public sealed class MetricMetadata : DynatraceModel
{
    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }

    /// <summary>Gets <c>displayName</c>.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>fieldName</c>.</summary>
    public string? FieldName { get; init; }

    /// <summary>Gets <c>metric.key</c>.</summary>
    [JsonPropertyName("metric.key")]
    public string? MetricKey { get; init; }

    /// <summary>Gets <c>rate</c>.</summary>
    public string? Rate { get; init; }

    /// <summary>Gets <c>rollup</c>.</summary>
    public string? Rollup { get; init; }

    /// <summary>Gets <c>scalar</c>.</summary>
    public bool? Scalar { get; init; }

    /// <summary>Gets <c>shifted</c>.</summary>
    public bool? Shifted { get; init; }

    /// <summary>Gets <c>unit</c>.</summary>
    public string? Unit { get; init; }
}

/// <summary>Represents a Grail metadata.</summary>
public sealed class GrailMetadata : DynatraceModel
{
    /// <summary>Gets <c>analysisTimeframe</c>.</summary>
    public Timeframe? AnalysisTimeframe { get; init; }

    /// <summary>Gets <c>canonicalQuery</c>.</summary>
    public string? CanonicalQuery { get; init; }

    /// <summary>Gets <c>dqlVersion</c>.</summary>
    public string? DqlVersion { get; init; }

    /// <summary>Gets <c>executionTimeMilliseconds</c>.</summary>
    public long? ExecutionTimeMilliseconds { get; init; }

    /// <summary>Gets <c>locale</c>.</summary>
    public string? Locale { get; init; }

    /// <summary>Gets <c>notifications</c>.</summary>
    public IReadOnlyList<MetadataNotification> Notifications { get; set; } = [];

    /// <summary>Gets <c>query</c>.</summary>
    public string? Query { get; init; }

    /// <summary>Gets <c>queryId</c>.</summary>
    public string? QueryId { get; init; }

    /// <summary>Gets <c>sampled</c>.</summary>
    public bool? Sampled { get; init; }

    /// <summary>Gets <c>scannedBytes</c>.</summary>
    public long? ScannedBytes { get; init; }

    /// <summary>Gets <c>scannedDataPoints</c>.</summary>
    public long? ScannedDataPoints { get; init; }

    /// <summary>Gets <c>scannedRecords</c>.</summary>
    public long? ScannedRecords { get; init; }

    /// <summary>Gets <c>timezone</c>.</summary>
    public string? Timezone { get; init; }
}

/// <summary>Represents a query metadata.</summary>
public sealed class QueryMetadata : DynatraceModel
{
    /// <summary>Gets <c>grail</c>.</summary>
    public GrailMetadata? Grail { get; init; }

    /// <summary>Gets <c>metrics</c>.</summary>
    public IReadOnlyList<MetricMetadata> Metrics { get; set; } = [];
}

/// <summary>Represents a query result.</summary>
public sealed class QueryResult : DynatraceModel
{
    /// <summary>Gets <c>metadata</c>.</summary>
    public QueryMetadata? Metadata { get; init; }

    /// <summary>Gets <c>records</c>.</summary>
    public IReadOnlyList<JsonElement> Records { get; set; } = [];

    /// <summary>Gets <c>types</c>.</summary>
    public IReadOnlyList<RangedFieldTypes> Types { get; set; } = [];
}

/// <summary>Represents a query start response.</summary>
public sealed class QueryStartResponse : DynatraceModel
{
    /// <summary>Gets <c>progress</c>.</summary>
    public long? Progress { get; init; }

    /// <summary>Gets <c>requestToken</c>.</summary>
    public string? RequestToken { get; init; }

    /// <summary>Gets <c>result</c>.</summary>
    public QueryResult? Result { get; init; }

    /// <summary>Gets <c>state</c>.</summary>
    public string? State { get; init; }

    /// <summary>Gets <c>ttlSeconds</c>.</summary>
    public long? TtlSeconds { get; init; }
}

/// <summary>Represents a query poll response.</summary>
public sealed class QueryPollResponse : DynatraceModel
{
    /// <summary>Gets <c>progress</c>.</summary>
    public long? Progress { get; init; }

    /// <summary>Gets <c>result</c>.</summary>
    public QueryResult? Result { get; init; }

    /// <summary>Gets <c>state</c>.</summary>
    public string? State { get; init; }

    /// <summary>Gets <c>ttlSeconds</c>.</summary>
    public long? TtlSeconds { get; init; }
}

/// <summary>A node whose <c>nodeType</c> has no dedicated class.</summary>
public sealed class GenericDqlNode : DQLNode
{
}

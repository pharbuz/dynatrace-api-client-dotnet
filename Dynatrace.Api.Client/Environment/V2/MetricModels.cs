using System.Text.Json;
using System.Text.Json.Serialization;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents metric series.</summary>
public sealed class MetricSeries : DynatraceModel
{
    /// <summary>Gets <c>timestamps</c>.</summary>
    [JsonConverter(typeof(UnixMillisecondsListConverter))]
    public IReadOnlyList<DateTimeOffset> Timestamps { get; set; } = [];

    /// <summary>Gets <c>dimensions</c>.</summary>
    public IReadOnlyList<string> Dimensions { get; set; } = [];

    /// <summary>Gets <c>values</c>.</summary>
    public IReadOnlyList<double?> Values { get; set; } = [];

    /// <summary>Gets <c>dimensionMap</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? DimensionMap { get; init; }
}

/// <summary>Represents a metric series collection.</summary>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "Keeps the Dynatrace API name.")]
public sealed class MetricSeriesCollection : DynatraceModel
{
    /// <summary>Gets <c>metricId</c>.</summary>
    [JsonRequired]
    public string? MetricId { get; init; }

    /// <summary>Gets <c>data</c>.</summary>
    public IReadOnlyList<MetricSeries> Data { get; set; } = [];

    /// <summary>Gets <c>warnings</c>.</summary>
    public IReadOnlyList<string>? Warnings { get; init; }
}

/// <summary>Represents a metric default aggregation.</summary>
public sealed class MetricDefaultAggregation : DynatraceModel
{
    /// <summary>Gets <c>parameter</c>.</summary>
    public double? Parameter { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Represents a metric dimension definition.</summary>
public sealed class MetricDimensionDefinition : DynatraceModel
{
    /// <summary>Gets <c>index</c>.</summary>
    public long? Index { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>key</c>.</summary>
    public string? Key { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Represents a metric descriptor.</summary>
public sealed class MetricDescriptor : DynatraceModel
{
    /// <summary>Gets <c>metricId</c>.</summary>
    public string? MetricId { get; init; }

    /// <summary>Gets <c>aggregationTypes</c>.</summary>
    public IReadOnlyList<string> AggregationTypes { get; set; } = [];

    /// <summary>Gets <c>created</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? Created { get; init; }

    /// <summary>Gets <c>dduBillable</c>.</summary>
    public bool? DduBillable { get; init; }

    /// <summary>Gets <c>defaultAggregation</c>.</summary>
    public MetricDefaultAggregation? DefaultAggregation { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }

    /// <summary>Gets <c>dimensionDefinitions</c>.</summary>
    public IReadOnlyList<MetricDimensionDefinition> DimensionDefinitions { get; set; } = [];

    /// <summary>Gets <c>displayName</c>.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>entityType</c>.</summary>
    public IReadOnlyList<string> EntityType { get; set; } = [];

    /// <summary>Gets <c>impactRelevant</c>.</summary>
    public bool? ImpactRelevant { get; init; }

    /// <summary>Gets <c>lastWritten</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? LastWritten { get; init; }

    /// <summary>Gets <c>maximumValue</c>.</summary>
    public double? MaximumValue { get; init; }

    /// <summary>Gets <c>metricValueType</c>.</summary>
    public MetricValueType? MetricValueType { get; init; }

    /// <summary>Gets <c>minimumValue</c>.</summary>
    public double? MinimumValue { get; init; }

    /// <summary>Gets <c>rootCauseRelevant</c>.</summary>
    public bool? RootCauseRelevant { get; init; }

    /// <summary>Gets <c>tags</c>.</summary>
    public IReadOnlyList<string>? Tags { get; init; }

    /// <summary>Gets <c>transformations</c>.</summary>
    public IReadOnlyList<string> Transformations { get; set; } = [];

    /// <summary>Gets <c>unit</c>.</summary>
    public string? Unit { get; init; }

    /// <summary>Gets <c>warnings</c>.</summary>
    public IReadOnlyList<string>? Warnings { get; init; }
}

/// <summary>Represents a metric value type.</summary>
public sealed class MetricValueType : DynatraceModel
{
    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents an SLO.</summary>
public sealed class Slo : DynatraceModel
{
    /// <summary>Gets <c>name</c>.</summary>
    [JsonRequired]
    public string? Name { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>target</c>.</summary>
    [JsonRequired]
    public double? Target { get; init; }

    /// <summary>Gets <c>warning</c>.</summary>
    [JsonRequired]
    public double? Warning { get; init; }

    /// <summary>Gets <c>timeframe</c>.</summary>
    [JsonRequired]
    public string? Timeframe { get; init; }

    /// <summary>Gets <c>evaluationType</c>.</summary>
    [JsonRequired]
    public string? EvaluationType { get; init; }

    /// <summary>Gets <c>status</c>.</summary>
    public string? Status { get; init; }

    /// <summary>Gets <c>metricRate</c>.</summary>
    public string? MetricRate { get; init; }

    /// <summary>Gets <c>metricNumerator</c>.</summary>
    public string? MetricNumerator { get; init; }

    /// <summary>Gets <c>metricDenominator</c>.</summary>
    public string? MetricDenominator { get; init; }

    /// <summary>Gets <c>metricExpression</c>.</summary>
    public string? MetricExpression { get; init; }

    /// <summary>Gets <c>metricName</c>.</summary>
    public string? MetricName { get; init; }

    /// <summary>Gets <c>errorBudget</c>.</summary>
    public double? ErrorBudget { get; init; }

    /// <summary>Gets <c>numeratorValue</c>.</summary>
    public double? NumeratorValue { get; init; }

    /// <summary>Gets <c>denominatorValue</c>.</summary>
    public double? DenominatorValue { get; init; }

    /// <summary>Gets <c>relatedOpenProblems</c>.</summary>
    public long? RelatedOpenProblems { get; init; }

    /// <summary>Gets <c>relatedTotalProblems</c>.</summary>
    public long? RelatedTotalProblems { get; init; }

    /// <summary>Gets <c>evaluatedPercentage</c>.</summary>
    public double? EvaluatedPercentage { get; init; }

    /// <summary>Gets <c>filter</c>.</summary>
    public string? Filter { get; init; }

    /// <summary>Gets <c>enabled</c>.</summary>
    public bool? Enabled { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }

    /// <summary>Gets <c>error</c>.</summary>
    public string? Error { get; init; }

    /// <summary>Gets <c>errorBudgetBurnRate</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ErrorBudgetBurnRate { get; init; }

    /// <summary>Gets <c>useRateMetric</c>.</summary>
    public bool? UseRateMetric { get; init; }
}

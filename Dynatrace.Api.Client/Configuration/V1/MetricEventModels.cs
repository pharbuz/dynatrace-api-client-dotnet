using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Represents a metric event text filter.</summary>
public sealed class MetricEventTextFilter : DynatraceModel
{
    /// <summary>Gets <c>value</c>.</summary>
    public string? Value { get; init; }

    /// <summary>Gets <c>operator</c>.</summary>
    public string? Operator { get; init; }
}

/// <summary>Represents a tag filter.</summary>
public sealed class TagFilter : DynatraceModel
{
    /// <summary>Gets <c>context</c>.</summary>
    [JsonRequired]
    public string? Context { get; init; }

    /// <summary>Gets <c>key</c>.</summary>
    [JsonRequired]
    public string? Key { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    public string? Value { get; init; }
}

/// <summary>Represents a metric event alerting scope.</summary>
public sealed class MetricEventAlertingScope : DynatraceModel
{
    /// <summary>Gets <c>filterType</c>.</summary>
    [JsonRequired]
    public string? FilterType { get; init; }

    /// <summary>Gets <c>tagFilter</c>.</summary>
    public TagFilter? TagFilter { get; init; }

    /// <summary>Gets <c>nameFilter</c>.</summary>
    public MetricEventTextFilter? NameFilter { get; init; }

    /// <summary>Gets <c>entityId</c>.</summary>
    public string? EntityId { get; init; }

    /// <summary>Gets <c>mzId</c>.</summary>
    [JsonPropertyName("mzId")]
    public string? ManagementZoneId { get; init; }

    /// <summary>Gets <c>processGroupId</c>.</summary>
    public string? ProcessGroupId { get; init; }
}

/// <summary>Represents a metric event dimension.</summary>
public sealed class MetricEventDimension : DynatraceModel
{
    /// <summary>Gets <c>filterType</c>.</summary>
    [JsonRequired]
    public string? FilterType { get; init; }

    /// <summary>Gets <c>key</c>.</summary>
    public string? Key { get; init; }

    /// <summary>Gets <c>nameFilter</c>.</summary>
    public MetricEventTextFilter? NameFilter { get; init; }

    /// <summary>Gets <c>textFilter</c>.</summary>
    public MetricEventTextFilter? TextFilter { get; init; }
}

/// <summary>Represents a metric event monitoring strategy.</summary>
public abstract class MetricEventMonitoringStrategy : DynatraceModel
{
    /// <summary>Gets <c>type</c>.</summary>
    [JsonRequired]
    public string? Type { get; init; }
}

/// <summary>Represents a metric event auto adaptive baseline monitoring strategy.</summary>
public sealed class MetricEventAutoAdaptiveBaselineMonitoringStrategy : MetricEventMonitoringStrategy
{
    /// <summary>Gets <c>samples</c>.</summary>
    [JsonRequired]
    public long? Samples { get; init; }

    /// <summary>Gets <c>violatingSamples</c>.</summary>
    [JsonRequired]
    public long? ViolatingSamples { get; init; }

    /// <summary>Gets <c>dealertingSamples</c>.</summary>
    [JsonPropertyName("dealertingSamples")]
    [JsonRequired]
    public long? DealertingSamples { get; init; }

    /// <summary>Gets <c>alertCondition</c>.</summary>
    [JsonRequired]
    public string? AlertCondition { get; init; }

    /// <summary>Gets <c>alertingOnMissingData</c>.</summary>
    public bool? AlertingOnMissingData { get; init; }

    /// <summary>Gets <c>numberOfSignalFluctuations</c>.</summary>
    [JsonRequired]
    public double? NumberOfSignalFluctuations { get; init; }
}

/// <summary>Represents a metric event static threshold monitoring strategy.</summary>
public sealed class MetricEventStaticThresholdMonitoringStrategy : MetricEventMonitoringStrategy
{
    /// <summary>Gets <c>samples</c>.</summary>
    [JsonRequired]
    public long? Samples { get; init; }

    /// <summary>Gets <c>violatingSamples</c>.</summary>
    [JsonRequired]
    public long? ViolatingSamples { get; init; }

    /// <summary>Gets <c>dealertingSamples</c>.</summary>
    [JsonPropertyName("dealertingSamples")]
    [JsonRequired]
    public long? DealertingSamples { get; init; }

    /// <summary>Gets <c>alertCondition</c>.</summary>
    [JsonRequired]
    public string? AlertCondition { get; init; }

    /// <summary>Gets <c>alertingOnMissingData</c>.</summary>
    public bool? AlertingOnMissingData { get; init; }

    /// <summary>Gets <c>threshold</c>.</summary>
    [JsonRequired]
    public double? Threshold { get; init; }

    /// <summary>Gets <c>unit</c>.</summary>
    public string? Unit { get; init; }
}

/// <summary>Represents a metric event.</summary>
public sealed class MetricEvent : DynatraceModel
{
    /// <summary>Gets <c>metadata</c>.</summary>
    public ConfigurationMetadata? Metadata { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>metricId</c>.</summary>
    public string? MetricId { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    [JsonRequired]
    public string? Name { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    [JsonRequired]
    public string? Description { get; init; }

    /// <summary>Gets <c>aggregationType</c>.</summary>
    public string? AggregationType { get; init; }

    /// <summary>Gets <c>severity</c>.</summary>
    public string? Severity { get; init; }

    /// <summary>Gets <c>enabled</c>.</summary>
    [JsonRequired]
    public bool? Enabled { get; init; }

    /// <summary>Gets <c>disabledReason</c>.</summary>
    public string? DisabledReason { get; init; }

    /// <summary>Gets <c>warningReason</c>.</summary>
    public string? WarningReason { get; init; }

    /// <summary>Gets <c>alertingScope</c>.</summary>
    public IReadOnlyList<MetricEventAlertingScope> AlertingScope { get; set; } = [];

    /// <summary>Gets <c>metricDimensions</c>.</summary>
    public IReadOnlyList<MetricEventDimension> MetricDimensions { get; set; } = [];

    /// <summary>Gets <c>monitoringStrategy</c>.</summary>
    [JsonRequired]
    public MetricEventMonitoringStrategy? MonitoringStrategy { get; init; }

    /// <summary>Gets <c>primaryDimensionKey</c>.</summary>
    public string? PrimaryDimensionKey { get; init; }
}

/// <summary>A monitoring strategy whose type has no dedicated class.</summary>
public sealed class GenericMetricEventMonitoringStrategy : MetricEventMonitoringStrategy
{
}

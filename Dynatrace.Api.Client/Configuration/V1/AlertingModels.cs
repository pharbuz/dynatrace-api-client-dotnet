using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Represents an alerting profile tag filter.</summary>
public sealed class AlertingProfileTagFilter : DynatraceModel
{
    /// <summary>Gets <c>includeMode</c>.</summary>
    [JsonRequired]
    public string? IncludeMode { get; init; }

    /// <summary>Gets <c>tagFilters</c>.</summary>
    public IReadOnlyList<MeTag> TagFilters { get; set; } = [];
}

/// <summary>Represents an alerting profile severity rule.</summary>
public sealed class AlertingProfileSeverityRule : DynatraceModel
{
    /// <summary>Gets <c>severityLevel</c>.</summary>
    [JsonRequired]
    public string? SeverityLevel { get; init; }

    /// <summary>Gets <c>tagFilter</c>.</summary>
    [JsonRequired]
    public AlertingProfileTagFilter? TagFilter { get; init; }

    /// <summary>Gets <c>delayInMinutes</c>.</summary>
    [JsonRequired]
    public long? DelayInMinutes { get; init; }
}

/// <summary>Represents an alerting predefined event filter.</summary>
public sealed class AlertingPredefinedEventFilter : DynatraceModel
{
    /// <summary>Gets <c>eventType</c>.</summary>
    [JsonRequired]
    public string? EventType { get; init; }

    /// <summary>Gets <c>negate</c>.</summary>
    [JsonRequired]
    public bool? Negate { get; init; }
}

/// <summary>Represents an alerting custom text filter.</summary>
public sealed class AlertingCustomTextFilter : DynatraceModel
{
    /// <summary>Gets <c>enabled</c>.</summary>
    [JsonRequired]
    public bool? Enabled { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    [JsonRequired]
    public string? Value { get; init; }

    /// <summary>Gets <c>operator</c>.</summary>
    [JsonRequired]
    public string? Operator { get; init; }

    /// <summary>Gets <c>negate</c>.</summary>
    [JsonRequired]
    public bool? Negate { get; init; }

    /// <summary>Gets <c>caseInsensitive</c>.</summary>
    [JsonRequired]
    public bool? CaseInsensitive { get; init; }
}

/// <summary>Represents an alerting custom event filter.</summary>
public sealed class AlertingCustomEventFilter : DynatraceModel
{
    /// <summary>Gets <c>customTitleFilter</c>.</summary>
    public AlertingCustomTextFilter? CustomTitleFilter { get; init; }

    /// <summary>Gets <c>customDescriptionFilter</c>.</summary>
    public AlertingCustomTextFilter? CustomDescriptionFilter { get; init; }
}

/// <summary>Represents an alerting event type filter.</summary>
public sealed class AlertingEventTypeFilter : DynatraceModel
{
    /// <summary>Gets <c>predefinedEventFilter</c>.</summary>
    public AlertingPredefinedEventFilter? PredefinedEventFilter { get; init; }

    /// <summary>Gets <c>customEventFilter</c>.</summary>
    public AlertingCustomEventFilter? CustomEventFilter { get; init; }
}

/// <summary>Represents an alerting profile.</summary>
public sealed class AlertingProfile : DynatraceModel
{
    /// <summary>Gets <c>metadata</c>.</summary>
    public ConfigurationMetadata? Metadata { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>displayName</c>.</summary>
    [JsonRequired]
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>rules</c>.</summary>
    public IReadOnlyList<AlertingProfileSeverityRule> Rules { get; set; } = [];

    /// <summary>Gets <c>mzId</c>.</summary>
    [JsonPropertyName("mzId")]
    public string? ManagementZoneId { get; init; }

    /// <summary>Gets <c>eventTypeFilters</c>.</summary>
    public IReadOnlyList<AlertingEventTypeFilter> EventTypeFilters { get; set; } = [];
}

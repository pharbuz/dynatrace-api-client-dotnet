using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Represents a monitored entity filter.</summary>
public sealed class MonitoredEntityFilter : DynatraceModel
{
    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>mzId</c>.</summary>
    public string? MzId { get; init; }

    /// <summary>Gets <c>tags</c>.</summary>
    public IReadOnlyList<MeTag> Tags { get; set; } = [];

    /// <summary>Gets <c>tagCombination</c>.</summary>
    public string? TagCombination { get; init; }
}

/// <summary>Represents a scope.</summary>
public sealed class Scope : DynatraceModel
{
    /// <summary>Gets <c>entities</c>.</summary>
    public IReadOnlyList<string> Entities { get; set; } = [];

    /// <summary>Gets <c>matches</c>.</summary>
    public IReadOnlyList<MonitoredEntityFilter> Matches { get; set; } = [];
}

/// <summary>Represents a recurrence.</summary>
public sealed class Recurrence : DynatraceModel
{
    /// <summary>Gets <c>dayOfWeek</c>.</summary>
    public string? DayOfWeek { get; init; }

    /// <summary>Gets <c>dayOfMonth</c>.</summary>
    public long? DayOfMonth { get; init; }

    /// <summary>Gets <c>startTime</c>.</summary>
    public string? StartTime { get; init; }

    /// <summary>Gets <c>durationMinutes</c>.</summary>
    [JsonPropertyName("durationMinutes")]
    public long? Duration { get; init; }

    /// <summary>Creates a recurrence; the day of week is upper-cased.</summary>
    /// <param name="startTime">The daily start time, <c>HH:mm</c>.</param>
    /// <param name="durationMinutes">The duration in minutes.</param>
    /// <param name="dayOfWeek">The day of week for weekly windows, for example <c>monday</c>.</param>
    /// <param name="dayOfMonth">The day of month for monthly windows.</param>
    /// <returns>The recurrence.</returns>
    public static Recurrence Create(string startTime, long durationMinutes, string? dayOfWeek = null, long? dayOfMonth = null)
        => new()
        {
            StartTime = startTime,
            Duration = durationMinutes,
            DayOfWeek = dayOfWeek?.ToUpperInvariant(),
            DayOfMonth = dayOfMonth,
        };
}

/// <summary>Represents a schedule.</summary>
public sealed class Schedule : DynatraceModel
{
    /// <summary>Gets <c>recurrenceType</c>.</summary>
    public string? RecurrenceType { get; init; }

    /// <summary>Gets <c>recurrence</c>.</summary>
    public Recurrence? Recurrence { get; init; }

    /// <summary>Gets <c>start</c>.</summary>
    [JsonPropertyName("start")]
    public string? StartTime { get; init; }

    /// <summary>Gets <c>end</c>.</summary>
    [JsonPropertyName("end")]
    public string? EndTime { get; init; }

    /// <summary>Gets <c>zoneId</c>.</summary>
    public string? ZoneId { get; init; }

    /// <summary>
    /// Creates a schedule: a recurrence is added only when
    /// <paramref name="recurrenceType"/> is not <c>ONCE</c> and both the recurrence start time and duration are given.
    /// </summary>
    /// <param name="recurrenceType">The recurrence type: <c>ONCE</c>, <c>DAILY</c>, <c>WEEKLY</c> or <c>MONTHLY</c>.</param>
    /// <param name="start">The start, <c>yyyy-MM-dd HH:mm</c>.</param>
    /// <param name="end">The end, <c>yyyy-MM-dd HH:mm</c>.</param>
    /// <param name="zoneId">The time zone, for example <c>Europe/Vienna</c>.</param>
    /// <param name="recurrenceStartTime">The daily start time of the recurrence, <c>HH:mm</c>.</param>
    /// <param name="recurrenceDurationMinutes">The duration of the recurrence in minutes.</param>
    /// <param name="recurrenceDayOfWeek">The day of week for weekly windows.</param>
    /// <param name="recurrenceDayOfMonth">The day of month for monthly windows.</param>
    /// <returns>The schedule.</returns>
    public static Schedule Create(
        string recurrenceType,
        string start,
        string end,
        string zoneId,
        string? recurrenceStartTime = null,
        long? recurrenceDurationMinutes = null,
        string? recurrenceDayOfWeek = null,
        long? recurrenceDayOfMonth = null)
        => new()
        {
            RecurrenceType = recurrenceType,
            Recurrence = recurrenceType != "ONCE" && recurrenceStartTime is not null && recurrenceDurationMinutes is not null
                ? Recurrence.Create(recurrenceStartTime, recurrenceDurationMinutes.Value, recurrenceDayOfWeek, recurrenceDayOfMonth)
                : null,
            StartTime = start,
            EndTime = end,
            ZoneId = zoneId,
        };
}

/// <summary>Represents a maintenance window.</summary>
public sealed class MaintenanceWindow : DynatraceModel
{
    /// <summary>Gets <c>metadata</c>.</summary>
    public ConfigurationMetadata? Metadata { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>suppression</c>.</summary>
    public string? Suppression { get; init; }

    /// <summary>Gets <c>suppressSyntheticMonitorsExecution</c>.</summary>
    public bool? SuppressSyntheticMonitorsExecution { get; init; }

    /// <summary>Gets <c>scope</c>.</summary>
    public Scope? Scope { get; init; }

    /// <summary>Gets <c>schedule</c>.</summary>
    public Schedule? Schedule { get; init; }
}

/// <summary>Represents a maintenance window created.</summary>
public sealed class MaintenanceWindowCreated : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }
}

/// <summary>Represents a maintenance window stub.</summary>
public sealed class MaintenanceWindowStub : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }
}

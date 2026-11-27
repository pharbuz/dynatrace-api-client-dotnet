using System.Text.Json;
using System.Text.Json.Serialization;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents a log record.</summary>
public sealed class LogRecord : DynatraceModel
{
    /// <summary>Gets <c>additionalColumns</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalColumns { get; init; }

    /// <summary>Gets <c>eventType</c>.</summary>
    [JsonRequired]
    public string? EventType { get; init; }

    /// <summary>Gets <c>timestamp</c>.</summary>
    [JsonRequired]
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>Gets <c>content</c>.</summary>
    [JsonRequired]
    public string? Content { get; init; }

    /// <summary>Gets <c>status</c>.</summary>
    public string? Status { get; init; }
}

/// <summary>Represents an aggregated log.</summary>
public sealed class AggregatedLog : DynatraceModel
{
    /// <summary>Gets <c>aggregationResult</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AggregationResult { get; init; }

    /// <summary>Gets <c>warnings</c>.</summary>
    public string? Warnings { get; init; }
}

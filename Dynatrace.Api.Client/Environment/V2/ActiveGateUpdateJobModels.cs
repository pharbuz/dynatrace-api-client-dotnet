using System.Text.Json.Serialization;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents an update job list.</summary>
public sealed class UpdateJobList : DynatraceModel
{
    /// <summary>Gets <c>agId</c>.</summary>
    public string? AgId { get; init; }

    /// <summary>Gets <c>updateJobs</c>.</summary>
    public IReadOnlyList<UpdateJob> UpdateJobs { get; set; } = [];
}

/// <summary>Represents an update job.</summary>
public sealed class UpdateJob : DynatraceModel
{
    /// <summary>Gets <c>jobId</c>.</summary>
    public string? JobId { get; init; }

    /// <summary>Gets <c>jobState</c>.</summary>
    public string? JobState { get; init; }

    /// <summary>Gets <c>updateMethod</c>.</summary>
    public string? UpdateMethod { get; init; }

    /// <summary>Gets <c>updateType</c>.</summary>
    public string? UpdateType { get; init; }

    /// <summary>Gets <c>cancelable</c>.</summary>
    public bool? Cancelable { get; init; }

    /// <summary>Gets <c>startVersion</c>.</summary>
    public string? StartVersion { get; init; }

    /// <summary>Gets <c>targetVersion</c>.</summary>
    [JsonRequired]
    public string? TargetVersion { get; init; }

    /// <summary>Gets <c>agType</c>.</summary>
    public string? AgType { get; init; }

    /// <summary>Gets <c>environments</c>.</summary>
    public IReadOnlyList<string> Environments { get; set; } = [];

    /// <summary>Gets <c>error</c>.</summary>
    public string? Error { get; init; }

    /// <summary>Gets <c>timestamp</c>.</summary>
    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>Gets <c>duration</c> in milliseconds.</summary>
    [JsonPropertyName("duration")]
    public long? DurationMilliseconds { get; init; }

    /// <summary>Gets <see cref="DurationMilliseconds"/> as a time span.</summary>
    [JsonIgnore]
    public TimeSpan? Duration => DurationMilliseconds is { } ms ? TimeSpan.FromMilliseconds(ms) : null;
}

using System.Globalization;
using System.Text.Json.Serialization;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client;

/// <summary>
/// A point in time passed to Dynatrace: either an absolute instant or a string the API interprets, such as a
/// relative time (<c>now-2w</c>) or a timestamp you already formatted.
/// </summary>
/// <remarks>
/// Instants are formatted in UTC with milliseconds and without a time-zone
/// suffix (<c>2021-05-01T10:00:00.000</c>), or as Unix milliseconds where the API expects epoch values.
/// Strings are sent unchanged.
/// </remarks>
[JsonConverter(typeof(DynatraceTimeJsonConverter))]
public readonly struct DynatraceTime : IEquatable<DynatraceTime>
{
    private readonly string? _text;
    private readonly DateTimeOffset _instant;

    /// <summary>Initializes a value from an absolute instant.</summary>
    /// <param name="instant">The instant.</param>
    public DynatraceTime(DateTimeOffset instant)
    {
        _instant = instant;
        _text = null;
    }

    /// <summary>Initializes a value from text sent as-is, such as <c>now-2h</c>.</summary>
    /// <param name="text">The text.</param>
    /// <exception cref="ArgumentException"><paramref name="text"/> is empty.</exception>
    public DynatraceTime(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        _text = text;
        _instant = default;
    }

    /// <summary>Gets the instant, or <see langword="null"/> when the value is text.</summary>
    public DateTimeOffset? Instant => _text is null ? _instant : null;

    /// <summary>Gets the text, or <see langword="null"/> when the value is an instant.</summary>
    public string? Text => _text;

    /// <summary>Converts an instant.</summary>
    /// <param name="instant">The instant.</param>
    public static implicit operator DynatraceTime(DateTimeOffset instant) => new(instant);

    /// <summary>Converts text sent as-is.</summary>
    /// <param name="text">The text.</param>
    public static implicit operator DynatraceTime(string text) => new(text);

    /// <summary>Creates a value from an instant.</summary>
    /// <param name="instant">The instant.</param>
    /// <returns>The value.</returns>
    public static DynatraceTime FromDateTimeOffset(DateTimeOffset instant) => new(instant);

    /// <summary>Creates a value from text sent as-is.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The value.</returns>
    public static DynatraceTime FromString(string text) => new(text);

    /// <summary>Compares two values.</summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    /// <returns><see langword="true"/> when both are equal.</returns>
    public static bool operator ==(DynatraceTime left, DynatraceTime right) => left.Equals(right);

    /// <summary>Compares two values.</summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    /// <returns><see langword="true"/> when the values differ.</returns>
    public static bool operator !=(DynatraceTime left, DynatraceTime right) => !left.Equals(right);

    /// <summary>
    /// Formats the valuelike <c>timestamp_to_string</c>: UTC, milliseconds, no time-zone suffix;
    /// text unchanged.
    /// </summary>
    /// <returns>The formatted value.</returns>
    public string ToIsoString()
        => _text ?? _instant.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff", CultureInfo.InvariantCulture);

    /// <summary>Formats the valuelike <c>datetime_to_int64</c>: Unix milliseconds; text unchanged.</summary>
    /// <returns>The formatted value.</returns>
    public string ToUnixMillisecondsString()
        => _text ?? _instant.ToUnixTimeMilliseconds().ToString(CultureInfo.InvariantCulture);

    /// <inheritdoc />
    public bool Equals(DynatraceTime other)
        => _text is null ? other._text is null && _instant.Equals(other._instant) : string.Equals(_text, other._text, StringComparison.Ordinal);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is DynatraceTime other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => _text is null ? _instant.GetHashCode() : StringComparer.Ordinal.GetHashCode(_text);

    /// <inheritdoc />
    public override string ToString() => ToIsoString();
}

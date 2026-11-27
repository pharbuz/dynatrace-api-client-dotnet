using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Internal.Serialization;

/// <summary>
/// Reads Unix-millisecond timestamps given as a JSON number or numeric string and
/// writes them as a number.
/// </summary>
internal sealed class UnixMillisecondsConverter : JsonConverter<DateTimeOffset>
{
    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => UnixMilliseconds.FromMilliseconds(UnixMilliseconds.ReadMilliseconds(ref reader));

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
        => writer.WriteNumberValue(value.ToUnixTimeMilliseconds());
}

/// <summary>
/// Optional Unix-millisecond timestamps; <c>null</c> and <c>0</c> read as <see langword="null"/>.
/// </summary>
internal sealed class NullableUnixMillisecondsConverter : JsonConverter<DateTimeOffset?>
{
    public override bool HandleNull => true;

    public override DateTimeOffset? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        var milliseconds = UnixMilliseconds.ReadMilliseconds(ref reader);
        return milliseconds == 0 ? null : UnixMilliseconds.FromMilliseconds(milliseconds);
    }

    public override void Write(Utf8JsonWriter writer, DateTimeOffset? value, JsonSerializerOptions options)
    {
        if (value is { } instant)
        {
            writer.WriteNumberValue(instant.ToUnixTimeMilliseconds());
        }
        else
        {
            writer.WriteNullValue();
        }
    }
}

/// <summary>
/// An end time in Unix milliseconds where <c>-1</c> (still open), <c>0</c> and <c>null</c> read as
/// <see langword="null"/>.
/// </summary>
internal sealed class OpenEndMillisecondsConverter : JsonConverter<DateTimeOffset?>
{
    public override bool HandleNull => true;

    public override DateTimeOffset? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        var milliseconds = UnixMilliseconds.ReadMilliseconds(ref reader);
        return milliseconds is 0 or -1 ? null : UnixMilliseconds.FromMilliseconds(milliseconds);
    }

    public override void Write(Utf8JsonWriter writer, DateTimeOffset? value, JsonSerializerOptions options)
        => writer.WriteNumberValue(value is { } instant ? instant.ToUnixTimeMilliseconds() : -1);
}

/// <summary>
/// A list of Unix-millisecond timestamps; entries that are <c>null</c> or <c>0</c> are dropped.
/// </summary>
internal sealed class UnixMillisecondsListConverter : JsonConverter<IReadOnlyList<DateTimeOffset>>
{
    public override IReadOnlyList<DateTimeOffset> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
        {
            throw new JsonException("Expected an array of timestamps.");
        }

        var values = new List<DateTimeOffset>();
        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                continue;
            }

            var milliseconds = UnixMilliseconds.ReadMilliseconds(ref reader);
            if (milliseconds != 0)
            {
                values.Add(UnixMilliseconds.FromMilliseconds(milliseconds));
            }
        }

        return values;
    }

    public override void Write(Utf8JsonWriter writer, IReadOnlyList<DateTimeOffset> value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        foreach (var instant in value)
        {
            writer.WriteNumberValue(instant.ToUnixTimeMilliseconds());
        }

        writer.WriteEndArray();
    }
}

/// <summary>
/// ISO-8601 UTC timestamps, read with or without milliseconds and written as
/// <c>yyyy-MM-ddTHH:mm:ss.fffZ</c>.
/// </summary>
internal sealed class IsoTimestampConverter : JsonConverter<DateTimeOffset>
{
    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String &&
            DateTimeOffset.TryParse(
                reader.GetString(),
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                out var value))
        {
            return value;
        }

        throw new JsonException("Expected an ISO-8601 timestamp string.");
    }

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture));
}

/// <summary>Writes <see cref="DynatraceTime"/> in the API's ISO format; reads any string.</summary>
internal sealed class DynatraceTimeJsonConverter : JsonConverter<DynatraceTime>
{
    public override DynatraceTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => reader.TokenType == JsonTokenType.String && reader.GetString() is { Length: > 0 } text
            ? new DynatraceTime(text)
            : throw new JsonException("Expected a non-empty time string.");

    public override void Write(Utf8JsonWriter writer, DynatraceTime value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToIsoString());
}

internal static class UnixMilliseconds
{
    internal static long ReadMilliseconds(ref Utf8JsonReader reader)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Number when reader.TryGetInt64(out var integer):
                return integer;
            case JsonTokenType.Number when reader.TryGetDouble(out var real) && double.IsFinite(real):
                return (long)real;
            case JsonTokenType.String
                when long.TryParse(reader.GetString(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var parsed):
                return parsed;
        }

        throw new JsonException("Expected a Unix millisecond timestamp.");
    }

    internal static DateTimeOffset FromMilliseconds(long milliseconds)
    {
        try
        {
            return DateTimeOffset.FromUnixTimeMilliseconds(milliseconds);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            throw new JsonException("The Unix millisecond timestamp is out of range.", exception);
        }
    }
}

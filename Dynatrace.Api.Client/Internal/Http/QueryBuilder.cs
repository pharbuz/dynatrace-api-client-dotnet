using System.Globalization;
using System.Text;

namespace Dynatrace.Api.Client.Internal.Http;

/// <summary>
/// Builds a query string: <see langword="null"/> values are
/// dropped, booleans are <c>true</c>/<c>false</c>, sequences become repeated keys, and insertion order is kept.
/// </summary>
/// <remarks>
/// Names and values are percent-encoded with <see cref="Uri.EscapeDataString(string)"/>: RFC 3986 unreserved
/// characters stay literal and everything else, including space (<c>%20</c>), is encoded.
/// </remarks>
internal sealed class QueryBuilder
{
    private readonly List<KeyValuePair<string, string>> _items = [];

    internal IReadOnlyList<KeyValuePair<string, string>> Items => _items;

    internal bool IsEmpty => _items.Count == 0;

    internal QueryBuilder Add(string name, string? value)
    {
        if (value is not null)
        {
            _items.Add(new(name, value));
        }

        return this;
    }

    internal QueryBuilder Add(string name, bool? value)
        => value is { } flag ? Add(name, flag ? "true" : "false") : this;

    internal QueryBuilder Add(string name, int? value)
        => value is { } number ? Add(name, number.ToString(CultureInfo.InvariantCulture)) : this;

    internal QueryBuilder Add(string name, long? value)
        => value is { } number ? Add(name, number.ToString(CultureInfo.InvariantCulture)) : this;

    internal QueryBuilder Add(string name, double? value)
        => value is { } number ? Add(name, FormatDouble(number)) : this;

    /// <summary>Adds one entry per element (repeated keys), skipping <see langword="null"/> elements.</summary>
    internal QueryBuilder Add(string name, IEnumerable<string?>? values)
    {
        foreach (var value in values ?? [])
        {
            Add(name, value);
        }

        return this;
    }

    /// <summary>Adds a single comma-joined value, only when the sequence has elements.</summary>
    internal QueryBuilder AddCommaJoined(string name, IEnumerable<string>? values)
    {
        var joined = values is null ? null : string.Join(',', values);
        return string.IsNullOrEmpty(joined) ? this : Add(name, joined);
    }

    /// <summary>Adds a time formattedlike <c>timestamp_to_string</c>.</summary>
    internal QueryBuilder AddIso(string name, DynatraceTime? value) => Add(name, value?.ToIsoString());

    /// <summary>Adds a time formattedlike <c>datetime_to_int64</c>.</summary>
    internal QueryBuilder AddUnixMilliseconds(string name, DynatraceTime? value)
        => Add(name, value?.ToUnixMillisecondsString());

    /// <summary>
    /// Merges another query: every key of <paramref name="other"/> replaces all existing values of
    /// that key at the position of its first occurrence; new keys are appended.
    /// </summary>
    internal QueryBuilder Merge(QueryBuilder other)
    {
        ArgumentNullException.ThrowIfNull(other);
        foreach (var group in other._items.GroupBy(item => item.Key, StringComparer.Ordinal))
        {
            var index = _items.FindIndex(item => item.Key == group.Key);
            _items.RemoveAll(item => item.Key == group.Key);
            if (index < 0 || index > _items.Count)
            {
                index = _items.Count;
            }

            _items.InsertRange(index, group);
        }

        return this;
    }

    public override string ToString()
    {
        var builder = new StringBuilder();
        foreach (var (name, value) in _items)
        {
            if (builder.Length > 0)
            {
                builder.Append('&');
            }

            builder.Append(Uri.EscapeDataString(name)).Append('=').Append(Uri.EscapeDataString(value));
        }

        return builder.ToString();
    }

    /// <summary>Formatslike <c>str(float)</c> for ordinary values (<c>1.0</c>, <c>0.25</c>).</summary>
    internal static string FormatDouble(double value)
    {
        var text = value.ToString("R", CultureInfo.InvariantCulture);
        return double.IsFinite(value) && text.AsSpan().IndexOfAny(".E") < 0 ? text + ".0" : text;
    }
}

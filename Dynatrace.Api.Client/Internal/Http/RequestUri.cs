namespace Dynatrace.Api.Client.Internal.Http;

internal static class RequestUri
{
    /// <summary>Validates an absolute HTTPS base address and normalizes it to end with a slash.</summary>
    internal static Uri ValidateEndpoint(Uri? endpoint, string parameterName)
    {
        ArgumentNullException.ThrowIfNull(endpoint, parameterName);
        if (!endpoint.IsAbsoluteUri || endpoint.Scheme != Uri.UriSchemeHttps ||
            endpoint.UserInfo.Length != 0 || endpoint.Query.Length != 0 || endpoint.Fragment.Length != 0)
        {
            throw new ArgumentException(
                "Use an absolute HTTPS address without user information, query or fragment.", parameterName);
        }

        return endpoint.AbsoluteUri.EndsWith('/') ? endpoint : new Uri(endpoint.AbsoluteUri + "/");
    }

    // RFC 3986 sub-delims plus ':' and '@' are legal inside a path segment and are sent raw.
    private static readonly (string Escaped, string Literal)[] SegmentLiterals =
    [
        ("%21", "!"), ("%24", "$"), ("%26", "&"), ("%27", "'"), ("%28", "("), ("%29", ")"), ("%2A", "*"),
        ("%2B", "+"), ("%2C", ","), ("%3B", ";"), ("%3D", "="), ("%3A", ":"), ("%40", "@"),
    ];

    /// <summary>
    /// Escapes one path segment: characters legal in a segment (unreserved, sub-delims, <c>:</c>, <c>@</c>) stay
    /// literal; <c>/</c>, <c>?</c>, <c>#</c>, <c>%</c>, spaces and non-ASCII
    /// characters are percent-encoded. Rejects empty and dot segments.
    /// </summary>
    internal static string Segment(string value, string parameterName = "value")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        if (value is "." or "..")
        {
            throw new ArgumentException("The value cannot be a dot path segment.", parameterName);
        }

        var escaped = Uri.EscapeDataString(value);
        foreach (var (encoded, literal) in SegmentLiterals)
        {
            escaped = escaped.Replace(encoded, literal, StringComparison.Ordinal);
        }

        return escaped;
    }

    /// <summary>
    /// Accepts a segment the caller already percent-encoded and inserts it verbatim;
    /// rejects characters that would change the path structure.
    /// </summary>
    internal static string PreEncodedSegment(string value, string parameterName = "value")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        if (value is "." or ".." || value.AsSpan().IndexOfAny("/?#\\ ") >= 0 || value.Any(char.IsControl))
        {
            throw new ArgumentException("The value must be a single, already encoded path segment.", parameterName);
        }

        return value;
    }

    /// <summary>Combines the endpoint with a relative, escaped path and an optional query.</summary>
    internal static Uri Build(Uri endpoint, string relativePath, QueryBuilder? query)
    {
        var path = relativePath.TrimStart('/');
        var queryText = query?.ToString();
        return new Uri(endpoint, string.IsNullOrEmpty(queryText) ? path : $"{path}?{queryText}");
    }
}

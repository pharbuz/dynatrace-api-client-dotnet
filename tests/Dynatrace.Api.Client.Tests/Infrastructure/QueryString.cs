namespace Dynatrace.Api.Client.Tests.Infrastructure;

/// <summary>Parses a URI query into ordered, percent-decoded name/value pairs.</summary>
public static class QueryString
{
    /// <remarks>A <c>+</c> stays literal: the client encodes spaces as <c>%20</c>, like httpx.</remarks>
    public static IReadOnlyList<KeyValuePair<string, string>> Parse(string query)
    {
        var trimmed = query.StartsWith('?') ? query[1..] : query;
        if (trimmed.Length == 0)
        {
            return [];
        }

        var pairs = new List<KeyValuePair<string, string>>();
        foreach (var part in trimmed.Split('&'))
        {
            if (part.Length == 0)
            {
                continue;
            }

            var separator = part.IndexOf('=', StringComparison.Ordinal);
            var name = separator < 0 ? part : part[..separator];
            var value = separator < 0 ? string.Empty : part[(separator + 1)..];
            pairs.Add(new(Uri.UnescapeDataString(name), Uri.UnescapeDataString(value)));
        }

        return pairs;
    }
}

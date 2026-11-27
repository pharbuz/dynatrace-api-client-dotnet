using System.Text.Json.Nodes;

namespace Dynatrace.Api.Client.Internal.Serialization;

/// <summary>Builds JSON request bodies; null members are left out (D-08).</summary>
internal static class JsonBody
{
    internal static JsonObject Set(this JsonObject node, string key, JsonNode? value)
    {
        if (value is not null)
        {
            node[key] = value;
        }

        return node;
    }

    internal static JsonArray? Array<T>(IEnumerable<T>? items, Func<T, JsonNode?> map)
        => items is null ? null : new JsonArray([.. items.Select(map)]);

    internal static JsonArray? Strings(IEnumerable<string>? items) => Array(items, item => JsonValue.Create(item));

    internal static JsonObject? Map(IReadOnlyDictionary<string, string>? map)
    {
        if (map is null)
        {
            return null;
        }

        var node = new JsonObject();
        foreach (var (key, value) in map)
        {
            node[key] = value;
        }

        return node;
    }

    /// <summary>Converts an instant to Unix milliseconds.</summary>
    internal static long Milliseconds(DateTimeOffset instant) => instant.ToUnixTimeMilliseconds();
}

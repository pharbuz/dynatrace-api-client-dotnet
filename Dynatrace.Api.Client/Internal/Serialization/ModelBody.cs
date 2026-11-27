using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using Dynatrace.Api.Client.Internal.Http;

namespace Dynatrace.Api.Client.Internal.Serialization;

/// <summary>
/// Builds request bodies from models: the model is serialized (null members omitted, unknown response fields kept),
/// then the top-level keys the operation does not send are removed and an optional edit applies the remaining rules. The body is captured when the request is created.
/// </summary>
internal static class ModelBody
{
    internal static Func<HttpContent> From<T>(T model, JsonTypeInfo<T> typeInfo, Action<JsonObject>? edit = null, params string[] omit)
        => Content(Node(model, typeInfo, edit, omit));

    internal static JsonObject Node<T>(T model, JsonTypeInfo<T> typeInfo, Action<JsonObject>? edit = null, params string[] omit)
    {
        ArgumentNullException.ThrowIfNull(model);
        var node = JsonSerializer.SerializeToNode(model, typeInfo) as JsonObject
            ?? throw new ArgumentException("The model must serialize to a JSON object.", nameof(model));
        foreach (var key in omit)
        {
            node.Remove(key);
        }

        edit?.Invoke(node);
        return node;
    }

    internal static Func<HttpContent> Content(JsonNode node)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            node.WriteTo(writer);
        }

        return Contents.Bytes(stream.ToArray(), Contents.JsonUtf8);
    }

    /// <summary>Removes every top-level key except <paramref name="keys"/> (the keys the operation sends).</summary>
    internal static void KeepOnly(JsonObject node, params string[] keys)
    {
        foreach (var name in node.Select(property => property.Key).Where(name => !keys.Contains(name, StringComparer.Ordinal)).ToList())
        {
            node.Remove(name);
        }
    }

    /// <summary>Removes <paramref name="key"/> when it holds an empty array.</summary>
    internal static void RemoveIfEmptyArray(JsonObject node, string key)
    {
        if (node[key] is JsonArray { Count: 0 })
        {
            node.Remove(key);
        }
    }

    internal static string ToJsonString(JsonNode node)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            node.WriteTo(writer);
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }
}

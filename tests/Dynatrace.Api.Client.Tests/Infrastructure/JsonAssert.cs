using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Infrastructure;

/// <summary>
/// Semantic JSON comparison: property order is ignored, and object properties whose value is
/// <c>null</c> are treated as absent.
/// </summary>
public static class JsonAssert
{
    public static void Equivalent(string expectedJson, string? actualJson)
    {
        Assert.NotNull(actualJson);
        var expected = Normalize(JsonNode.Parse(expectedJson));
        var actual = Normalize(JsonNode.Parse(actualJson));
        if (!JsonNode.DeepEquals(expected, actual))
        {
            Assert.Fail($"JSON differs.{System.Environment.NewLine}Expected: {Write(expected)}{System.Environment.NewLine}Actual:   {Write(actual)}");
        }
    }

    public static bool AreEquivalent(string expectedJson, string actualJson)
        => JsonNode.DeepEquals(Normalize(JsonNode.Parse(expectedJson)), Normalize(JsonNode.Parse(actualJson)));

    private static JsonNode? Normalize(JsonNode? node) => node switch
    {
        JsonObject obj => NormalizeObject(obj),
        JsonArray array => new JsonArray([.. array.Select(item => Normalize(item))]),
        null => null,
        _ => node.DeepClone(),
    };

    private static JsonObject NormalizeObject(JsonObject obj)
    {
        var result = new JsonObject();
        foreach (var (name, value) in obj.OrderBy(property => property.Key, StringComparer.Ordinal))
        {
            if (value is not null)
            {
                result[name] = Normalize(value);
            }
        }

        return result;
    }

    private static string Write(JsonNode? node)
    {
        if (node is null)
        {
            return "null";
        }

        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            node.WriteTo(writer);
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }
}

using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Internal.Serialization;

/// <summary>
/// Reads a polymorphic base type by looking at a string property (for example <c>tileType</c>) and deserializing the
/// whole object as the matching derived type; unknown values use a fallback type.
/// The discriminator stays a normal property. Register the converter in the context options (not on the type), so
/// derived types keep their default handling.
/// </summary>
internal abstract class DiscriminatorJsonConverter<TBase> : JsonConverter<TBase>
    where TBase : class
{
    protected abstract string DiscriminatorProperty { get; }

    protected abstract Type FallbackType { get; }

    public override bool CanConvert(Type typeToConvert) => typeToConvert == typeof(TBase);

    public override TBase? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
        {
            throw new JsonException($"Expected a JSON object for {typeof(TBase).Name}.");
        }

        string? discriminator = null;
        foreach (var property in root.EnumerateObject())
        {
            if (string.Equals(property.Name, DiscriminatorProperty, StringComparison.OrdinalIgnoreCase) &&
                property.Value.ValueKind == JsonValueKind.String)
            {
                discriminator = property.Value.GetString();
                break;
            }
        }

        var target = (discriminator is null ? null : Resolve(discriminator)) ?? FallbackType;
        return (TBase?)root.Deserialize(options.GetTypeInfo(target));
    }

    public override void Write(Utf8JsonWriter writer, TBase value, JsonSerializerOptions options)
    {
        var runtimeType = value.GetType() == typeof(TBase) ? FallbackType : value.GetType();
        JsonSerializer.Serialize(writer, value, options.GetTypeInfo(runtimeType));
    }

    protected abstract Type? Resolve(string discriminator);
}

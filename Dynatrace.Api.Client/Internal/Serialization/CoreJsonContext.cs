using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Internal.Serialization;

/// <summary>
/// Free-form JSON shared by all API families. Every family context uses the same
/// <see cref="JsonSourceGenerationOptionsAttribute"/> settings (decision D-06).
/// </summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    AllowOutOfOrderMetadataProperties = true,
    GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(JsonElement))]
[JsonSerializable(typeof(IReadOnlyList<JsonElement>))]
[JsonSerializable(typeof(IReadOnlyList<string>))]
internal sealed partial class CoreJsonContext : JsonSerializerContext;

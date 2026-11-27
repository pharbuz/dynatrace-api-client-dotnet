using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client;

/// <summary>
/// Base class of response models. Properties the model does not declare are kept in
/// <see cref="AdditionalProperties"/>, so no part of a response is lost.
/// </summary>
public abstract class DynatraceModel
{
    /// <summary>Gets the response properties this model does not declare, keyed by their JSON name.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}

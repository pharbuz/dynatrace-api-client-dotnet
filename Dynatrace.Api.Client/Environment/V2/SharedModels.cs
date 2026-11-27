using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents a management zone.</summary>
public sealed class ManagementZone : DynatraceModel
{
    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    [JsonRequired]
    public string? Id { get; init; }
}

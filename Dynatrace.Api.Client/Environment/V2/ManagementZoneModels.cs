using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents management zone details.</summary>
public sealed class ManagementZoneDetails : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    [JsonRequired]
    public string? Id { get; init; }
}

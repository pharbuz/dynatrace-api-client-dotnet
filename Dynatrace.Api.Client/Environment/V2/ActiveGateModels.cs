using System.Text.Json;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents an ActiveGate.</summary>
public sealed class ActiveGate : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>networkAddresses</c>.</summary>
    public IReadOnlyList<string> NetworkAddresses { get; set; } = [];

    /// <summary>Gets <c>osType</c>.</summary>
    public string? OsType { get; init; }

    /// <summary>Gets <c>autoUpdateStatus</c>.</summary>
    public string? AutoUpdateStatus { get; init; }

    /// <summary>Gets <c>offlineSince</c>.</summary>
    public long? OfflineSince { get; init; }

    /// <summary>Gets <c>version</c>.</summary>
    public string? Version { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>hostname</c>.</summary>
    public string? Hostname { get; init; }

    /// <summary>Gets <c>mainEnvironment</c>.</summary>
    public string? MainEnvironment { get; init; }

    /// <summary>Gets <c>environments</c>.</summary>
    public IReadOnlyList<string> Environments { get; set; } = [];

    /// <summary>Gets <c>networkZone</c>.</summary>
    public string? NetworkZone { get; init; }

    /// <summary>Gets <c>group</c>.</summary>
    public string? Group { get; init; }

    /// <summary>Gets <c>modules</c>.</summary>
    public IReadOnlyList<ActiveGateModule> Modules { get; set; } = [];
}

/// <summary>Represents an ActiveGate module.</summary>
public sealed class ActiveGateModule : DynatraceModel
{
    /// <summary>Gets <c>misconfigured</c>.</summary>
    public bool? Misconfigured { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>attributes</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Attributes { get; init; }

    /// <summary>Gets <c>enabled</c>.</summary>
    public bool? Enabled { get; init; }

    /// <summary>Gets <c>version</c>.</summary>
    public string? Version { get; init; }
}

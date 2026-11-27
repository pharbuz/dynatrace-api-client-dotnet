using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>OneAgent connection information.</summary>
public sealed class ConnectionInfo : DynatraceModel
{
    /// <summary>Gets <c>tenantUUID</c>.</summary>
    [JsonPropertyName("tenantUUID")]
    [JsonRequired]
    public string? TenantUuid { get; init; }

    /// <summary>Gets <c>tenantToken</c>.</summary>
    [JsonRequired]
    public string? TenantToken { get; init; }

    /// <summary>Gets <c>communicationEndpoints</c>; empty when absent.</summary>
    public IReadOnlyList<string> CommunicationEndpoints { get; set; } = [];

    /// <summary>Gets <c>formattedCommunicationEndpoints</c>.</summary>
    [JsonRequired]
    public string? FormattedCommunicationEndpoints { get; init; }
}

/// <summary>Latest OneAgent installer version.</summary>
public sealed class InstallerMetaInfoDto : DynatraceModel
{
    /// <summary>Gets <c>latestAgentVersion</c>.</summary>
    [JsonRequired]
    public string? LatestAgentVersion { get; init; }
}

/// <summary>Available OneAgent installer versions.</summary>
public sealed class AgentInstallerVersions : DynatraceModel
{
    /// <summary>Gets <c>availableVersions</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<string>? AvailableVersions { get; init; }
}

/// <summary>ActiveGate connection information.</summary>
public sealed class ActiveGateConnectionInfo : DynatraceModel
{
    /// <summary>Gets <c>tenantUUID</c>.</summary>
    [JsonPropertyName("tenantUUID")]
    [JsonRequired]
    public string? TenantUuid { get; init; }

    /// <summary>Gets <c>tenantToken</c>.</summary>
    [JsonRequired]
    public string? TenantToken { get; init; }

    /// <summary>Gets <c>communicationEndpoints</c>, a comma-separated string.</summary>
    [JsonRequired]
    public string? CommunicationEndpoints { get; init; }
}

/// <summary>Available ActiveGate installer versions.</summary>
public sealed class ActiveGateInstallerVersions : DynatraceModel
{
    /// <summary>Gets <c>availableVersions</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<string>? AvailableVersions { get; init; }
}

/// <summary>Checksum of a BOSH release.</summary>
public sealed class BoshReleaseChecksum : DynatraceModel
{
    /// <summary>Gets <c>sha256</c>.</summary>
    [JsonPropertyName("sha256")]
    [JsonRequired]
    public string? Sha256 { get; init; }
}

/// <summary>Available BOSH release versions.</summary>
public sealed class BoshReleaseAvailableVersions : DynatraceModel
{
    /// <summary>Gets <c>availableVersions</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<string>? AvailableVersions { get; init; }
}

/// <summary>Latest AWS Lambda layer names.</summary>
public sealed class LatestLambdaLayerNames : DynatraceModel
{
    /// <summary>Gets <c>java</c>.</summary>
    [JsonRequired]
    public string? Java { get; init; }

    /// <summary>Gets <c>python</c>.</summary>
    [JsonRequired]
    public string? Python { get; init; }

    /// <summary>Gets <c>nodejs</c>.</summary>
    [JsonRequired]
    public string? Nodejs { get; init; }
}

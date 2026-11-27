using System.Text.Json.Serialization.Metadata;
using Dynatrace.Api.Client.Internal.Http;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.EnvironmentV1JsonContext;

namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>OneAgent, ActiveGate, BOSH, Lambda and orchestration deployment.</summary>
public sealed class DeploymentClient
{
    private const string AgentPath = "api/v1/deployment/installer/agent";
    private const string GatewayPath = "api/v1/deployment/installer/gateway";
    private const string BoshPath = "api/v1/deployment/boshrelease";
    private const string OrchestrationPath = "api/v1/deployment/orchestration/agent";
    private readonly DynatraceTransport _transport;

    internal DeploymentClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Gets the latest OneAgent installer version.</summary>
    /// <param name="osType">The operating system, for example <c>unix</c>.</param>
    /// <param name="installerType">The installer type, for example <c>paas</c>.</param>
    /// <param name="flavor">The flavor (<c>flavor</c>).</param>
    /// <param name="arch">The architecture (<c>arch</c>).</param>
    /// <param name="bitness">The bitness (<c>bitness</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The latest version.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<InstallerMetaInfoDto> GetAgentInstallerLatestMetaInfoAsync(
        string osType, string installerType, string? flavor = null, string? arch = null, string? bitness = null, CancellationToken cancellationToken = default)
        => Get(
            $"{AgentPath}/{Seg(osType, nameof(osType))}/{Seg(installerType, nameof(installerType))}/latest/metainfo",
            "EnvironmentV1.Deployment.GetAgentInstallerLatestMetaInfo",
            Ctx.Default.InstallerMetaInfoDto,
            new QueryBuilder().Add("flavor", flavor).Add("arch", arch).Add("bitness", bitness),
            cancellationToken);

    /// <summary>Downloads a OneAgent installer. Dispose the result.</summary>
    /// <param name="osType">The operating system.</param>
    /// <param name="installerType">The installer type.</param>
    /// <param name="options">The version and filters; defaults download the latest version.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The streamed installer, or status <c>304 Not Modified</c> with an empty stream when the ETag matched.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatraceBinaryResponse> GetAgentInstallerAsync(
        string osType, string installerType, AgentInstallerDownloadOptions? options = null, CancellationToken cancellationToken = default)
    {
        options ??= new AgentInstallerDownloadOptions();
        var query = new QueryBuilder()
            .Add("flavor", options.Flavor)
            .Add("arch", options.Arch)
            .Add("bitness", options.Bitness)
            .Add("include", options.Include is { Count: > 0 } include ? string.Join("&include=", include) : null)
            .Add("skipMetadata", options.SkipMetadata)
            .Add("networkZone", options.NetworkZone);
        return Download(
            $"{AgentPath}/{Seg(osType, nameof(osType))}/{Seg(installerType, nameof(installerType))}/{VersionSegment(options.Version)}",
            "EnvironmentV1.Deployment.GetAgentInstaller",
            query,
            options.IfNoneMatch,
            cancellationToken);
    }

    /// <summary>Gets the OneAgent connection information.</summary>
    /// <param name="networkZone">The network zone (<c>networkZone</c>); <c>default</c>, <see langword="null"/> to omit it.</param>
    /// <param name="version">The OneAgent version (<c>version</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The connection information.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ConnectionInfo> GetAgentInstallerConnectionInfoAsync(
        string? networkZone = "default", string? version = null, CancellationToken cancellationToken = default)
        => Get(
            $"{AgentPath}/connectioninfo",
            "EnvironmentV1.Deployment.GetAgentInstallerConnectionInfo",
            Ctx.Default.ConnectionInfo,
            new QueryBuilder().Add("networkZone", networkZone).Add("version", version),
            cancellationToken);

    /// <summary>Gets the OneAgent communication endpoints as plain text.</summary>
    /// <param name="networkZone">The network zone (<c>networkZone</c>); <c>default</c>, <see langword="null"/> to omit it.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The endpoints, as returned.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<string> GetAgentInstallerConnectionEndpointsAsync(string? networkZone = "default", CancellationToken cancellationToken = default)
        => _transport.SendTextAsync(
            new DynatraceRequest(HttpMethod.Get, $"{AgentPath}/connectioninfo/endpoints", "EnvironmentV1.Deployment.GetAgentInstallerConnectionEndpoints")
            {
                Query = new QueryBuilder().Add("networkZone", networkZone),
                Accept = "*/*",
            },
            cancellationToken);

    /// <summary>Lists the available OneAgent installer versions.</summary>
    /// <param name="osType">The operating system.</param>
    /// <param name="installerType">The installer type.</param>
    /// <param name="flavor">The flavor (<c>flavor</c>).</param>
    /// <param name="arch">The architecture (<c>arch</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The versions.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AgentInstallerVersions> ListAgentInstallerVersionsAsync(
        string osType, string installerType, string? flavor = null, string? arch = null, CancellationToken cancellationToken = default)
        => Get(
            $"{AgentPath}/versions/{Seg(osType, nameof(osType))}/{Seg(installerType, nameof(installerType))}",
            "EnvironmentV1.Deployment.ListAgentInstallerVersions",
            Ctx.Default.AgentInstallerVersions,
            new QueryBuilder().Add("flavor", flavor).Add("arch", arch),
            cancellationToken);

    /// <summary>Gets the ActiveGate connection information.</summary>
    /// <param name="networkZone">The network zone (<c>networkZone</c>); <c>default</c>, <see langword="null"/> to omit it.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The connection information.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ActiveGateConnectionInfo> GetGatewayInstallerConnectionInfoAsync(string? networkZone = "default", CancellationToken cancellationToken = default)
        => Get(
            $"{GatewayPath}/connectioninfo",
            "EnvironmentV1.Deployment.GetGatewayInstallerConnectionInfo",
            Ctx.Default.ActiveGateConnectionInfo,
            new QueryBuilder().Add("networkZone", networkZone),
            cancellationToken);

    /// <summary>Lists the available ActiveGate installer versions.</summary>
    /// <param name="osType">The operating system.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The versions.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ActiveGateInstallerVersions> ListGatewayInstallerVersionsAsync(string osType, CancellationToken cancellationToken = default)
        => Get(
            $"{GatewayPath}/versions/{Seg(osType, nameof(osType))}",
            "EnvironmentV1.Deployment.ListGatewayInstallerVersions",
            Ctx.Default.ActiveGateInstallerVersions,
            null,
            cancellationToken);

    /// <summary>Downloads an ActiveGate installer. Dispose the result.</summary>
    /// <param name="osType">The operating system.</param>
    /// <param name="version">The version, or <c>latest</c>; other values become <c>version/{version}</c>.</param>
    /// <param name="ifNoneMatch">An ETag; Dynatrace answers <c>304 Not Modified</c> when it matches.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The streamed installer, or status <c>304 Not Modified</c> with an empty stream.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatraceBinaryResponse> GetGatewayInstallerAsync(
        string osType, string version = "latest", string? ifNoneMatch = null, CancellationToken cancellationToken = default)
        => Download(
            $"{GatewayPath}/{Seg(osType, nameof(osType))}/{VersionSegment(version)}",
            "EnvironmentV1.Deployment.GetGatewayInstaller",
            null,
            ifNoneMatch,
            cancellationToken);

    /// <summary>Lists the available BOSH release versions.</summary>
    /// <param name="osType">The operating system.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The versions.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<BoshReleaseAvailableVersions> ListBoshReleaseAgentVersionsAsync(string osType, CancellationToken cancellationToken = default)
        => Get(
            $"{BoshPath}/versions/{Seg(osType, nameof(osType))}",
            "EnvironmentV1.Deployment.ListBoshReleaseAgentVersions",
            Ctx.Default.BoshReleaseAvailableVersions,
            null,
            cancellationToken);

    /// <summary>Gets the checksum of a BOSH release.</summary>
    /// <param name="osType">The operating system.</param>
    /// <param name="version">The version.</param>
    /// <param name="skipMetadata">Whether to skip OneAgent metadata (<c>skipMetadata</c>).</param>
    /// <param name="networkZone">The network zone (<c>networkZone</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The checksum.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<BoshReleaseChecksum> GetBoshReleaseAgentChecksumAsync(
        string osType, string version, bool? skipMetadata = null, string? networkZone = null, CancellationToken cancellationToken = default)
        => Get(
            $"{BoshPath}/agent/{Seg(osType, nameof(osType))}/version/{Seg(version, nameof(version))}/checksum",
            "EnvironmentV1.Deployment.GetBoshReleaseAgentChecksum",
            Ctx.Default.BoshReleaseChecksum,
            new QueryBuilder().Add("skipMetadata", skipMetadata).Add("networkZone", networkZone),
            cancellationToken);

    /// <summary>Downloads a BOSH release. Dispose the result.</summary>
    /// <param name="osType">The operating system.</param>
    /// <param name="version">The version.</param>
    /// <param name="skipMetadata">Whether to skip OneAgent metadata (<c>skipMetadata</c>).</param>
    /// <param name="networkZone">The network zone (<c>networkZone</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The streamed release.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatraceBinaryResponse> GetBoshReleaseAgentAsync(
        string osType, string version, bool? skipMetadata = null, string? networkZone = null, CancellationToken cancellationToken = default)
        => Download(
            $"{BoshPath}/agent/{Seg(osType, nameof(osType))}/version/{Seg(version, nameof(version))}",
            "EnvironmentV1.Deployment.GetBoshReleaseAgent",
            new QueryBuilder().Add("skipMetadata", skipMetadata).Add("networkZone", networkZone),
            null,
            cancellationToken);

    /// <summary>Gets the latest AWS Lambda layer names.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The layer names.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<LatestLambdaLayerNames> GetLambdaAgentVersionsAsync(CancellationToken cancellationToken = default)
        => Get("api/v1/deployment/lambda/agent/latest", "EnvironmentV1.Deployment.GetLambdaAgentVersions", Ctx.Default.LatestLambdaLayerNames, null, cancellationToken);

    /// <summary>Downloads an orchestration agent. Dispose the result.</summary>
    /// <param name="orchestrationType">The orchestration type.</param>
    /// <param name="version">The version, or <c>latest</c>; other values become <c>version/{version}</c>.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The streamed agent.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatraceBinaryResponse> GetOrchestrationAgentAsync(string orchestrationType, string version = "latest", CancellationToken cancellationToken = default)
        => Download(
            $"{OrchestrationPath}/{Seg(orchestrationType, nameof(orchestrationType))}/{VersionSegment(version)}",
            "EnvironmentV1.Deployment.GetOrchestrationAgent",
            null,
            null,
            cancellationToken);

    /// <summary>Downloads the signature of an orchestration agent. Dispose the result.</summary>
    /// <param name="orchestrationType">The orchestration type.</param>
    /// <param name="version">The version, or <c>latest</c>; other values become <c>version/{version}</c>.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The streamed signature.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatraceBinaryResponse> GetOrchestrationAgentSignatureAsync(
        string orchestrationType, string version = "latest", CancellationToken cancellationToken = default)
        => Download(
            $"{OrchestrationPath}/{Seg(orchestrationType, nameof(orchestrationType))}/{VersionSegment(version)}/signature",
            "EnvironmentV1.Deployment.GetOrchestrationAgentSignature",
            null,
            null,
            cancellationToken);

    private static string Seg(string value, string parameterName) => RequestUri.Segment(value, parameterName);

    /// <summary><c>latest</c> stays, any other version becomes <c>version/{version}</c>.</summary>
    private static string VersionSegment(string version)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(version);
        return version == "latest" ? "latest" : $"version/{RequestUri.Segment(version, nameof(version))}";
    }

    private Task<T> Get<T>(string path, string operation, JsonTypeInfo<T> typeInfo, QueryBuilder? query, CancellationToken cancellationToken)
        => _transport.SendJsonAsync(OperationRequest.Get(path, operation, query), typeInfo, cancellationToken);

    private Task<DynatraceBinaryResponse> Download(
        string path, string operation, QueryBuilder? query, string? ifNoneMatch, CancellationToken cancellationToken)
        => _transport.SendBinaryAsync(
            new DynatraceRequest(HttpMethod.Get, path, operation)
            {
                Query = query,
                Accept = "*/*",
                Headers = string.IsNullOrEmpty(ifNoneMatch) ? [] : [new("If-None-Match", ifNoneMatch)],
                AllowNotModified = true,
            },
            cancellationToken);
}

/// <summary>Version and filters of a OneAgent installer download.</summary>
public sealed class AgentInstallerDownloadOptions
{
    /// <summary>Gets the version, or <c>latest</c>; other values become <c>version/{version}</c>.</summary>
    public string Version { get; init; } = "latest";

    /// <summary>Gets <c>flavor</c>.</summary>
    public string? Flavor { get; init; }

    /// <summary>Gets <c>arch</c>.</summary>
    public string? Arch { get; init; }

    /// <summary>Gets <c>bitness</c>.</summary>
    public string? Bitness { get; init; }

    /// <summary>
    /// Gets the code modules to include. They are sent as one <c>include</c> value joined with
    /// <c>&amp;include=</c> (percent-encoded on the wire; TASKS.md B-07).
    /// </summary>
    public IReadOnlyList<string>? Include { get; init; }

    /// <summary>Gets <c>skipMetadata</c>.</summary>
    public bool? SkipMetadata { get; init; }

    /// <summary>Gets <c>networkZone</c>.</summary>
    public string? NetworkZone { get; init; }

    /// <summary>Gets an ETag; Dynatrace answers <c>304 Not Modified</c> when it matches.</summary>
    public string? IfNoneMatch { get; init; }
}

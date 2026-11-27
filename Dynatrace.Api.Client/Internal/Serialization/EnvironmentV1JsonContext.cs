using System.Text.Json.Serialization;
using Dynatrace.Api.Client.Environment.V1;
using Dynatrace.Api.Client.Internal.Paging;

namespace Dynatrace.Api.Client.Internal.Serialization;

/// <summary>Source-generated JSON metadata for Environment API v1 (options per decision D-06).</summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    AllowOutOfOrderMetadataProperties = true,
    GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(ConnectionInfo))]
[JsonSerializable(typeof(InstallerMetaInfoDto))]
[JsonSerializable(typeof(AgentInstallerVersions))]
[JsonSerializable(typeof(ActiveGateConnectionInfo))]
[JsonSerializable(typeof(ActiveGateInstallerVersions))]
[JsonSerializable(typeof(BoshReleaseChecksum))]
[JsonSerializable(typeof(BoshReleaseAvailableVersions))]
[JsonSerializable(typeof(LatestLambdaLayerNames))]
[JsonSerializable(typeof(HostsPage<HostAgentInfo>))]
[JsonSerializable(typeof(IReadOnlyList<SmartscapeHost>))]
[JsonSerializable(typeof(MonitorsPage<MonitorCollectionElement>))]
[JsonSerializable(typeof(SyntheticMonitor))]
internal sealed partial class EnvironmentV1JsonContext : JsonSerializerContext;

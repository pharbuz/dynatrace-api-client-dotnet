using System.Text.Json;
using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Dynatrace.Api.Client.Internal.Serialization;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.EnvironmentV2JsonContext;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Extensions 2.0: catalog, lifecycle and schemas.</summary>
public sealed partial class ExtensionsClient
{
    private const string Path = "api/v2/extensions";
    private const string SchemasPath = "api/v2/extensions/schemas";
    private readonly DynatraceTransport _transport;

    internal ExtensionsClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Lists the installed extensions, following all pages.</summary>
    /// <param name="name">The name filter (<c>name</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The extensions.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<MinimalExtension> ListAsync(string? name = null, CancellationToken cancellationToken = default)
        => Extensions(Path, "EnvironmentV2.Extensions.List").ListAsync(() => new QueryBuilder().Add("name", name), cancellationToken);

    /// <summary>Gets one page of installed extensions.</summary>
    /// <param name="name">The name filter (<c>name</c>); sent with the first page only.</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<MinimalExtension>> GetPageAsync(string? name = null, string? nextPageKey = null, CancellationToken cancellationToken = default)
        => Extensions(Path, "EnvironmentV2.Extensions.List").GetPageAsync(nextPageKey, () => new QueryBuilder().Add("name", name), cancellationToken);

    /// <summary>Lists the versions of an extension, following all pages.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The versions.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<MinimalExtension> ListVersionsAsync(string extensionName, CancellationToken cancellationToken = default)
        => Extensions(NamePath(extensionName), "EnvironmentV2.Extensions.ListVersions")
            .ListAsync(PagedList<ExtensionsPage<MinimalExtension>, MinimalExtension>.NoQuery, cancellationToken);

    /// <summary>Lists extension information, following all pages.</summary>
    /// <param name="name">The name filter (<c>name</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The information entries.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<ExtensionInfo> ListInfosAsync(string? name = null, CancellationToken cancellationToken = default)
        => new PagedList<ExtensionsPage<ExtensionInfo>, ExtensionInfo>(_transport, $"{Path}/info", "EnvironmentV2.Extensions.ListInfos", Ctx.Default.ExtensionsPageExtensionInfo)
            .ListAsync(() => new QueryBuilder().Add("name", name), cancellationToken);

    /// <summary>Installs an extension from the Hub (<c>POST …/{name}</c>, no body).</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="version">The version (<c>version</c>); sent only when set.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The registered extension.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<RegisteredExtensionResult> InstallAsync(string extensionName, string? version = null, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Send(HttpMethod.Post, NamePath(extensionName), "EnvironmentV2.Extensions.Install", new QueryBuilder().Add("version", version)),
            Ctx.Default.RegisteredExtensionResult,
            cancellationToken);

    /// <summary>Gets an extension version.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="extensionVersion">The extension version.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The extension.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<Extension> GetAsync(string extensionName, string extensionVersion, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(OperationRequest.Get(VersionPath(extensionName, extensionVersion), "EnvironmentV2.Extensions.Get"), Ctx.Default.Extension, cancellationToken);

    /// <summary>Uploads an extension ZIP file (<c>application/octet-stream</c>; <c>validateOnly</c> always sent).</summary>
    /// <param name="zipFilePath">The path of the ZIP file.</param>
    /// <param name="validateOnly">Whether to only validate (<c>validateOnly</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The uploaded extension.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public async Task<ExtensionUploadResponse> UploadAsync(string zipFilePath, bool validateOnly = false, CancellationToken cancellationToken = default)
    {
        var data = await Contents.ReadFileAsync(zipFilePath, cancellationToken).ConfigureAwait(false);
        return await UploadAsync(data, validateOnly, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Uploads an extension ZIP file from a stream (<c>application/octet-stream</c>).</summary>
    /// <param name="zipFile">The ZIP content; it is read to the end and not disposed.</param>
    /// <param name="validateOnly">Whether to only validate (<c>validateOnly</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The uploaded extension.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public async Task<ExtensionUploadResponse> UploadAsync(Stream zipFile, bool validateOnly = false, CancellationToken cancellationToken = default)
    {
        var data = await Contents.BufferAsync(zipFile, cancellationToken).ConfigureAwait(false);
        return await UploadAsync(data, validateOnly, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes an extension version.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="extensionVersion">The extension version.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The deleted extension.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<Extension> DeleteAsync(string extensionName, string extensionVersion, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(OperationRequest.Delete(VersionPath(extensionName, extensionVersion), "EnvironmentV2.Extensions.Delete"), Ctx.Default.Extension, cancellationToken);

    /// <summary>Downloads an extension version with a custom <c>Accept</c> header (for example <c>application/octet-stream</c> for the ZIP).</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="extensionVersion">The extension version.</param>
    /// <param name="accept">The <c>Accept</c> header.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The content bytes.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<byte[]> GetContentAsync(string extensionName, string extensionVersion, string accept, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accept);
        return _transport.SendBytesAsync(
            new DynatraceRequest(HttpMethod.Get, VersionPath(extensionName, extensionVersion), "EnvironmentV2.Extensions.GetContent") { Accept = accept },
            cancellationToken);
    }

    /// <summary>Lists the extension schema versions (the <c>versions</c> list).</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The versions.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public async Task<IReadOnlyList<string>> ListSchemaVersionsAsync(CancellationToken cancellationToken = default)
    {
        var versions = await _transport.SendJsonAsync(OperationRequest.Get(SchemasPath, "EnvironmentV2.Extensions.ListSchemaVersions"), Ctx.Default.SchemaVersionList, cancellationToken)
            .ConfigureAwait(false);
        return versions.Versions ?? [];
    }

    /// <summary>Lists the files of an extension schema version.</summary>
    /// <param name="schemaVersion">The schema version.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The schema files.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<SchemaFiles> ListSchemasAsync(string schemaVersion, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{SchemasPath}/{Seg(schemaVersion, nameof(schemaVersion))}", "EnvironmentV2.Extensions.ListSchemas"), Ctx.Default.SchemaFiles, cancellationToken);

    /// <summary>Gets an extension schema file.</summary>
    /// <param name="schemaVersion">The schema version.</param>
    /// <param name="fileName">The file name.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The schema, as returned.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<JsonElement> GetSchemaFileAsync(string schemaVersion, string fileName, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{SchemasPath}/{Seg(schemaVersion, nameof(schemaVersion))}/{Seg(fileName, nameof(fileName))}", "EnvironmentV2.Extensions.GetSchemaFile"),
            Ctx.Default.JsonElement,
            cancellationToken);

    /// <summary>Gets the ActiveGate groups that can run an extension version.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="extensionVersion">The extension version.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The groups.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ActiveGateGroupsInfo> GetActiveGateGroupsAsync(string extensionName, string extensionVersion, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{VersionPath(extensionName, extensionVersion)}/activeGateGroups", "EnvironmentV2.Extensions.GetActiveGateGroups"),
            Ctx.Default.ActiveGateGroupsInfo,
            cancellationToken);

    /// <summary>Gets the monitoring configuration schema of an extension version.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="extensionVersion">The extension version.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The schema, as returned.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<JsonElement> GetConfigurationSchemaAsync(string extensionName, string extensionVersion, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{VersionPath(extensionName, extensionVersion)}/schema", "EnvironmentV2.Extensions.GetConfigurationSchema"),
            Ctx.Default.JsonElement,
            cancellationToken);

    private static string Seg(string value, string parameterName) => RequestUri.Segment(value, parameterName);

    private static string NamePath(string extensionName) => $"{Path}/{Seg(extensionName, nameof(extensionName))}";

    private static string VersionPath(string extensionName, string extensionVersion) => $"{NamePath(extensionName)}/{Seg(extensionVersion, nameof(extensionVersion))}";

    private PagedList<ExtensionsPage<MinimalExtension>, MinimalExtension> Extensions(string path, string operation)
        => new(_transport, path, operation, Ctx.Default.ExtensionsPageMinimalExtension);

    private Task<ExtensionUploadResponse> UploadAsync(ReadOnlyMemory<byte> data, bool validateOnly, CancellationToken cancellationToken)
        => _transport.SendJsonAsync(
            new DynatraceRequest(HttpMethod.Post, Path, "EnvironmentV2.Extensions.Upload")
            {
                Query = new QueryBuilder().Add("validateOnly", validateOnly),
                Content = Contents.Bytes(data, "application/octet-stream"),
            },
            Ctx.Default.ExtensionUploadResponse,
            cancellationToken);
}

/// <summary>Extensions 2.0: environment configuration and assets.</summary>
public sealed partial class ExtensionsClient
{
    /// <summary>Gets the active environment configuration (version) of an extension.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The active version.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ExtensionEnvironmentConfigurationVersion> GetEnvironmentConfigurationAsync(string extensionName, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(EnvironmentPath(extensionName), "EnvironmentV2.Extensions.GetEnvironmentConfiguration"),
            Ctx.Default.ExtensionEnvironmentConfigurationVersion,
            cancellationToken);

    /// <summary>Changes the active version of an extension (PUT body <c>{"version": …}</c>).</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="extensionVersion">The version to activate.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The active version.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ExtensionEnvironmentConfigurationVersion> UpdateEnvironmentConfigurationAsync(
        string extensionName, string extensionVersion, CancellationToken cancellationToken = default)
        => VersionCall(HttpMethod.Put, extensionName, extensionVersion, "EnvironmentV2.Extensions.UpdateEnvironmentConfiguration", cancellationToken);

    /// <summary>Activates an extension version (POST body <c>{"version": …}</c>).</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="extensionVersion">The version to activate.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The active version.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ExtensionEnvironmentConfigurationVersion> CreateEnvironmentConfigurationAsync(
        string extensionName, string extensionVersion, CancellationToken cancellationToken = default)
        => VersionCall(HttpMethod.Post, extensionName, extensionVersion, "EnvironmentV2.Extensions.CreateEnvironmentConfiguration", cancellationToken);

    /// <summary>Deactivates an extension in the environment.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The deactivated version.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ExtensionEnvironmentConfigurationVersion> DeleteEnvironmentConfigurationAsync(string extensionName, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Delete(EnvironmentPath(extensionName), "EnvironmentV2.Extensions.DeleteEnvironmentConfiguration"),
            Ctx.Default.ExtensionEnvironmentConfigurationVersion,
            cancellationToken);

    /// <summary>Gets the assets of the active environment configuration.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The assets.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ExtensionAssets> GetEnvironmentConfigurationAssetsAsync(string extensionName, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{EnvironmentPath(extensionName)}/assets", "EnvironmentV2.Extensions.GetEnvironmentConfigurationAssets"),
            Ctx.Default.ExtensionAssets,
            cancellationToken);

    /// <summary>Gets an alert template asset.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="assetId">The asset identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The alert template.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AlertTemplate> GetAlertTemplateAsync(string extensionName, string assetId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{EnvironmentPath(extensionName)}/assets/alertTemplates/{Seg(assetId, nameof(assetId))}", "EnvironmentV2.Extensions.GetAlertTemplate"),
            Ctx.Default.AlertTemplate,
            cancellationToken);

    /// <summary>Lists the events of the environment configuration, following all pages.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The events.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<ExtensionEventDTO> ListEnvironmentConfigurationEventsAsync(string extensionName, CancellationToken cancellationToken = default)
        => Events($"{EnvironmentPath(extensionName)}/events", "EnvironmentV2.Extensions.ListEnvironmentConfigurationEvents", cancellationToken);

    private static string EnvironmentPath(string extensionName) => $"{NamePath(extensionName)}/environmentConfiguration";

    private Task<ExtensionEnvironmentConfigurationVersion> VersionCall(
        HttpMethod method, string extensionName, string extensionVersion, string operation, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(extensionVersion);
        return _transport.SendJsonAsync(
            OperationRequest.WithNode(method, EnvironmentPath(extensionName), operation, new JsonObject { ["version"] = extensionVersion }),
            Ctx.Default.ExtensionEnvironmentConfigurationVersion,
            cancellationToken);
    }

    private IAsyncEnumerable<ExtensionEventDTO> Events(string path, string operation, CancellationToken cancellationToken)
        => new PagedList<ExtensionEventsPage<ExtensionEventDTO>, ExtensionEventDTO>(_transport, path, operation, Ctx.Default.ExtensionEventsPageExtensionEventDTO)
            .ListAsync(PagedList<ExtensionEventsPage<ExtensionEventDTO>, ExtensionEventDTO>.NoQuery, cancellationToken);
}

/// <summary>Extensions 2.0: monitoring configurations and process discovery.</summary>
public sealed partial class ExtensionsClient
{
    /// <summary>Lists the events of a monitoring configuration, following all pages.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="configurationId">The monitoring configuration identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The events.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<ExtensionEventDTO> ListMonitoringConfigurationEventsAsync(
        string extensionName, string configurationId, CancellationToken cancellationToken = default)
        => Events($"{ConfigurationPath(extensionName, configurationId)}/events", "EnvironmentV2.Extensions.ListMonitoringConfigurationEvents", cancellationToken);

    /// <summary>Creates monitoring configurations (body: JSON array of <c>{scope, value}</c>).</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="configurations">The configurations.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>One result per configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<IReadOnlyList<MonitoringConfigurationResponse>> CreateMonitoringConfigurationsAsync(
        string extensionName, IEnumerable<MonitoringConfigurationDto> configurations, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(configurations);
        var body = JsonBody.Array(configurations, configuration => new JsonObject
        {
            ["scope"] = configuration.Scope,
            ["value"] = JsonNode.Parse(configuration.Value.GetRawText()),
        })!;
        return _transport.SendJsonAsync(
            OperationRequest.WithNode(HttpMethod.Post, ConfigurationsPath(extensionName), "EnvironmentV2.Extensions.CreateMonitoringConfigurations", body),
            Ctx.Default.IReadOnlyListMonitoringConfigurationResponse,
            cancellationToken);
    }

    /// <summary>Lists monitoring configurations, following all pages.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="version">Only configurations of this version (<c>version</c>).</param>
    /// <param name="active">Only active or inactive configurations (<c>active</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The configurations.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<ExtensionMonitoringConfiguration> ListMonitoringConfigurationsAsync(
        string extensionName, string? version = null, bool? active = null, CancellationToken cancellationToken = default)
        => new PagedList<ItemsPage<ExtensionMonitoringConfiguration>, ExtensionMonitoringConfiguration>(
                _transport, ConfigurationsPath(extensionName), "EnvironmentV2.Extensions.ListMonitoringConfigurations", Ctx.Default.ItemsPageExtensionMonitoringConfiguration)
            .ListAsync(() => new QueryBuilder().Add("version", version).Add("active", active), cancellationToken);

    /// <summary>Gets a monitoring configuration.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="configurationId">The monitoring configuration identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ExtensionMonitoringConfiguration> GetMonitoringConfigurationAsync(string extensionName, string configurationId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(ConfigurationPath(extensionName, configurationId), "EnvironmentV2.Extensions.GetMonitoringConfiguration"),
            Ctx.Default.ExtensionMonitoringConfiguration,
            cancellationToken);

    /// <summary>Updates a monitoring configuration (body <c>{"value": …}</c>).</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="configurationId">The monitoring configuration identifier.</param>
    /// <param name="value">The new value, sent unchanged.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The result.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<MonitoringConfigurationResponse> UpdateMonitoringConfigurationAsync(
        string extensionName, string configurationId, JsonElement value, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.WithNode(
                HttpMethod.Put,
                ConfigurationPath(extensionName, configurationId),
                "EnvironmentV2.Extensions.UpdateMonitoringConfiguration",
                new JsonObject { ["value"] = JsonNode.Parse(value.GetRawText()) }),
            Ctx.Default.MonitoringConfigurationResponse,
            cancellationToken);

    /// <summary>Deletes a monitoring configuration.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="configurationId">The monitoring configuration identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the configuration has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteMonitoringConfigurationAsync(string extensionName, string configurationId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.Delete(ConfigurationPath(extensionName, configurationId), "EnvironmentV2.Extensions.DeleteMonitoringConfiguration"), cancellationToken);

    /// <summary>Lists the statuses of all monitoring configurations of an extension.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The statuses.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<IReadOnlyList<ExtensionStatusWithId>> ListMonitoringConfigurationStatusesAsync(string extensionName, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{ConfigurationsPath(extensionName)}/status", "EnvironmentV2.Extensions.ListMonitoringConfigurationStatuses"),
            Ctx.Default.IReadOnlyListExtensionStatusWithId,
            cancellationToken);

    /// <summary>Gets the status of a monitoring configuration.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="configurationId">The monitoring configuration identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The status.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ExtensionStatus> GetMonitoringConfigurationStatusAsync(string extensionName, string configurationId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{ConfigurationPath(extensionName, configurationId)}/status", "EnvironmentV2.Extensions.GetMonitoringConfigurationStatus"),
            Ctx.Default.ExtensionStatus,
            cancellationToken);

    /// <summary>Executes actions on a monitoring configuration (body <c>{"actions": …}</c>).</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="configurationId">The monitoring configuration identifier.</param>
    /// <param name="actions">The actions, sent unchanged.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The result.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ExecuteActionsResponse> ExecuteMonitoringConfigurationActionsAsync(
        string extensionName, string configurationId, JsonElement actions, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.WithNode(
                HttpMethod.Put,
                $"{ConfigurationPath(extensionName, configurationId)}/actions",
                "EnvironmentV2.Extensions.ExecuteMonitoringConfigurationActions",
                new JsonObject { ["actions"] = JsonNode.Parse(actions.GetRawText()) }),
            Ctx.Default.ExecuteActionsResponse,
            cancellationToken);

    /// <summary>Lists the audit log of a monitoring configuration, following all pages.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="configurationId">The monitoring configuration identifier.</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="sort">The sort order (<c>sort</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The audit log entries.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<ExtensionMonitoringConfigurationAuditLogEntry> ListMonitoringConfigurationAuditLogsAsync(
        string extensionName, string configurationId, DynatraceTime? from = null, DynatraceTime? to = null, string? sort = null, CancellationToken cancellationToken = default)
        => new PagedList<AuditLogsPage<ExtensionMonitoringConfigurationAuditLogEntry>, ExtensionMonitoringConfigurationAuditLogEntry>(
                _transport,
                $"{ConfigurationPath(extensionName, configurationId)}/audit",
                "EnvironmentV2.Extensions.ListMonitoringConfigurationAuditLogs",
                Ctx.Default.AuditLogsPageExtensionMonitoringConfigurationAuditLogEntry)
            .ListAsync(() => new QueryBuilder().AddIso("from", from).AddIso("to", to).Add("sort", sort), cancellationToken);

    /// <summary>Lists discovered JMX processes.</summary>
    /// <param name="hostId">Only processes on this host (<c>hostId</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The processes per host.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<IReadOnlyList<JavaProcessContainerList>> ListJmxProcessesAsync(string? hostId = null, CancellationToken cancellationToken = default)
        => Processes("jmx", hostId, "EnvironmentV2.Extensions.ListJmxProcesses", cancellationToken);

    /// <summary>Gets a discovered JMX process.</summary>
    /// <param name="processId">The process identifier.</param>
    /// <param name="hostId">The host (<c>hostId</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The process.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<JavaProcessDetails> GetJmxProcessAsync(string processId, string? hostId = null, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(ProcessPath("jmx", processId), "EnvironmentV2.Extensions.GetJmxProcess", new QueryBuilder().Add("hostId", hostId)),
            Ctx.Default.JavaProcessDetails,
            cancellationToken);

    /// <summary>Lists discovered PMI processes.</summary>
    /// <param name="hostId">Only processes on this host (<c>hostId</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The processes per host.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<IReadOnlyList<JavaProcessContainerList>> ListPmiProcessesAsync(string? hostId = null, CancellationToken cancellationToken = default)
        => Processes("pmi", hostId, "EnvironmentV2.Extensions.ListPmiProcesses", cancellationToken);

    /// <summary>Gets a discovered PMI process.</summary>
    /// <param name="processId">The process identifier.</param>
    /// <param name="hostId">The host (<c>hostId</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The process.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<PmiProcessDetails> GetPmiProcessAsync(string processId, string? hostId = null, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(ProcessPath("pmi", processId), "EnvironmentV2.Extensions.GetPmiProcess", new QueryBuilder().Add("hostId", hostId)),
            Ctx.Default.PmiProcessDetails,
            cancellationToken);

    private static string ConfigurationsPath(string extensionName) => $"{NamePath(extensionName)}/monitoringConfigurations";

    private static string ConfigurationPath(string extensionName, string configurationId)
        => $"{ConfigurationsPath(extensionName)}/{Seg(configurationId, nameof(configurationId))}";

    private static string ProcessPath(string kind, string processId) => $"{Path}/discovery/{kind}/processes/{Seg(processId, nameof(processId))}";

    private Task<IReadOnlyList<JavaProcessContainerList>> Processes(string kind, string? hostId, string operation, CancellationToken cancellationToken)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{Path}/discovery/{kind}/processes", operation, new QueryBuilder().Add("hostId", hostId)),
            Ctx.Default.IReadOnlyListJavaProcessContainerList,
            cancellationToken);
}

/// <summary>A monitoring configuration to create.</summary>
/// <param name="Scope">The scope, for example <c>HOST-…</c> or <c>ag_group-…</c>.</param>
/// <param name="Value">The configuration value.</param>
public sealed record MonitoringConfigurationDto(string Scope, JsonElement Value);

/// <summary>The <c>versions</c> list of the schema endpoint.</summary>
internal sealed class SchemaVersionList : DynatraceModel
{
    public IReadOnlyList<string>? Versions { get; set; }
}

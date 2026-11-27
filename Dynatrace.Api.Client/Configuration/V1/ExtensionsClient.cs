using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Dynatrace.Api.Client.Internal.Serialization;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.ConfigurationV1JsonContext;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Extension (Extensions 1.0) operations.</summary>
public sealed class ExtensionsClient
{
    private const string Path = "api/config/v1/extensions";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<ExtensionsPage<ExtensionDto>, ExtensionDto> _list;

    internal ExtensionsClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "ConfigurationV1.Extensions.List", Ctx.Default.ExtensionsPageExtensionDto);
    }

    /// <summary>Lists every extension, following all pages.</summary>
    /// <param name="pageSize">The number of results per page (<c>pageSize</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The extensions.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<ExtensionDto> ListAsync(int pageSize = 200, CancellationToken cancellationToken = default)
        => _list.ListAsync(() => new QueryBuilder().Add("pageSize", pageSize), cancellationToken);

    /// <summary>Gets one page of extensions.</summary>
    /// <param name="pageSize">The number of results per page (<c>pageSize</c>); sent with the first page only.</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<ExtensionDto>> GetPageAsync(
        int pageSize = 200, string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, () => new QueryBuilder().Add("pageSize", pageSize), cancellationToken);

    /// <summary>Gets an extension.</summary>
    /// <param name="extensionId">The extension identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The extension.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<Extension> GetAsync(string extensionId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(OperationRequest.Get(ItemPath(extensionId), "ConfigurationV1.Extensions.Get"), Ctx.Default.Extension, cancellationToken);

    /// <summary>Uploads an extension ZIP file (multipart field <c>file</c>).</summary>
    /// <param name="zipFilePath">The path of the ZIP file.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The uploaded extension's identifier and name.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public async Task<EntityShortRepresentation> UploadAsync(string zipFilePath, CancellationToken cancellationToken = default)
    {
        var data = await Contents.ReadFileAsync(zipFilePath, cancellationToken).ConfigureAwait(false);
        return await UploadAsync(Path, "ConfigurationV1.Extensions.Upload", System.IO.Path.GetFileName(zipFilePath), data, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>Uploads an extension ZIP file from a stream (multipart field <c>file</c>).</summary>
    /// <param name="zipFile">The ZIP content; it is read to the end and not disposed.</param>
    /// <param name="fileName">The file name to send.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The uploaded extension's identifier and name.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public async Task<EntityShortRepresentation> UploadAsync(Stream zipFile, string fileName, CancellationToken cancellationToken = default)
    {
        var data = await Contents.BufferAsync(zipFile, cancellationToken).ConfigureAwait(false);
        return await UploadAsync(Path, "ConfigurationV1.Extensions.Upload", fileName, data, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Validates an extension ZIP file without uploading it.</summary>
    /// <param name="zipFilePath">The path of the ZIP file.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the extension is valid.</returns>
    /// <exception cref="DynatraceApiException">The extension is invalid or Dynatrace returned another error status.</exception>
    public async Task ValidateUploadAsync(string zipFilePath, CancellationToken cancellationToken = default)
    {
        var data = await Contents.ReadFileAsync(zipFilePath, cancellationToken).ConfigureAwait(false);
        await _transport.SendAsync(
                FileRequest($"{Path}/validator", "ConfigurationV1.Extensions.ValidateUpload", System.IO.Path.GetFileName(zipFilePath), data),
                cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>Validates an extension ZIP file from a stream without uploading it.</summary>
    /// <param name="zipFile">The ZIP content; it is read to the end and not disposed.</param>
    /// <param name="fileName">The file name to send.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the extension is valid.</returns>
    /// <exception cref="DynatraceApiException">The extension is invalid or Dynatrace returned another error status.</exception>
    public async Task ValidateUploadAsync(Stream zipFile, string fileName, CancellationToken cancellationToken = default)
    {
        var data = await Contents.BufferAsync(zipFile, cancellationToken).ConfigureAwait(false);
        await _transport.SendAsync(FileRequest($"{Path}/validator", "ConfigurationV1.Extensions.ValidateUpload", fileName, data), cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>Lists every configuration instance of an extension, following all pages.</summary>
    /// <param name="extensionId">The extension identifier.</param>
    /// <param name="pageSize">The number of results per page (<c>pageSize</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The instances' identifiers and names.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<EntityShortRepresentation> ListInstancesAsync(
        string extensionId, int pageSize = 200, CancellationToken cancellationToken = default)
        => Instances(extensionId).ListAsync(() => new QueryBuilder().Add("pageSize", pageSize), cancellationToken);

    /// <summary>Gets one page of configuration instances of an extension.</summary>
    /// <param name="extensionId">The extension identifier.</param>
    /// <param name="pageSize">The number of results per page (<c>pageSize</c>); sent with the first page only.</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<EntityShortRepresentation>> GetInstancesPageAsync(
        string extensionId, int pageSize = 200, string? nextPageKey = null, CancellationToken cancellationToken = default)
        => Instances(extensionId).GetPageAsync(nextPageKey, () => new QueryBuilder().Add("pageSize", pageSize), cancellationToken);

    /// <summary>Gets a configuration instance of an extension.</summary>
    /// <param name="extensionId">The extension identifier.</param>
    /// <param name="configurationId">The configuration identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ExtensionConfigurationDto> GetInstanceAsync(string extensionId, string configurationId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(InstancePath(extensionId, configurationId), "ConfigurationV1.Extensions.GetInstance"),
            Ctx.Default.ExtensionConfigurationDto,
            cancellationToken);

    /// <summary>Creates a configuration instance for <see cref="ExtensionConfigurationDto.ExtensionId"/>.</summary>
    /// <param name="configuration">The configuration, for example from <see cref="ExtensionConfigurationDto.Create"/>.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The new configuration's identifier and name.</returns>
    /// <exception cref="ArgumentException">The configuration has no extension identifier.</exception>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EntityShortRepresentation> CreateInstanceAsync(ExtensionConfigurationDto configuration, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return _transport.SendJsonAsync(
            new DynatraceRequest(HttpMethod.Post, $"{ItemPath(configuration.ExtensionId!)}/instances", "ConfigurationV1.Extensions.CreateInstance")
            {
                Content = InstanceBody(configuration),
            },
            Ctx.Default.EntityShortRepresentation,
            cancellationToken);
    }

    /// <summary>Validates a configuration instance for <see cref="ExtensionConfigurationDto.ExtensionId"/>.</summary>
    /// <param name="configuration">The configuration to validate.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the configuration is valid.</returns>
    /// <exception cref="ArgumentException">The configuration has no extension identifier.</exception>
    /// <exception cref="DynatraceApiException">The configuration is invalid or Dynatrace returned another error status.</exception>
    public Task ValidateInstanceAsync(ExtensionConfigurationDto configuration, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return _transport.SendAsync(
            new DynatraceRequest(
                HttpMethod.Post, $"{ItemPath(configuration.ExtensionId!)}/instances/validator", "ConfigurationV1.Extensions.ValidateInstance")
            {
                Content = InstanceBody(configuration),
            },
            cancellationToken);
    }

    /// <summary>Updates a configuration instance of <see cref="ExtensionConfigurationDto.ExtensionId"/>.</summary>
    /// <param name="configurationId">The configuration identifier.</param>
    /// <param name="configuration">The configuration.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The identifier and name when Dynatrace created the configuration, otherwise <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException">The configuration has no extension identifier.</exception>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EntityShortRepresentation?> UpdateInstanceAsync(
        string configurationId, ExtensionConfigurationDto configuration, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return _transport.SendOptionalJsonAsync(
            new DynatraceRequest(HttpMethod.Put, InstancePath(configuration.ExtensionId!, configurationId), "ConfigurationV1.Extensions.UpdateInstance")
            {
                Content = InstanceBody(configuration),
            },
            Ctx.Default.EntityShortRepresentation,
            cancellationToken);
    }

    /// <summary>Deletes a configuration instance of an extension.</summary>
    /// <param name="extensionId">The extension identifier.</param>
    /// <param name="configurationId">The configuration identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the configuration has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteInstanceAsync(string extensionId, string configurationId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.Delete(InstancePath(extensionId, configurationId), "ConfigurationV1.Extensions.DeleteInstance"), cancellationToken);

    /// <summary>Gets the global configuration of an extension.</summary>
    /// <param name="extensionId">The extension identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The global configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<GlobalExtensionConfiguration> GetGlobalConfigurationAsync(string extensionId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{ItemPath(extensionId)}/global", "ConfigurationV1.Extensions.GetGlobalConfiguration"),
            Ctx.Default.GlobalExtensionConfiguration,
            cancellationToken);

    /// <summary>Updates the global configuration of <see cref="GlobalExtensionConfiguration.ExtensionId"/>.</summary>
    /// <param name="configuration">The global configuration.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the configuration has been updated.</returns>
    /// <exception cref="ArgumentException">The configuration has no extension identifier.</exception>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateGlobalConfigurationAsync(GlobalExtensionConfiguration configuration, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return _transport.SendAsync(
            new DynatraceRequest(HttpMethod.Put, $"{ItemPath(configuration.ExtensionId!)}/global", "ConfigurationV1.Extensions.UpdateGlobalConfiguration")
            {
                Content = ModelBody.From(
                    configuration,
                    Ctx.Default.GlobalExtensionConfiguration,
                    node => ModelBody.KeepOnly(node, "enabled", "extensionId", "infraOnlyEnabled", "properties")),
            },
            cancellationToken);
    }

    /// <summary>Downloads the ZIP file of an extension.</summary>
    /// <param name="extensionId">The extension identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The file content.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<byte[]> GetBinaryAsync(string extensionId, CancellationToken cancellationToken = default)
        => _transport.SendBytesAsync(
            new DynatraceRequest(HttpMethod.Get, $"{ItemPath(extensionId)}/binary", "ConfigurationV1.Extensions.GetBinary") { Accept = "*/*" },
            cancellationToken);

    /// <summary>Lists the states of an extension, following all pages.</summary>
    /// <param name="extensionId">The extension identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The extension states.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<ExtensionState> ListStatesAsync(string extensionId, CancellationToken cancellationToken = default)
        => new PagedList<StatesPage<ExtensionState>, ExtensionState>(
                _transport, $"{ItemPath(extensionId)}/states", "ConfigurationV1.Extensions.ListStates", Ctx.Default.StatesPageExtensionState)
            .ListAsync(PagedList<StatesPage<ExtensionState>, ExtensionState>.NoQuery, cancellationToken);

    /// <summary>Lists every ActiveGate extension module, following all pages.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The modules' identifiers and names.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<EntityShortRepresentation> ListActiveGateExtensionModulesAsync(CancellationToken cancellationToken = default)
        => new PagedList<ValuesPage<EntityShortRepresentation>, EntityShortRepresentation>(
                _transport,
                $"{Path}/activeGateExtensionModules",
                "ConfigurationV1.Extensions.ListActiveGateExtensionModules",
                Ctx.Default.ValuesPageEntityShortRepresentation)
            .ListAsync(PagedList<ValuesPage<EntityShortRepresentation>, EntityShortRepresentation>.NoQuery, cancellationToken);

    /// <summary>Deletes an extension.</summary>
    /// <param name="extensionId">The extension identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the extension has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string extensionId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(OperationRequest.Delete(ItemPath(extensionId), "ConfigurationV1.Extensions.Delete"), cancellationToken);

    /// <summary>Builds the request body of an extension instance configuration.</summary>
    internal static Func<HttpContent> InstanceBody(ExtensionConfigurationDto configuration)
        => ModelBody.From(configuration, Ctx.Default.ExtensionConfigurationDto, node => ModelBody.KeepOnly(
            node, "extensionId", "enabled", "useGlobal", "properties", "hostId", "activeGate", "endpointId", "endpointName"));

    private static DynatraceRequest FileRequest(string path, string operation, string fileName, ReadOnlyMemory<byte> data)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        var contentType = fileName.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) ? "application/zip" : "application/octet-stream";
        return new DynatraceRequest(HttpMethod.Post, path, operation)
        {
            Content = Contents.Multipart([MultipartPart.File("file", fileName, data, contentType)]),
        };
    }

    private Task<EntityShortRepresentation> UploadAsync(
        string path, string operation, string fileName, ReadOnlyMemory<byte> data, CancellationToken cancellationToken)
        => _transport.SendJsonAsync(FileRequest(path, operation, fileName, data), Ctx.Default.EntityShortRepresentation, cancellationToken);

    private PagedList<ConfigurationsListPage<EntityShortRepresentation>, EntityShortRepresentation> Instances(string extensionId)
        => new(
            _transport,
            $"{ItemPath(extensionId)}/instances",
            "ConfigurationV1.Extensions.ListInstances",
            Ctx.Default.ConfigurationsListPageEntityShortRepresentation);

    private static string ItemPath(string extensionId) => $"{Path}/{RequestUri.Segment(extensionId, nameof(extensionId))}";

    private static string InstancePath(string extensionId, string configurationId)
        => $"{ItemPath(extensionId)}/instances/{RequestUri.Segment(configurationId, nameof(configurationId))}";
}

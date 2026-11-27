using System.Text.Json;
using Dynatrace.Api.Client.Internal.Http;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.PlatformJsonContext;

namespace Dynatrace.Api.Client.Platform.AppEngine;

/// <summary>AppEngine app registry.</summary>
public sealed class AppEngineRegistryClient
{
    private const string BasePath = "platform/app-engine/registry/v1";
    private const string AppsPath = $"{BasePath}/apps";
    private readonly DynatraceTransport _transport;

    internal AppEngineRegistryClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Lists installed apps.</summary>
    /// <param name="addFields">Extra fields to include (<c>add-fields</c>).</param>
    /// <param name="includeDeactivated">Whether to include deactivated apps (<c>include-deactivated</c>).</param>
    /// <param name="includeNonRunnable">Whether to include non-runnable apps (<c>include-non-runnable</c>).</param>
    /// <param name="includeAllAppVersions">Whether to include all versions (<c>include-all-app-versions</c>).</param>
    /// <param name="filter">A filter expression (<c>filter</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The apps.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AppInfoList> ListAppsAsync(
        string? addFields = null,
        bool? includeDeactivated = null,
        bool? includeNonRunnable = null,
        bool? includeAllAppVersions = null,
        string? filter = null,
        CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(
                AppsPath,
                "Platform.AppEngineRegistry.ListApps",
                new QueryBuilder()
                    .Add("add-fields", addFields)
                    .Add("include-deactivated", includeDeactivated)
                    .Add("include-non-runnable", includeNonRunnable)
                    .Add("include-all-app-versions", includeAllAppVersions)
                    .Add("filter", filter)),
            Ctx.Default.AppInfoList,
            cancellationToken);

    /// <summary>Installs an app bundle (<c>application/zip</c>) from a file.</summary>
    /// <param name="bundleFilePath">The path of the app bundle.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The installed app.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public async Task<AppStub> InstallAppAsync(string bundleFilePath, CancellationToken cancellationToken = default)
        => await InstallAppAsync(await Contents.ReadFileAsync(bundleFilePath, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Installs an app bundle (<c>application/zip</c>) from a stream.</summary>
    /// <param name="bundle">The bundle content; it is read to the end and not disposed.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The installed app.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public async Task<AppStub> InstallAppAsync(Stream bundle, CancellationToken cancellationToken = default)
        => await InstallAppAsync(await Contents.BufferAsync(bundle, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Installs an app bundle (<c>application/zip</c>) from memory.</summary>
    /// <param name="bundle">The bundle content.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The installed app.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AppStub> InstallAppAsync(ReadOnlyMemory<byte> bundle, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            new DynatraceRequest(HttpMethod.Post, AppsPath, "Platform.AppEngineRegistry.InstallApp") { Content = Contents.Bytes(bundle, "application/zip") },
            Ctx.Default.AppStub,
            cancellationToken);

    /// <summary>Searches app actions.</summary>
    /// <param name="query">The search text (<c>query</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The matching actions.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<SearchAppActionList> SearchActionsAsync(string? query = null, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{BasePath}/apps:search-actions", "Platform.AppEngineRegistry.SearchActions", new QueryBuilder().Add("query", query)),
            Ctx.Default.SearchAppActionList,
            cancellationToken);

    /// <summary>Gets an app.</summary>
    /// <param name="appId">The app identifier.</param>
    /// <param name="addFields">Extra fields to include (<c>add-fields</c>).</param>
    /// <param name="latestAppVersion">Whether to return the latest version (<c>latest-app-version</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The app.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AppInfo> GetAppAsync(string appId, string? addFields = null, bool? latestAppVersion = null, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(
                AppPath(appId), "Platform.AppEngineRegistry.GetApp", new QueryBuilder().Add("add-fields", addFields).Add("latest-app-version", latestAppVersion)),
            Ctx.Default.AppInfo,
            cancellationToken);

    /// <summary>Uninstalls an app.</summary>
    /// <param name="appId">The app identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the app has been uninstalled.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UninstallAppAsync(string appId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(OperationRequest.Delete(AppPath(appId), "Platform.AppEngineRegistry.UninstallApp"), cancellationToken);

    /// <summary>Gets the app manifest JSON schema.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The schema, as returned.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<JsonElement> GetAppManifestSchemaAsync(CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(OperationRequest.Get($"{BasePath}/app.manifest.schema.json", "Platform.AppEngineRegistry.GetAppManifestSchema"), Ctx.Default.JsonElement, cancellationToken);

    /// <summary>Gets the default content security policy of apps.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The policy.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AppDefaultCsp> GetDefaultCspPropertiesAsync(CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(OperationRequest.Get($"{BasePath}/app.default.csp.json", "Platform.AppEngineRegistry.GetDefaultCspProperties"), Ctx.Default.AppDefaultCsp, cancellationToken);

    private static string AppPath(string appId) => $"{AppsPath}/{RequestUri.Segment(appId, nameof(appId))}";
}

using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Http;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.EnvironmentV2JsonContext;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Dynatrace Hub.</summary>
public sealed class HubClient
{
    private const string Path = "api/v2/hub";
    private readonly DynatraceTransport _transport;

    internal HubClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Downloads a Hub image.</summary>
    /// <param name="encodedUrl">The encoded image URL, inserted verbatim as one path segment.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The image bytes.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<byte[]> GetImageAsync(string encodedUrl, CancellationToken cancellationToken = default)
        => Bytes($"{Path}/assets/images/{RequestUri.PreEncodedSegment(encodedUrl, nameof(encodedUrl))}", "EnvironmentV2.Hub.GetImage", cancellationToken);

    /// <summary>Lists the Hub categories.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The categories.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<CategoryList> ListCategoriesAsync(CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(OperationRequest.Get($"{Path}/categories", "EnvironmentV2.Hub.ListCategories"), Ctx.Default.CategoryList, cancellationToken);

    /// <summary>Gets the details of an Extensions 1.0 Hub item.</summary>
    /// <param name="extensionFqn">The fully qualified extension name.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The item details.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ItemDetails> GetExtension1DetailsAsync(string extensionFqn, CancellationToken cancellationToken = default)
        => Details($"{Path}/extensions1/{Seg(extensionFqn, nameof(extensionFqn))}", "EnvironmentV2.Hub.GetExtension1Details", cancellationToken);

    /// <summary>Downloads an Extensions 1.0 release.</summary>
    /// <param name="extensionFqn">The fully qualified extension name.</param>
    /// <param name="version">The release version.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The artifact bytes.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<byte[]> GetExtension1ArtifactAsync(string extensionFqn, string version, CancellationToken cancellationToken = default)
        => Bytes(
            $"{Path}/extensions1/{Seg(extensionFqn, nameof(extensionFqn))}/releases/{Seg(version, nameof(version))}", "EnvironmentV2.Hub.GetExtension1Artifact", cancellationToken);

    /// <summary>Gets the details of an Extensions 2.0 Hub item.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The item details.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ItemDetails> GetExtension2DetailsAsync(string extensionName, CancellationToken cancellationToken = default)
        => Details(Extension2Path(extensionName), "EnvironmentV2.Hub.GetExtension2Details", cancellationToken);

    /// <summary>Adds an Extensions 2.0 extension from the Hub to the environment.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="extensionVersion">The version (<c>extensionVersion</c>); latest when <see langword="null"/>.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The registered extension.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<RegisteredExtensionResult> AddExtension2ToEnvironmentAsync(string extensionName, string? extensionVersion = null, CancellationToken cancellationToken = default)
        => Action(extensionName, "addToEnvironment", "EnvironmentV2.Hub.AddExtension2ToEnvironment", extensionVersion, cancellationToken);

    /// <summary>Updates an Extensions 2.0 extension from the Hub.</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="extensionVersion">The version (<c>extensionVersion</c>); latest when <see langword="null"/>.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The registered extension.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<RegisteredExtensionResult> UpdateExtension2Async(string extensionName, string? extensionVersion = null, CancellationToken cancellationToken = default)
        => Action(extensionName, "update", "EnvironmentV2.Hub.UpdateExtension2", extensionVersion, cancellationToken);

    /// <summary>
    /// Uploads Hub metadata of an Extensions 2.0 extension as multipart form: fields <c>description</c> and <c>name</c>
    /// (when set) and the file part <c>logo</c> (when given).
    /// </summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="metadata">The metadata.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the metadata has been uploaded.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public async Task UploadExtension2MetadataAsync(string extensionName, HubExtensionMetadata metadata, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(metadata);
        var parts = new List<MultipartPart>();
        if (metadata.Description is not null)
        {
            parts.Add(MultipartPart.Field("description", metadata.Description));
        }

        if (metadata.Name is not null)
        {
            parts.Add(MultipartPart.Field("name", metadata.Name));
        }

        if (metadata.LogoFilePath is not null)
        {
            var data = await Contents.ReadFileAsync(metadata.LogoFilePath, cancellationToken).ConfigureAwait(false);
            parts.Add(MultipartPart.File("logo", System.IO.Path.GetFileName(metadata.LogoFilePath), data, "application/octet-stream"));
        }
        else if (metadata.Logo is not null)
        {
            var data = await Contents.BufferAsync(metadata.Logo, cancellationToken).ConfigureAwait(false);
            parts.Add(MultipartPart.File("logo", metadata.LogoFileName ?? "logo", data, "application/octet-stream"));
        }

        await _transport.SendAsync(
                new DynatraceRequest(HttpMethod.Put, $"{Extension2Path(extensionName)}/metadata", "EnvironmentV2.Hub.UploadExtension2Metadata")
                {
                    Content = Contents.Multipart(parts),
                },
                cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>Updates the release notes of an Extensions 2.0 release (body <c>{"markdown": …}</c>).</summary>
    /// <param name="extensionName">The extension name.</param>
    /// <param name="version">The release version.</param>
    /// <param name="markdown">The release notes.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the notes have been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateExtension2ReleaseNotesAsync(string extensionName, string version, string markdown, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.WithNode(
                HttpMethod.Put,
                $"{Extension2Path(extensionName)}/releases/{Seg(version, nameof(version))}/releaseNotes",
                "EnvironmentV2.Hub.UpdateExtension2ReleaseNotes",
                new JsonObject { ["markdown"] = markdown }),
            cancellationToken);

    /// <summary>
    /// Lists Hub items (one response). With <see cref="HubItemsQuery.NextPageKey"/> only the cursor is sent.
    /// </summary>
    /// <param name="query">The filters or the cursor.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The items with paging information.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ItemList> ListItemsAsync(HubItemsQuery? query = null, CancellationToken cancellationToken = default)
    {
        query ??= new HubItemsQuery();
        var parameters = query.NextPageKey is not null
            ? new QueryBuilder().Add("nextPageKey", query.NextPageKey)
            : new QueryBuilder()
                .Add("pageSize", query.PageSize)
                .Add("itemType", query.ItemType)
                .Add("query", query.Query)
                .Add("installed", query.Installed)
                .Add("categoryId", query.CategoryId)
                .Add("offset", query.Offset);
        return _transport.SendJsonAsync(OperationRequest.Get($"{Path}/items", "EnvironmentV2.Hub.ListItems", parameters), Ctx.Default.ItemList, cancellationToken);
    }

    /// <summary>Gets the details of a technology Hub item.</summary>
    /// <param name="slug">The technology slug.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The item details.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ItemDetails> GetTechnologyDetailsAsync(string slug, CancellationToken cancellationToken = default)
        => Details($"{Path}/technologies/{Seg(slug, nameof(slug))}", "EnvironmentV2.Hub.GetTechnologyDetails", cancellationToken);

    private static string Seg(string value, string parameterName) => RequestUri.Segment(value, parameterName);

    private static string Extension2Path(string extensionName) => $"{Path}/extensions2/{Seg(extensionName, nameof(extensionName))}";

    private Task<ItemDetails> Details(string path, string operation, CancellationToken cancellationToken)
        => _transport.SendJsonAsync(OperationRequest.Get(path, operation), Ctx.Default.ItemDetails, cancellationToken);

    private Task<byte[]> Bytes(string path, string operation, CancellationToken cancellationToken)
        => _transport.SendBytesAsync(new DynatraceRequest(HttpMethod.Get, path, operation) { Accept = "*/*" }, cancellationToken);

    private Task<RegisteredExtensionResult> Action(string extensionName, string action, string operation, string? extensionVersion, CancellationToken cancellationToken)
        => _transport.SendJsonAsync(
            OperationRequest.Send(
                HttpMethod.Post, $"{Extension2Path(extensionName)}/actions/{action}", operation, new QueryBuilder().Add("extensionVersion", extensionVersion)),
            Ctx.Default.RegisteredExtensionResult,
            cancellationToken);
}

/// <summary>Hub metadata of an Extensions 2.0 extension.</summary>
public sealed class HubExtensionMetadata
{
    /// <summary>Gets the description form field.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the name form field.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the path of a logo file to upload as part <c>logo</c>.</summary>
    public string? LogoFilePath { get; init; }

    /// <summary>Gets a logo stream to upload as part <c>logo</c> when <see cref="LogoFilePath"/> is not set; it is read to the end and not disposed.</summary>
    public Stream? Logo { get; init; }

    /// <summary>Gets the file name sent with <see cref="Logo"/>.</summary>
    public string? LogoFileName { get; init; }
}

/// <summary>Filters of <see cref="HubClient.ListItemsAsync"/>.</summary>
public sealed class HubItemsQuery
{
    /// <summary>Gets <c>pageSize</c>.</summary>
    public int? PageSize { get; init; }

    /// <summary>Gets <c>itemType</c>.</summary>
    public string? ItemType { get; init; }

    /// <summary>Gets <c>query</c>.</summary>
    public string? Query { get; init; }

    /// <summary>Gets <c>installed</c>.</summary>
    public bool? Installed { get; init; }

    /// <summary>Gets <c>categoryId</c>.</summary>
    public string? CategoryId { get; init; }

    /// <summary>Gets <c>offset</c>.</summary>
    public string? Offset { get; init; }

    /// <summary>Gets the cursor of the next page; when set, no other filter is sent.</summary>
    public string? NextPageKey { get; init; }
}

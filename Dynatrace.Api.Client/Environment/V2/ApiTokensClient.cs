using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Dynatrace.Api.Client.Internal.Serialization;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.EnvironmentV2JsonContext;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>API tokens.</summary>
public sealed class ApiTokensClient
{
    private const string Path = "api/v2/apiTokens";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<ApiTokensPage<ApiToken>, ApiToken> _list;

    internal ApiTokensClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "EnvironmentV2.ApiTokens.List", Ctx.Default.ApiTokensPageApiToken);
    }

    /// <summary>Lists API tokens, following all pages.</summary>
    /// <param name="apiTokenSelector">The token selector (<c>apiTokenSelector</c>).</param>
    /// <param name="fields">The fields to include (<c>fields</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="sort">The sort order (<c>sort</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The tokens (without secrets).</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<ApiToken> ListAsync(
        string? apiTokenSelector = null,
        string? fields = null,
        DynatraceTime? from = null,
        DynatraceTime? to = null,
        string? sort = null,
        CancellationToken cancellationToken = default)
        => _list.ListAsync(() => Query(apiTokenSelector, fields, from, to, sort), cancellationToken);

    /// <summary>Gets one page of API tokens.</summary>
    /// <param name="apiTokenSelector">The token selector (<c>apiTokenSelector</c>).</param>
    /// <param name="fields">The fields to include (<c>fields</c>).</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="sort">The sort order (<c>sort</c>).</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<ApiToken>> GetPageAsync(
        string? apiTokenSelector = null,
        string? fields = null,
        DynatraceTime? from = null,
        DynatraceTime? to = null,
        string? sort = null,
        string? nextPageKey = null,
        CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, () => Query(apiTokenSelector, fields, from, to, sort), cancellationToken);

    /// <summary>Gets an API token's metadata.</summary>
    /// <param name="tokenId">The token identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The token.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ApiToken> GetAsync(string tokenId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(OperationRequest.Get(ItemPath(tokenId), "EnvironmentV2.ApiTokens.Get"), Ctx.Default.ApiToken, cancellationToken);

    /// <summary>Updates an API token; only the members that are set are sent.</summary>
    /// <param name="tokenId">The token identifier.</param>
    /// <param name="update">The changes.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the token has been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateAsync(string tokenId, ApiTokenUpdate update, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(update);
        var body = new JsonObject().Set("name", update.Name).Set("enabled", update.Enabled).Set("scopes", JsonBody.Strings(update.Scopes));
        return _transport.SendAsync(OperationRequest.WithNode(HttpMethod.Put, ItemPath(tokenId), "EnvironmentV2.ApiTokens.Update", body), cancellationToken);
    }

    /// <summary>Deletes an API token.</summary>
    /// <param name="tokenId">The token identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the token has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string tokenId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(OperationRequest.Delete(ItemPath(tokenId), "EnvironmentV2.ApiTokens.Delete"), cancellationToken);

    /// <summary>Creates an API token.</summary>
    /// <param name="name">The token name.</param>
    /// <param name="scopes">The scopes.</param>
    /// <param name="personalAccessToken">Whether it is a personal access token (<c>personalAccessToken</c>).</param>
    /// <param name="expirationDate">The expiration (<c>expirationDate</c>); instants are sent as ISO text (B-05).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created token, including its secret value.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ApiTokenCreated> CreateAsync(
        string name, IEnumerable<string> scopes, bool? personalAccessToken = null, DynatraceTime? expirationDate = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(scopes);
        var body = new JsonObject()
            .Set("personalAccessToken", personalAccessToken)
            .Set("expirationDate", expirationDate?.ToIsoString())
            .Set("name", name)
            .Set("scopes", JsonBody.Strings(scopes));
        return _transport.SendJsonAsync(OperationRequest.WithNode(HttpMethod.Post, Path, "EnvironmentV2.ApiTokens.Create", body), Ctx.Default.ApiTokenCreated, cancellationToken);
    }

    /// <summary>Looks up the metadata of a token by its secret value (body <c>{"token": …}</c>; the value is never logged).</summary>
    /// <param name="token">The token value.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The token metadata.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ApiToken> LookupAsync(string token, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        return _transport.SendJsonAsync(
            OperationRequest.WithNode(HttpMethod.Post, $"{Path}/lookup", "EnvironmentV2.ApiTokens.Lookup", new JsonObject { ["token"] = token }),
            Ctx.Default.ApiToken,
            cancellationToken);
    }

    private static QueryBuilder Query(string? selector, string? fields, DynatraceTime? from, DynatraceTime? to, string? sort)
        => new QueryBuilder().Add("apiTokenSelector", selector).Add("fields", fields).AddIso("from", from).AddIso("to", to).Add("sort", sort);

    private static string ItemPath(string tokenId) => $"{Path}/{RequestUri.Segment(tokenId, nameof(tokenId))}";
}

/// <summary>Changes to an API token; unset members are not sent.</summary>
public sealed class ApiTokenUpdate
{
    /// <summary>Gets the new name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets whether the token is enabled.</summary>
    public bool? Enabled { get; init; }

    /// <summary>Gets the new scopes.</summary>
    public IReadOnlyList<string>? Scopes { get; init; }
}

using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Account.Iam;

/// <summary>Platform token operations.</summary>
public sealed class PlatformTokensClient
{
    private readonly DynatraceTransport _transport;
    private readonly string _path;

    internal PlatformTokensClient(DynatraceTransport transport, string accountId)
    {
        _transport = transport;
        _path = $"iam/v1/accounts/{accountId}/platform-tokens";
    }

    /// <summary>Gets one page of platform tokens.</summary>
    /// <param name="searchTerm">A search term (<c>searchTerm</c>).</param>
    /// <param name="status">A status to filter by (<c>status</c>).</param>
    /// <param name="page">The page number (<c>page</c>).</param>
    /// <param name="size">The page size (<c>size</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<PlatformTokenPage> GetPageAsync(
        string? searchTerm = null, string? status = null, int? page = null, int? size = null, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(
                _path,
                "Account.Iam.PlatformTokens.GetPage",
                new QueryBuilder().Add("searchTerm", searchTerm).Add("status", status).Add("page", page).Add("size", size)),
            AccountJsonContext.Default.PlatformTokenPage,
            cancellationToken);

    /// <summary>Creates a platform token.</summary>
    /// <param name="name">The name.</param>
    /// <param name="scopes">The scopes.</param>
    /// <param name="expirationDate">The expiration date as the API expects it; sent only when not empty.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The token, including its secret.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<PlatformTokenSecret> CreateAsync(
        string name, IEnumerable<string> scopes, string? expirationDate = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(scopes);
        var body = new PlatformTokenCreateBody
        {
            Name = name,
            Scopes = [.. scopes],
            ExpirationDate = string.IsNullOrEmpty(expirationDate) ? null : expirationDate,
        };
        return _transport.SendJsonAsync(
            OperationRequest.WithJson(HttpMethod.Post, _path, "Account.Iam.PlatformTokens.Create", AccountJsonContext.Default.PlatformTokenCreateBody, body),
            AccountJsonContext.Default.PlatformTokenSecret,
            cancellationToken);
    }

    /// <summary>Deletes a platform token.</summary>
    /// <param name="tokenId">The token identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the token has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string tokenId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(OperationRequest.Delete(TokenPath(tokenId), "Account.Iam.PlatformTokens.Delete"), cancellationToken);

    /// <summary>Sets the expiration date of a platform token.</summary>
    /// <param name="tokenId">The token identifier.</param>
    /// <param name="expirationDate">The expiration date as the API expects it.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the date has been set.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task SetExpirationDateAsync(string tokenId, string expirationDate, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(expirationDate);
        return _transport.SendAsync(
            OperationRequest.WithJson(
                HttpMethod.Put,
                $"{TokenPath(tokenId)}/expiration-date",
                "Account.Iam.PlatformTokens.SetExpirationDate",
                AccountJsonContext.Default.PlatformTokenExpirationBody,
                new PlatformTokenExpirationBody(expirationDate)),
            cancellationToken);
    }

    /// <summary>Sets the status of a platform token.</summary>
    /// <param name="tokenId">The token identifier.</param>
    /// <param name="status">The status, for example <c>ACTIVE</c> or <c>INACTIVE</c>.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the status has been set.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task SetStatusAsync(string tokenId, string status, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        return _transport.SendAsync(
            OperationRequest.WithJson(
                HttpMethod.Put,
                $"{TokenPath(tokenId)}/status",
                "Account.Iam.PlatformTokens.SetStatus",
                AccountJsonContext.Default.PlatformTokenStatusBody,
                new PlatformTokenStatusBody(status)),
            cancellationToken);
    }

    private string TokenPath(string tokenId) => $"{_path}/{RequestUri.Segment(tokenId, nameof(tokenId))}";
}

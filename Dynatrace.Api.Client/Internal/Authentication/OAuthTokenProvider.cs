using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Dynatrace.Api.Client.Internal.Http;
using Microsoft.Extensions.Logging;

namespace Dynatrace.Api.Client.Internal.Authentication;

/// <summary>
/// Obtains and caches Dynatrace SSO tokens with the client credentials grant: form-encoded request, <c>token_type</c> defaulting to Bearer, <c>expires_at</c> or
/// <c>expires_in</c> for expiry (none means the token never expires), refresh shortly before expiry.
/// Concurrent callers share one refresh; a caller's cancellation does not cancel it.
/// </summary>
internal sealed class OAuthTokenProvider(
    HttpClient ssoClient,
    OAuthClientCredentials credentials,
    TimeSpan tokenTimeout,
    TimeProvider timeProvider,
    ILogger logger,
    CancellationToken lifetime) : IRequestAuthenticator
{
    private static readonly TimeSpan MaximumLeeway = TimeSpan.FromSeconds(60);

    private readonly Lock _gate = new();
    private CachedToken? _token;
    private Task<CachedToken>? _refresh;

    public bool CanRefresh => true;

    public async ValueTask<AuthenticationHeaderValue> GetAuthorizationAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Task<CachedToken> refresh;
        TaskCompletionSource<CachedToken>? owner = null;
        lock (_gate)
        {
            if (_token is { } current && !current.NeedsRefresh(timeProvider.GetUtcNow()))
            {
                return current.Header;
            }

            if (_refresh is null)
            {
                owner = new TaskCompletionSource<CachedToken>(TaskCreationOptions.RunContinuationsAsynchronously);
                _refresh = owner.Task;
            }

            refresh = _refresh;
        }

        if (owner is not null)
        {
            _ = CompleteRefreshAsync(owner);
        }

        // The token just fetched is used even if it is already expiring.
        return (await refresh.WaitAsync(cancellationToken).ConfigureAwait(false)).Header;
    }

    public void Invalidate(AuthenticationHeaderValue rejected)
    {
        lock (_gate)
        {
            if (ReferenceEquals(_token?.Header, rejected))
            {
                _token = null;
            }
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "The failure is handed to every waiting caller.")]
    private async Task CompleteRefreshAsync(TaskCompletionSource<CachedToken> owner)
    {
        try
        {
            var token = await FetchAsync().ConfigureAwait(false);
            lock (_gate)
            {
                _token = token;
                _refresh = null;
            }

            owner.SetResult(token);
        }
        catch (Exception exception)
        {
            lock (_gate)
            {
                _refresh = null;
            }

            owner.SetException(exception);

            // Every waiter may have been canceled; observe the exception so it is never unobserved.
            _ = owner.Task.Exception;
        }
    }

    private async Task<CachedToken> FetchAsync()
    {
        using var timeout = new CancellationTokenSource(tokenTimeout, timeProvider);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(lifetime, timeout.Token);
        var token = linked.Token;
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, credentials.TokenEndpoint)
            {
                Content = new FormUrlEncodedContent(
                [
                    new("grant_type", "client_credentials"),
                    new("client_id", credentials.ClientId),
                    new("client_secret", credentials.ClientSecret),
                    new("scope", credentials.Scope),
                    new("resource", credentials.Resource),
                ]),
            };
            using var response = await ssoClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token)
                .ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                var body = await ResponseText.ReadTruncatedAsync(response, token).ConfigureAwait(false);
                throw new DynatraceAuthenticationException(
                    $"Dynatrace SSO returned HTTP {(int)response.StatusCode}.", response.StatusCode, body);
            }

            var payload = await response.Content.ReadFromJsonAsync(AuthJsonContext.Default.OAuthTokenResponse, token)
                .ConfigureAwait(false) ?? throw new DynatraceAuthenticationException("OAuth token response is not a JSON object");
            var result = CreateToken(payload, timeProvider.GetUtcNow());
            HttpLog.TokenAcquired(logger);
            return result;
        }
        catch (JsonException exception)
        {
            throw new DynatraceAuthenticationException("OAuth token response is not a JSON object", innerException: exception);
        }
        catch (Exception exception) when (exception is HttpRequestException or IOException)
        {
            throw new DynatraceAuthenticationException(
                "Dynatrace SSO could not be reached or its response could not be read.", innerException: exception);
        }
        catch (OperationCanceledException exception) when (timeout.IsCancellationRequested && !lifetime.IsCancellationRequested)
        {
            throw new DynatraceAuthenticationException("The Dynatrace SSO request timed out.", innerException: exception);
        }
    }

    internal static CachedToken CreateToken(OAuthTokenResponse payload, DateTimeOffset now)
    {
        if (string.IsNullOrEmpty(payload.AccessToken))
        {
            throw new DynatraceAuthenticationException("OAuth token response does not contain access_token");
        }

        if (payload.AccessToken.Any(character => char.IsWhiteSpace(character) || char.IsControl(character)))
        {
            throw new DynatraceAuthenticationException("OAuth token response contains an invalid access_token");
        }

        if (!string.Equals(payload.TokenType ?? "Bearer", "bearer", StringComparison.OrdinalIgnoreCase))
        {
            throw new DynatraceAuthenticationException("OAuth token response contains unsupported token_type");
        }

        DateTimeOffset? expiresAt = null;
        if (payload.ExpiresAt is { } absolute && double.IsFinite(absolute))
        {
            expiresAt = DateTimeOffset.UnixEpoch.AddSeconds(absolute);
        }
        else if (payload.ExpiresIn is { } seconds && double.IsFinite(seconds))
        {
            expiresAt = now.AddSeconds(Math.Truncate(seconds));
        }

        DateTimeOffset? refreshAt = null;
        if (expiresAt is { } expiry)
        {
            var lifetimeLeft = expiry - now;
            var leeway = lifetimeLeft <= TimeSpan.Zero ? TimeSpan.Zero : TimeSpan.FromTicks(Math.Min(MaximumLeeway.Ticks, lifetimeLeft.Ticks / 5));
            refreshAt = expiry - leeway;
        }

        return new CachedToken(new AuthenticationHeaderValue("Bearer", payload.AccessToken), refreshAt);
    }

    internal sealed record CachedToken(AuthenticationHeaderValue Header, DateTimeOffset? RefreshAt)
    {
        public bool NeedsRefresh(DateTimeOffset now) => RefreshAt is { } refreshAt && now >= refreshAt;
    }
}

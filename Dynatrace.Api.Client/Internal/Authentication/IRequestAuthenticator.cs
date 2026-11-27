using System.Net.Http.Headers;

namespace Dynatrace.Api.Client.Internal.Authentication;

internal interface IRequestAuthenticator
{
    /// <summary>Gets a value indicating whether a 401 response should be answered with a fresh credential and one replay.</summary>
    bool CanRefresh { get; }

    ValueTask<AuthenticationHeaderValue> GetAuthorizationAsync(CancellationToken cancellationToken);

    /// <summary>Discards <paramref name="rejected"/> if it is still the current credential.</summary>
    void Invalidate(AuthenticationHeaderValue rejected);
}

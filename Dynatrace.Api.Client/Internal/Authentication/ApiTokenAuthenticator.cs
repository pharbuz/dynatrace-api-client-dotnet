using System.Net.Http.Headers;

namespace Dynatrace.Api.Client.Internal.Authentication;

/// <summary>Sends <c>Authorization: Api-Token {token}</c>.</summary>
internal sealed class ApiTokenAuthenticator(ApiTokenCredential credential) : IRequestAuthenticator
{
    private readonly AuthenticationHeaderValue _header = new("Api-Token", credential.Token);

    public bool CanRefresh => false;

    public ValueTask<AuthenticationHeaderValue> GetAuthorizationAsync(CancellationToken cancellationToken)
        => ValueTask.FromResult(_header);

    public void Invalidate(AuthenticationHeaderValue rejected)
    {
    }
}

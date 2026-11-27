using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Account.Iam;

/// <summary>Account limit operations.</summary>
public sealed class LimitsClient
{
    private readonly DynatraceTransport _transport;
    private readonly string _path;

    internal LimitsClient(DynatraceTransport transport, string accountId)
    {
        _transport = transport;
        _path = $"iam/v1/accounts/{accountId}/limits";
    }

    /// <summary>Lists the account's limits and their current values.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The limits.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AccountLimitsPage> ListAsync(CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(_path, "Account.Iam.Limits.List"), AccountJsonContext.Default.AccountLimitsPage, cancellationToken);
}

using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Account.Environments.V2;

/// <summary>Account environment operations, version 2.</summary>
public sealed class AccountEnvironmentsV2Client
{
    private readonly DynatraceTransport _transport;
    private readonly string _path;

    internal AccountEnvironmentsV2Client(DynatraceTransport transport, string accountId)
    {
        _transport = transport;
        _path = $"env/v2/accounts/{accountId}";
    }

    /// <summary>Lists the account's environments.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The environments.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AccountEnvironmentsV2Response> ListEnvironmentsAsync(CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{_path}/environments", "Account.Environments.V2.ListEnvironments"),
            AccountJsonContext.Default.AccountEnvironmentsV2Response,
            cancellationToken);

    /// <summary>Lists the account's clusters.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The clusters.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AccountClustersResponse> ListClustersAsync(CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{_path}/clusters", "Account.Environments.V2.ListClusters"),
            AccountJsonContext.Default.AccountClustersResponse,
            cancellationToken);
}

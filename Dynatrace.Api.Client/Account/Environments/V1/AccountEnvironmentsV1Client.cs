using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Account.Environments.V1;

/// <summary>Account environment operations, version 1.</summary>
public sealed class AccountEnvironmentsV1Client
{
    private readonly DynatraceTransport _transport;
    private readonly string _path;

    internal AccountEnvironmentsV1Client(DynatraceTransport transport, string accountId)
    {
        _transport = transport;
        _path = $"env/v1/accounts/{accountId}/environments";
    }

    /// <summary>Lists the account's environments and management zones.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The environments and management zones.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AccountEnvironmentsWithZones> ListAsync(CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(_path, "Account.Environments.V1.List"), AccountJsonContext.Default.AccountEnvironmentsWithZones, cancellationToken);

    /// <summary>Gets the IP allowlist of an environment.</summary>
    /// <param name="environmentId">The environment UUID.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The allowlist configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<IpAllowlistConfig> GetIpAllowlistAsync(string environmentId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(AllowlistPath(environmentId), "Account.Environments.V1.GetIpAllowlist"),
            AccountJsonContext.Default.IpAllowlistConfig,
            cancellationToken);

    /// <summary>Replaces the IP allowlist of an environment.</summary>
    /// <param name="environmentId">The environment UUID.</param>
    /// <param name="config">The allowlist; only <c>enabled</c>, <c>allowWebhookOverride</c> and the entries' <c>name</c> and <c>ipRange</c> are sent.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the allowlist has been replaced.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task SetIpAllowlistAsync(string environmentId, IpAllowlistConfig config, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(config);
        var body = new IpAllowlistConfigBody
        {
            Enabled = config.Enabled,
            AllowWebhookOverride = config.AllowWebhookOverride,
            Allowlist = [.. config.Allowlist.Select(entry => new IpAllowlistEntryBody { Name = entry.Name, IpRange = entry.IpRange })],
        };
        return _transport.SendAsync(
            OperationRequest.WithJson(
                HttpMethod.Put, AllowlistPath(environmentId), "Account.Environments.V1.SetIpAllowlist", AccountJsonContext.Default.IpAllowlistConfigBody, body),
            cancellationToken);
    }

    private string AllowlistPath(string environmentId) => $"{_path}/{RequestUri.Segment(environmentId, nameof(environmentId))}/ip-allowlist";
}

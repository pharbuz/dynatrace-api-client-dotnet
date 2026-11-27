using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Account.ReferenceData;

/// <summary>Reference data operations.</summary>
public sealed class ReferenceDataClient
{
    private readonly DynatraceTransport _transport;

    internal ReferenceDataClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Lists the time zones.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The time zones.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<IReadOnlyList<AccountTimeZone>> ListTimeZonesAsync(CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get("ref/v1/time-zones", "Account.ReferenceData.ListTimeZones"),
            AccountJsonContext.Default.IReadOnlyListAccountTimeZone,
            cancellationToken);

    /// <summary>Lists the regions.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The regions.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<IReadOnlyList<AccountRegion>> ListRegionsAsync(CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get("ref/v1/regions", "Account.ReferenceData.ListRegions"),
            AccountJsonContext.Default.IReadOnlyListAccountRegion,
            cancellationToken);

    /// <summary>Lists the account permissions.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The permissions.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<IReadOnlyList<AccountPermission>> ListAccountPermissionsAsync(CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get("ref/v1/account/permissions", "Account.ReferenceData.ListAccountPermissions"),
            AccountJsonContext.Default.IReadOnlyListAccountPermission,
            cancellationToken);
}

using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Account.Subscriptions.V1;

/// <summary>Rate card operations.</summary>
public sealed class RateCardsClient
{
    private readonly DynatraceTransport _transport;
    private readonly string _path;

    internal RateCardsClient(DynatraceTransport transport, string accountId)
    {
        _transport = transport;
        _path = $"sub/v1/accounts/{accountId}/rate-cards";
    }

    /// <summary>Lists the account's rate cards.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The rate cards.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<IReadOnlyList<RateCard>> ListAsync(CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(_path, "Account.Subscriptions.V1.RateCards.List"), AccountJsonContext.Default.IReadOnlyListRateCard, cancellationToken);
}

/// <summary>Subscription operations, version 1.</summary>
public sealed class SubscriptionsV1Client
{
    internal SubscriptionsV1Client(DynatraceTransport transport, string accountId)
    {
        CostAllocation = new CostAllocationClient(transport);
        RateCards = new RateCardsClient(transport, accountId);
    }

    /// <summary>Gets cost allocation operations.</summary>
    public CostAllocationClient CostAllocation { get; }

    /// <summary>Gets rate card operations.</summary>
    public RateCardsClient RateCards { get; }
}

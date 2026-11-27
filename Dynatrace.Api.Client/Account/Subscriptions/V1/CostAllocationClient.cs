using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Account.Subscriptions.V1;

/// <summary>Subscription cost allocation.</summary>
public sealed class CostAllocationClient
{
    private readonly DynatraceTransport _transport;

    internal CostAllocationClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Gets one page of the cost allocation of a subscription.</summary>
    /// <param name="subscriptionId">The subscription UUID.</param>
    /// <param name="query">Filters and paging; <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The cost allocation page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<CostAllocationResponse> GetAsync(
        string subscriptionId, CostAllocationQuery? query = null, CancellationToken cancellationToken = default)
    {
        query ??= new CostAllocationQuery();
        var parameters = new QueryBuilder();
        if (!string.IsNullOrEmpty(query.PageKey))
        {
            parameters.Add("page-key", query.PageKey);
        }
        else
        {
            parameters
                .Add("field", NullIfEmpty(query.Field))
                .Add("environment-id", NullIfEmpty(query.EnvironmentId))
                .Add("from", NullIfEmpty(query.FromDate))
                .Add("to", NullIfEmpty(query.ToDate))
                .Add("page-size", query.PageSize);
        }

        return _transport.SendJsonAsync(
            OperationRequest.Get(
                $"v1/subscriptions/{RequestUri.Segment(subscriptionId, nameof(subscriptionId))}/cost-allocation",
                "Account.Subscriptions.V1.CostAllocation.Get",
                parameters),
            AccountJsonContext.Default.CostAllocationResponse,
            cancellationToken);
    }

    private static string? NullIfEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;
}

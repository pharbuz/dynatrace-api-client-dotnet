using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Account.Subscriptions.V3;

/// <summary>
/// Subscription operations, version 3. List filters are sent as
/// repeated parameters.
/// </summary>
public sealed class SubscriptionsV3Client
{
    private readonly DynatraceTransport _transport;
    private readonly string _path;

    internal SubscriptionsV3Client(DynatraceTransport transport, string accountId)
    {
        _transport = transport;
        _path = $"sub/v3/accounts/{accountId}/subscriptions";
    }

    /// <summary>Gets one page of cost per environment.</summary>
    /// <param name="subscriptionId">The subscription UUID.</param>
    /// <param name="query">The time range, filters and paging.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EnvironmentCostResponse> GetEnvironmentCostAsync(
        string subscriptionId, EnvironmentSubscriptionQuery query, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(Path(subscriptionId, "cost"), "Account.Subscriptions.V3.GetEnvironmentCost", Query(query)),
            AccountJsonContext.Default.EnvironmentCostResponse,
            cancellationToken);

    /// <summary>Gets one page of usage per environment.</summary>
    /// <param name="subscriptionId">The subscription UUID.</param>
    /// <param name="query">The time range, filters and paging.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EnvironmentUsageResponse> GetEnvironmentUsageAsync(
        string subscriptionId, EnvironmentSubscriptionQuery query, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(Path(subscriptionId, "usage"), "Account.Subscriptions.V3.GetEnvironmentUsage", Query(query)),
            AccountJsonContext.Default.EnvironmentUsageResponse,
            cancellationToken);

    private string Path(string subscriptionId, string kind)
        => $"{_path}/{RequestUri.Segment(subscriptionId, nameof(subscriptionId))}/environments/{kind}";

    private static QueryBuilder Query(EnvironmentSubscriptionQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new QueryBuilder()
            .AddIso("startTime", query.StartTime)
            .AddIso("endTime", query.EndTime)
            .Add("environmentIds", query.EnvironmentIds)
            .Add("capabilityKeys", query.CapabilityKeys)
            .Add("clusterIds", query.ClusterIds)
            .Add("page-key", string.IsNullOrEmpty(query.PageKey) ? null : query.PageKey)
            .Add("page-size", query.PageSize);
    }
}

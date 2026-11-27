using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Account.Subscriptions.V2;

/// <summary>Subscription operations, version 2. List filters are sent comma-joined.</summary>
public sealed class SubscriptionsV2Client
{
    private readonly DynatraceTransport _transport;
    private readonly string _path;

    internal SubscriptionsV2Client(DynatraceTransport transport, string accountId)
    {
        _transport = transport;
        _path = $"sub/v2/accounts/{accountId}/subscriptions";
    }

    /// <summary>Lists the account's subscriptions.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The subscriptions (the response's <c>data</c> array).</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public async Task<IReadOnlyList<SubscriptionSummary>> ListAsync(CancellationToken cancellationToken = default)
        => (await _transport.SendJsonAsync(
            OperationRequest.Get(_path, "Account.Subscriptions.V2.List"), AccountJsonContext.Default.SubscriptionListBody, cancellationToken)
            .ConfigureAwait(false)).Data;

    /// <summary>Gets a subscription.</summary>
    /// <param name="subscriptionId">The subscription UUID.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The subscription.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<SubscriptionDetail> GetAsync(string subscriptionId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(SubscriptionPath(subscriptionId), "Account.Subscriptions.V2.Get"),
            AccountJsonContext.Default.SubscriptionDetail,
            cancellationToken);

    /// <summary>Gets the usage of a subscription.</summary>
    /// <param name="subscriptionId">The subscription UUID.</param>
    /// <param name="environmentIds">Environments to include (<c>environmentIds</c>, comma-joined).</param>
    /// <param name="capabilityKeys">Capabilities to include (<c>capabilityKeys</c>, comma-joined).</param>
    /// <param name="clusterIds">Clusters to include (<c>clusterIds</c>, comma-joined).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The usage.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<SubscriptionUsageResponse> GetUsageAsync(
        string subscriptionId,
        IEnumerable<string>? environmentIds = null,
        IEnumerable<string>? capabilityKeys = null,
        IEnumerable<string>? clusterIds = null,
        CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(
                $"{SubscriptionPath(subscriptionId)}/usage", "Account.Subscriptions.V2.GetUsage", Filters(environmentIds, capabilityKeys, clusterIds)),
            AccountJsonContext.Default.SubscriptionUsageResponse,
            cancellationToken);

    /// <summary>Gets the cost of a subscription.</summary>
    /// <param name="subscriptionId">The subscription UUID.</param>
    /// <param name="environmentIds">Environments to include (<c>environmentIds</c>, comma-joined).</param>
    /// <param name="capabilityKeys">Capabilities to include (<c>capabilityKeys</c>, comma-joined).</param>
    /// <param name="clusterIds">Clusters to include (<c>clusterIds</c>, comma-joined).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The cost.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<SubscriptionCostResponse> GetCostAsync(
        string subscriptionId,
        IEnumerable<string>? environmentIds = null,
        IEnumerable<string>? capabilityKeys = null,
        IEnumerable<string>? clusterIds = null,
        CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(
                $"{SubscriptionPath(subscriptionId)}/cost", "Account.Subscriptions.V2.GetCost", Filters(environmentIds, capabilityKeys, clusterIds)),
            AccountJsonContext.Default.SubscriptionCostResponse,
            cancellationToken);

    /// <summary>Gets the usage of a subscription per environment.</summary>
    /// <param name="subscriptionId">The subscription UUID.</param>
    /// <param name="startTime">The start of the time range (<c>startTime</c>).</param>
    /// <param name="endTime">The end of the time range (<c>endTime</c>).</param>
    /// <param name="environmentIds">Environments to include (<c>environmentIds</c>, comma-joined).</param>
    /// <param name="capabilityKeys">Capabilities to include (<c>capabilityKeys</c>, comma-joined).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The usage per environment.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<SubscriptionEnvironmentUsageResponse> GetEnvironmentUsageAsync(
        string subscriptionId,
        DynatraceTime startTime,
        DynatraceTime endTime,
        IEnumerable<string>? environmentIds = null,
        IEnumerable<string>? capabilityKeys = null,
        CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(
                $"{SubscriptionPath(subscriptionId)}/environments/usage",
                "Account.Subscriptions.V2.GetEnvironmentUsage",
                TimeFilters(startTime, endTime, environmentIds, capabilityKeys)),
            AccountJsonContext.Default.SubscriptionEnvironmentUsageResponse,
            cancellationToken);

    /// <summary>Gets the cost of a subscription per environment.</summary>
    /// <param name="subscriptionId">The subscription UUID.</param>
    /// <param name="startTime">The start of the time range (<c>startTime</c>).</param>
    /// <param name="endTime">The end of the time range (<c>endTime</c>).</param>
    /// <param name="environmentIds">Environments to include (<c>environmentIds</c>, comma-joined).</param>
    /// <param name="capabilityKeys">Capabilities to include (<c>capabilityKeys</c>, comma-joined).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The cost per environment.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<SubscriptionEnvironmentCostResponse> GetEnvironmentCostAsync(
        string subscriptionId,
        DynatraceTime startTime,
        DynatraceTime endTime,
        IEnumerable<string>? environmentIds = null,
        IEnumerable<string>? capabilityKeys = null,
        CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(
                $"{SubscriptionPath(subscriptionId)}/environments/cost",
                "Account.Subscriptions.V2.GetEnvironmentCost",
                TimeFilters(startTime, endTime, environmentIds, capabilityKeys)),
            AccountJsonContext.Default.SubscriptionEnvironmentCostResponse,
            cancellationToken);

    /// <summary>Lists subscription events.</summary>
    /// <param name="startTime">The start of the time range (<c>startTime</c>).</param>
    /// <param name="endTime">The end of the time range (<c>endTime</c>).</param>
    /// <param name="eventType">The event type (<c>eventType</c>); see <see cref="SubscriptionEventTypeValues"/>.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The events.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<IReadOnlyList<SubscriptionEvent>> ListEventsAsync(
        DynatraceTime? startTime = null, DynatraceTime? endTime = null, string? eventType = null, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(
                $"{_path}/events",
                "Account.Subscriptions.V2.ListEvents",
                new QueryBuilder().AddIso("startTime", startTime).AddIso("endTime", endTime).Add("eventType", eventType)),
            AccountJsonContext.Default.IReadOnlyListSubscriptionEvent,
            cancellationToken);

    /// <summary>Gets the cost forecast.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The forecast.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<SubscriptionForecast> GetForecastAsync(CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{_path}/forecast", "Account.Subscriptions.V2.GetForecast"),
            AccountJsonContext.Default.SubscriptionForecast,
            cancellationToken);

    private string SubscriptionPath(string subscriptionId) => $"{_path}/{RequestUri.Segment(subscriptionId, nameof(subscriptionId))}";

    private static QueryBuilder Filters(IEnumerable<string>? environmentIds, IEnumerable<string>? capabilityKeys, IEnumerable<string>? clusterIds)
        => new QueryBuilder()
            .AddCommaJoined("environmentIds", environmentIds)
            .AddCommaJoined("capabilityKeys", capabilityKeys)
            .AddCommaJoined("clusterIds", clusterIds);

    private static QueryBuilder TimeFilters(
        DynatraceTime startTime, DynatraceTime endTime, IEnumerable<string>? environmentIds, IEnumerable<string>? capabilityKeys)
        => new QueryBuilder()
            .AddIso("startTime", startTime)
            .AddIso("endTime", endTime)
            .AddCommaJoined("environmentIds", environmentIds)
            .AddCommaJoined("capabilityKeys", capabilityKeys);
}

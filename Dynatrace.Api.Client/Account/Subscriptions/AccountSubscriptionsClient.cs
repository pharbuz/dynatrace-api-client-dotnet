using Dynatrace.Api.Client.Account.Subscriptions.V1;
using Dynatrace.Api.Client.Account.Subscriptions.V2;
using Dynatrace.Api.Client.Account.Subscriptions.V3;
using Dynatrace.Api.Client.Internal.Http;

namespace Dynatrace.Api.Client.Account.Subscriptions;

/// <summary>Subscription, usage, cost and pricing operations, grouped by API version.</summary>
public sealed class AccountSubscriptionsClient
{
    internal AccountSubscriptionsClient(DynatraceTransport transport, string accountId)
    {
        V1 = new SubscriptionsV1Client(transport, accountId);
        V2 = new SubscriptionsV2Client(transport, accountId);
        V3 = new SubscriptionsV3Client(transport, accountId);
    }

    /// <summary>Gets version 1 operations: cost allocation and rate cards.</summary>
    public SubscriptionsV1Client V1 { get; }

    /// <summary>Gets version 2 operations.</summary>
    public SubscriptionsV2Client V2 { get; }

    /// <summary>Gets version 3 operations.</summary>
    public SubscriptionsV3Client V3 { get; }
}

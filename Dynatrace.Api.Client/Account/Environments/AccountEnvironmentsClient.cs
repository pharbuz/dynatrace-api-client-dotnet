using Dynatrace.Api.Client.Account.Environments.V1;
using Dynatrace.Api.Client.Account.Environments.V2;
using Dynatrace.Api.Client.Internal.Http;

namespace Dynatrace.Api.Client.Account.Environments;

/// <summary>Account environment operations, grouped by API version.</summary>
public sealed class AccountEnvironmentsClient
{
    internal AccountEnvironmentsClient(DynatraceTransport transport, string accountId)
    {
        V1 = new AccountEnvironmentsV1Client(transport, accountId);
        V2 = new AccountEnvironmentsV2Client(transport, accountId);
    }

    /// <summary>Gets the version 1 operations: environments with management zones and IP allowlists.</summary>
    public AccountEnvironmentsV1Client V1 { get; }

    /// <summary>Gets the version 2 operations: environments and clusters.</summary>
    public AccountEnvironmentsV2Client V2 { get; }
}

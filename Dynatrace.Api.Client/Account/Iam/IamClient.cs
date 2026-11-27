using Dynatrace.Api.Client.Internal.Http;

namespace Dynatrace.Api.Client.Account.Iam;

/// <summary>Identity and access management operations of an account.</summary>
public sealed class IamClient
{
    internal IamClient(DynatraceTransport transport, string accountId)
    {
        Users = new UsersClient(transport, accountId);
        Groups = new GroupsClient(transport, accountId);
        Policies = new PoliciesClient(transport);
        ServiceUsers = new ServiceUsersClient(transport, accountId);
        PlatformTokens = new PlatformTokensClient(transport, accountId);
        Limits = new LimitsClient(transport, accountId);
    }

    /// <summary>Gets user and group membership operations.</summary>
    public UsersClient Users { get; }

    /// <summary>Gets group operations.</summary>
    public GroupsClient Groups { get; }

    /// <summary>Gets policy, binding and permission operations.</summary>
    public PoliciesClient Policies { get; }

    /// <summary>Gets service user operations.</summary>
    public ServiceUsersClient ServiceUsers { get; }

    /// <summary>Gets platform token operations.</summary>
    public PlatformTokensClient PlatformTokens { get; }

    /// <summary>Gets account limit operations.</summary>
    public LimitsClient Limits { get; }
}

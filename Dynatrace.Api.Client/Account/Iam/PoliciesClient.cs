using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Account.Iam;

/// <summary>
/// Policy, binding and permission-resolution operations. Every operation
/// takes a level type (<c>account</c>, <c>environment</c> or <c>global</c>) and level identifier.
/// </summary>
public sealed class PoliciesClient
{
    private readonly DynatraceTransport _transport;

    internal PoliciesClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Lists the policies of a level.</summary>
    /// <param name="levelType">The level type.</param>
    /// <param name="levelId">The level identifier.</param>
    /// <param name="categories">Categories to filter by (repeated <c>categories</c>), when not empty.</param>
    /// <param name="name">A name to filter by, when not empty.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The policies.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<PolicyList> ListAsync(
        string levelType, string levelId, IEnumerable<string>? categories = null, string? name = null, CancellationToken cancellationToken = default)
    {
        var query = new QueryBuilder().Add("categories", categories);
        if (!string.IsNullOrEmpty(name))
        {
            query.Add("name", name);
        }

        return _transport.SendJsonAsync(
            OperationRequest.Get(Repo(levelType, levelId, "policies"), "Account.Iam.Policies.List", query),
            AccountJsonContext.Default.PolicyList,
            cancellationToken);
    }

    /// <summary>Creates a policy.</summary>
    /// <param name="levelType">The level type.</param>
    /// <param name="levelId">The level identifier.</param>
    /// <param name="request">The policy.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created policy.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<Policy> CreateAsync(string levelType, string levelId, PolicyCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendJsonAsync(
            OperationRequest.WithJson(
                HttpMethod.Post, Repo(levelType, levelId, "policies"), "Account.Iam.Policies.Create", AccountJsonContext.Default.PolicyCreateRequest, request),
            AccountJsonContext.Default.Policy,
            cancellationToken);
    }

    /// <summary>Gets a policy.</summary>
    /// <param name="levelType">The level type.</param>
    /// <param name="levelId">The level identifier.</param>
    /// <param name="policyId">The policy UUID.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The policy.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<Policy> GetAsync(string levelType, string levelId, string policyId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(PolicyPath(levelType, levelId, policyId), "Account.Iam.Policies.Get"),
            AccountJsonContext.Default.Policy,
            cancellationToken);

    /// <summary>Replaces a policy.</summary>
    /// <param name="levelType">The level type.</param>
    /// <param name="levelId">The level identifier.</param>
    /// <param name="policyId">The policy UUID.</param>
    /// <param name="request">The new state.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the policy has been replaced.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateAsync(
        string levelType, string levelId, string policyId, PolicyCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendAsync(
            OperationRequest.WithJson(
                HttpMethod.Put, PolicyPath(levelType, levelId, policyId), "Account.Iam.Policies.Update", AccountJsonContext.Default.PolicyCreateRequest, request),
            cancellationToken);
    }

    /// <summary>Deletes a policy.</summary>
    /// <param name="levelType">The level type.</param>
    /// <param name="levelId">The level identifier.</param>
    /// <param name="policyId">The policy UUID.</param>
    /// <param name="force">Whether to delete a policy that is still bound (<c>force</c>, always sent).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the policy has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string levelType, string levelId, string policyId, bool force = false, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.Delete(PolicyPath(levelType, levelId, policyId), "Account.Iam.Policies.Delete", new QueryBuilder().Add("force", force)),
            cancellationToken);

    /// <summary>Lists policy overviews of a level, including inherited policies.</summary>
    /// <param name="levelType">The level type.</param>
    /// <param name="levelId">The level identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The overviews.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<PolicyOverviewList> ListAggregateAsync(string levelType, string levelId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(Repo(levelType, levelId, "policies/aggregate"), "Account.Iam.Policies.ListAggregate"),
            AccountJsonContext.Default.PolicyOverviewList,
            cancellationToken);

    /// <summary>Lists the policy bindings of a level.</summary>
    /// <param name="levelType">The level type.</param>
    /// <param name="levelId">The level identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The bindings.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<PolicyBindings> ListBindingsAsync(string levelType, string levelId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(Repo(levelType, levelId, "bindings"), "Account.Iam.Policies.ListBindings"),
            AccountJsonContext.Default.PolicyBindings,
            cancellationToken);

    /// <summary>Gets the bindings of a policy.</summary>
    /// <param name="levelType">The level type.</param>
    /// <param name="levelId">The level identifier.</param>
    /// <param name="policyId">The policy UUID.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The bindings.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<PolicyBindings> GetPolicyBindingsAsync(string levelType, string levelId, string policyId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(BindingPath(levelType, levelId, policyId), "Account.Iam.Policies.GetPolicyBindings"),
            AccountJsonContext.Default.PolicyBindings,
            cancellationToken);

    /// <summary>Binds groups to a policy.</summary>
    /// <param name="levelType">The level type.</param>
    /// <param name="levelId">The level identifier.</param>
    /// <param name="policyId">The policy UUID.</param>
    /// <param name="request">The groups and boundaries.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the bindings have been added.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task AddPolicyBindingsAsync(
        string levelType, string levelId, string policyId, PolicyBindingsCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendAsync(
            OperationRequest.WithJson(
                HttpMethod.Post,
                BindingPath(levelType, levelId, policyId),
                "Account.Iam.Policies.AddPolicyBindings",
                AccountJsonContext.Default.PolicyBindingsCreateRequest,
                request),
            cancellationToken);
    }

    /// <summary>Gets the policies bound to a group.</summary>
    /// <param name="levelType">The level type.</param>
    /// <param name="levelId">The level identifier.</param>
    /// <param name="groupId">The group UUID.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The policy UUIDs.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<PolicyUuids> GetGroupPoliciesAsync(string levelType, string levelId, string groupId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(GroupBindingPath(levelType, levelId, groupId), "Account.Iam.Policies.GetGroupPolicies"),
            AccountJsonContext.Default.PolicyUuids,
            cancellationToken);

    /// <summary>Replaces the policies bound to a group.</summary>
    /// <param name="levelType">The level type.</param>
    /// <param name="levelId">The level identifier.</param>
    /// <param name="groupId">The group UUID.</param>
    /// <param name="policyIds">The policy UUIDs.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the bindings have been replaced.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task SetGroupPoliciesAsync(
        string levelType, string levelId, string groupId, IEnumerable<string> policyIds, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(policyIds);
        return _transport.SendAsync(
            OperationRequest.WithJson(
                HttpMethod.Put,
                GroupBindingPath(levelType, levelId, groupId),
                "Account.Iam.Policies.SetGroupPolicies",
                AccountJsonContext.Default.PolicyUuidsBody,
                new PolicyUuidsBody { PolicyUuids = [.. policyIds] }),
            cancellationToken);
    }

    /// <summary>Resolves the effective permissions of a user or group.</summary>
    /// <param name="levelType">The level type.</param>
    /// <param name="levelId">The level identifier.</param>
    /// <param name="entityId">The user or group identifier (<c>entityId</c>).</param>
    /// <param name="entityType">The entity type, for example <c>user</c> or <c>group</c> (<c>entityType</c>).</param>
    /// <param name="services">Services to restrict the result to (repeated <c>services</c>), when not empty.</param>
    /// <param name="page">The page number (<c>page</c>).</param>
    /// <param name="size">The page size (<c>size</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The effective permissions.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EffectivePermissions> GetEffectivePermissionsAsync(
        string levelType,
        string levelId,
        string entityId,
        string entityType,
        IEnumerable<string>? services = null,
        int page = 1,
        int size = 100,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entityId);
        ArgumentException.ThrowIfNullOrWhiteSpace(entityType);
        var query = new QueryBuilder()
            .Add("entityId", entityId)
            .Add("entityType", entityType)
            .Add("page", page)
            .Add("size", size)
            .Add("services", services);
        var path = $"iam/v1/resolution/{RequestUri.Segment(levelType, nameof(levelType))}/{RequestUri.Segment(levelId, nameof(levelId))}/effectivepermissions";
        return _transport.SendJsonAsync(
            OperationRequest.Get(path, "Account.Iam.Policies.GetEffectivePermissions", query),
            AccountJsonContext.Default.EffectivePermissions,
            cancellationToken);
    }

    private static string Repo(string levelType, string levelId, string suffix)
        => $"iam/v1/repo/{RequestUri.Segment(levelType, nameof(levelType))}/{RequestUri.Segment(levelId, nameof(levelId))}/{suffix}";

    private static string PolicyPath(string levelType, string levelId, string policyId)
        => Repo(levelType, levelId, $"policies/{RequestUri.Segment(policyId, nameof(policyId))}");

    private static string BindingPath(string levelType, string levelId, string policyId)
        => Repo(levelType, levelId, $"bindings/{RequestUri.Segment(policyId, nameof(policyId))}");

    private static string GroupBindingPath(string levelType, string levelId, string groupId)
        => Repo(levelType, levelId, $"bindings/groups/{RequestUri.Segment(groupId, nameof(groupId))}");
}

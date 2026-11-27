using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Account.Iam;

/// <summary>Account group operations.</summary>
public sealed class GroupsClient
{
    private readonly DynatraceTransport _transport;
    private readonly string _path;

    internal GroupsClient(DynatraceTransport transport, string accountId)
    {
        _transport = transport;
        _path = $"iam/v1/accounts/{accountId}/groups";
    }

    /// <summary>Lists the account's groups.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The groups.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<GroupList> ListAsync(CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(OperationRequest.Get(_path, "Account.Iam.Groups.List"), AccountJsonContext.Default.GroupList, cancellationToken);

    /// <summary>Creates groups.</summary>
    /// <param name="groups">The groups to create; sent as a JSON array.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created groups.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<IReadOnlyList<Group>> CreateAsync(IEnumerable<GroupCreateRequest> groups, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(groups);
        IReadOnlyList<GroupCreateRequest> body = [.. groups];
        return _transport.SendJsonAsync(
            OperationRequest.WithJson(HttpMethod.Post, _path, "Account.Iam.Groups.Create", AccountJsonContext.Default.IReadOnlyListGroupCreateRequest, body),
            AccountJsonContext.Default.IReadOnlyListGroup,
            cancellationToken);
    }

    /// <summary>Lists the members of a group.</summary>
    /// <param name="groupId">The group UUID.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The members.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<GroupMembers> GetMembersAsync(string groupId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{GroupPath(groupId)}/users", "Account.Iam.Groups.GetMembers"), AccountJsonContext.Default.GroupMembers, cancellationToken);

    /// <summary>Updates a group.</summary>
    /// <param name="groupId">The group UUID.</param>
    /// <param name="request">The new state.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the group has been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateAsync(string groupId, GroupUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _transport.SendAsync(
            OperationRequest.WithJson(HttpMethod.Put, GroupPath(groupId), "Account.Iam.Groups.Update", AccountJsonContext.Default.GroupUpdateRequest, request),
            cancellationToken);
    }

    /// <summary>Deletes a group.</summary>
    /// <param name="groupId">The group UUID.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the group has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string groupId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(OperationRequest.Delete(GroupPath(groupId), "Account.Iam.Groups.Delete"), cancellationToken);

    private string GroupPath(string groupId) => $"{_path}/{RequestUri.Segment(groupId, nameof(groupId))}";
}

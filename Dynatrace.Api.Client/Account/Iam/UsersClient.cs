using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Account.Iam;

/// <summary>Account user and group membership operations.</summary>
public sealed class UsersClient
{
    private readonly DynatraceTransport _transport;
    private readonly string _path;

    internal UsersClient(DynatraceTransport transport, string accountId)
    {
        _transport = transport;
        _path = $"iam/v1/accounts/{accountId}/users";
    }

    /// <summary>Lists the account's users.</summary>
    /// <param name="includeServiceUsers">Whether to include service users (<c>service-users</c>, always sent).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The users.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<UserList> ListAsync(bool includeServiceUsers = false, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(_path, "Account.Iam.Users.List", new QueryBuilder().Add("service-users", includeServiceUsers)),
            AccountJsonContext.Default.UserList,
            cancellationToken);

    /// <summary>Creates (invites) a user.</summary>
    /// <param name="email">The user's email address.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The new user's identifier.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<UserCreationResponse> CreateAsync(string email, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        return _transport.SendJsonAsync(
            OperationRequest.WithJson(HttpMethod.Post, _path, "Account.Iam.Users.Create", AccountJsonContext.Default.UserCreateBody, new UserCreateBody(email)),
            AccountJsonContext.Default.UserCreationResponse,
            cancellationToken);
    }

    /// <summary>Gets a user and their groups.</summary>
    /// <param name="email">The user's email address.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The user and groups.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<UserGroups> GetGroupsAsync(string email, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(UserPath(email), "Account.Iam.Users.GetGroups"), AccountJsonContext.Default.UserGroups, cancellationToken);

    /// <summary>Adds the user to groups.</summary>
    /// <param name="email">The user's email address.</param>
    /// <param name="groupIds">The group UUIDs.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the memberships have been added.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task AddToGroupsAsync(string email, IEnumerable<string> groupIds, CancellationToken cancellationToken = default)
        => SendGroupsAsync(HttpMethod.Post, UserPath(email), groupIds, "Account.Iam.Users.AddToGroups", cancellationToken);

    /// <summary>Replaces the user's group memberships.</summary>
    /// <param name="email">The user's email address.</param>
    /// <param name="groupIds">The group UUIDs.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the memberships have been replaced.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task SetGroupsAsync(string email, IEnumerable<string> groupIds, CancellationToken cancellationToken = default)
        => SendGroupsAsync(HttpMethod.Put, $"{UserPath(email)}/groups", groupIds, "Account.Iam.Users.SetGroups", cancellationToken);

    /// <summary>Removes the user from groups (repeated <c>group-uuid</c> query parameters).</summary>
    /// <param name="email">The user's email address.</param>
    /// <param name="groupIds">The group UUIDs.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the memberships have been removed.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task RemoveFromGroupsAsync(string email, IEnumerable<string> groupIds, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(groupIds);
        return _transport.SendAsync(
            OperationRequest.Delete($"{UserPath(email)}/groups", "Account.Iam.Users.RemoveFromGroups", new QueryBuilder().Add("group-uuid", groupIds)),
            cancellationToken);
    }

    /// <summary>Removes the user from the account.</summary>
    /// <param name="email">The user's email address.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the user has been removed.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string email, CancellationToken cancellationToken = default)
        => _transport.SendAsync(OperationRequest.Delete(UserPath(email), "Account.Iam.Users.Delete"), cancellationToken);

    private Task SendGroupsAsync(HttpMethod method, string path, IEnumerable<string> groupIds, string operation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(groupIds);
        IReadOnlyList<string> body = [.. groupIds];
        return _transport.SendAsync(
            OperationRequest.WithJson(method, path, operation, CoreJsonContext.Default.IReadOnlyListString, body), cancellationToken);
    }

    private string UserPath(string email) => $"{_path}/{RequestUri.Segment(email, nameof(email))}";
}

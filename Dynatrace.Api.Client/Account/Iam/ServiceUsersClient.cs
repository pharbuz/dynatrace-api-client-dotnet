using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Account.Iam;

/// <summary>Service user operations.</summary>
public sealed class ServiceUsersClient
{
    private readonly DynatraceTransport _transport;
    private readonly string _path;

    internal ServiceUsersClient(DynatraceTransport transport, string accountId)
    {
        _transport = transport;
        _path = $"iam/v1/accounts/{accountId}/service-users";
    }

    /// <summary>Creates a service user.</summary>
    /// <param name="name">The name.</param>
    /// <param name="description">The description; sent only when not empty.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created service user.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ServiceUser> CreateAsync(string name, string? description = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var body = new ServiceUserBody { Name = name, Description = string.IsNullOrEmpty(description) ? null : description };
        return _transport.SendJsonAsync(
            OperationRequest.WithJson(HttpMethod.Post, _path, "Account.Iam.ServiceUsers.Create", AccountJsonContext.Default.ServiceUserBody, body),
            AccountJsonContext.Default.ServiceUser,
            cancellationToken);
    }

    /// <summary>Gets one page of service users.</summary>
    /// <param name="page">The page number (<c>page</c>).</param>
    /// <param name="pageSize">The page size (<c>page-size</c>).</param>
    /// <param name="pageKey">The key of the page to read (<c>page-key</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ServiceUsersPage> GetPageAsync(
        int? page = null, int? pageSize = null, string? pageKey = null, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(
                _path,
                "Account.Iam.ServiceUsers.GetPage",
                new QueryBuilder().Add("page", page).Add("page-size", pageSize).Add("page-key", pageKey)),
            AccountJsonContext.Default.ServiceUsersPage,
            cancellationToken);

    /// <summary>Gets a service user.</summary>
    /// <param name="userId">The service user UUID.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The service user.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ServiceUser> GetAsync(string userId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(UserPath(userId), "Account.Iam.ServiceUsers.Get"), AccountJsonContext.Default.ServiceUser, cancellationToken);

    /// <summary>Updates a service user; only the values given are sent.</summary>
    /// <param name="userId">The service user UUID.</param>
    /// <param name="name">The new name.</param>
    /// <param name="description">The new description.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the service user has been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateAsync(string userId, string? name = null, string? description = null, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.WithJson(
                HttpMethod.Put,
                UserPath(userId),
                "Account.Iam.ServiceUsers.Update",
                AccountJsonContext.Default.ServiceUserBody,
                new ServiceUserBody { Name = name, Description = description }),
            cancellationToken);

    /// <summary>Deletes a service user.</summary>
    /// <param name="userId">The service user UUID.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the service user has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string userId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(OperationRequest.Delete(UserPath(userId), "Account.Iam.ServiceUsers.Delete"), cancellationToken);

    private string UserPath(string userId) => $"{_path}/{RequestUri.Segment(userId, nameof(userId))}";
}

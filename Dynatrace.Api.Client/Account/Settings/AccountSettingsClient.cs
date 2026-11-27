using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Account.Settings;

/// <summary>
/// Account cost center and product settings.
/// </summary>
/// <remarks>
/// The environment Settings 2.0 operations (<c>/api/v2/settings/…</c>) do not belong to the Account Management API;
/// use the environment client's Settings operations for those.
/// </remarks>
public sealed class AccountSettingsClient
{
    private readonly DynatraceTransport _transport;
    private readonly string _path;

    internal AccountSettingsClient(DynatraceTransport transport, string accountId)
    {
        _transport = transport;
        _path = $"v1/accounts/{accountId}/settings";
    }

    /// <summary>Lists cost centers.</summary>
    /// <param name="page">The page number (<c>page</c>).</param>
    /// <param name="pageSize">The page size (<c>page-size</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A page of cost centers.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<FieldValuesPage> ListCostCentersAsync(int? page = null, int? pageSize = null, CancellationToken cancellationToken = default)
        => ListAsync("costcenters", page, pageSize, "Account.Settings.ListCostCenters", cancellationToken);

    /// <summary>Adds cost centers.</summary>
    /// <param name="keys">The cost center keys.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the cost centers have been added.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task AddCostCentersAsync(IEnumerable<string> keys, CancellationToken cancellationToken = default)
        => WriteAsync("costcenters", HttpMethod.Post, new FieldValuesRequest(keys), "Account.Settings.AddCostCenters", cancellationToken);

    /// <summary>Adds cost centers.</summary>
    /// <param name="request">The cost centers.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the cost centers have been added.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task AddCostCentersAsync(FieldValuesRequest request, CancellationToken cancellationToken = default)
        => WriteAsync("costcenters", HttpMethod.Post, request, "Account.Settings.AddCostCenters", cancellationToken);

    /// <summary>Replaces all cost centers.</summary>
    /// <param name="keys">The cost center keys.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the cost centers have been replaced.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task ReplaceCostCentersAsync(IEnumerable<string> keys, CancellationToken cancellationToken = default)
        => WriteAsync("costcenters", HttpMethod.Put, new FieldValuesRequest(keys), "Account.Settings.ReplaceCostCenters", cancellationToken);

    /// <summary>Replaces all cost centers.</summary>
    /// <param name="request">The cost centers.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the cost centers have been replaced.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task ReplaceCostCentersAsync(FieldValuesRequest request, CancellationToken cancellationToken = default)
        => WriteAsync("costcenters", HttpMethod.Put, request, "Account.Settings.ReplaceCostCenters", cancellationToken);

    /// <summary>Deletes a cost center.</summary>
    /// <param name="key">The cost center key.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the cost center has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteCostCenterAsync(string key, CancellationToken cancellationToken = default)
        => DeleteAsync("costcenters", key, "Account.Settings.DeleteCostCenter", cancellationToken);

    /// <summary>Lists products.</summary>
    /// <param name="page">The page number (<c>page</c>).</param>
    /// <param name="pageSize">The page size (<c>page-size</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A page of products.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<FieldValuesPage> ListProductsAsync(int? page = null, int? pageSize = null, CancellationToken cancellationToken = default)
        => ListAsync("products", page, pageSize, "Account.Settings.ListProducts", cancellationToken);

    /// <summary>Adds products.</summary>
    /// <param name="keys">The product keys.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the products have been added.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task AddProductsAsync(IEnumerable<string> keys, CancellationToken cancellationToken = default)
        => WriteAsync("products", HttpMethod.Post, new FieldValuesRequest(keys), "Account.Settings.AddProducts", cancellationToken);

    /// <summary>Adds products.</summary>
    /// <param name="request">The products.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the products have been added.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task AddProductsAsync(FieldValuesRequest request, CancellationToken cancellationToken = default)
        => WriteAsync("products", HttpMethod.Post, request, "Account.Settings.AddProducts", cancellationToken);

    /// <summary>Replaces all products.</summary>
    /// <param name="keys">The product keys.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the products have been replaced.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task ReplaceProductsAsync(IEnumerable<string> keys, CancellationToken cancellationToken = default)
        => WriteAsync("products", HttpMethod.Put, new FieldValuesRequest(keys), "Account.Settings.ReplaceProducts", cancellationToken);

    /// <summary>Replaces all products.</summary>
    /// <param name="request">The products.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the products have been replaced.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task ReplaceProductsAsync(FieldValuesRequest request, CancellationToken cancellationToken = default)
        => WriteAsync("products", HttpMethod.Put, request, "Account.Settings.ReplaceProducts", cancellationToken);

    /// <summary>Deletes a product.</summary>
    /// <param name="key">The product key.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the product has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteProductAsync(string key, CancellationToken cancellationToken = default)
        => DeleteAsync("products", key, "Account.Settings.DeleteProduct", cancellationToken);

    private Task<FieldValuesPage> ListAsync(string field, int? page, int? pageSize, string operation, CancellationToken cancellationToken)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{_path}/{field}", operation, new QueryBuilder().Add("page", page).Add("page-size", pageSize)),
            AccountJsonContext.Default.FieldValuesPage,
            cancellationToken);

    private Task WriteAsync(string field, HttpMethod method, FieldValuesRequest request, string operation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var body = new FieldValuesBody { Values = [.. request.Keys.Select(key => new FieldValueBody { Key = key })] };
        return _transport.SendAsync(
            OperationRequest.WithJson(method, $"{_path}/{field}", operation, AccountJsonContext.Default.FieldValuesBody, body),
            cancellationToken);
    }

    private Task DeleteAsync(string field, string key, string operation, CancellationToken cancellationToken)
        => _transport.SendAsync(
            OperationRequest.Delete($"{_path}/{field}/{RequestUri.Segment(key, nameof(key))}", operation), cancellationToken);
}

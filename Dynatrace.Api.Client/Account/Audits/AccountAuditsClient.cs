using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Account.Audits;

/// <summary>Account audit log operations.</summary>
public sealed class AccountAuditsClient
{
    private readonly DynatraceTransport _transport;
    private readonly string _path;

    internal AccountAuditsClient(DynatraceTransport transport, string accountId)
    {
        _transport = transport;
        _path = $"audit/v1/accounts/{accountId}";
    }

    /// <summary>Lists audit events of the account.</summary>
    /// <param name="query">Filters; <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The audit events and warnings.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AuditsByAccount> ListAsync(AccountAuditQuery? query = null, CancellationToken cancellationToken = default)
    {
        query ??= new AccountAuditQuery();
        var parameters = new QueryBuilder()
            .AddIso("startTime", query.StartTime)
            .AddIso("endTime", query.EndTime)
            .Add("filter", query.Filter)
            .Add("limit", query.Limit)
            .Add("scanLimitGigabyte", query.ScanLimitGigabyte)
            .Add("resultSizeLimitMegabyte", query.ResultSizeLimitMegabyte)
            .AddCommaJoined("addFields", query.AddFields);
        return _transport.SendJsonAsync(
            OperationRequest.Get(_path, "Account.Audits.List", parameters), AccountJsonContext.Default.AuditsByAccount, cancellationToken);
    }
}

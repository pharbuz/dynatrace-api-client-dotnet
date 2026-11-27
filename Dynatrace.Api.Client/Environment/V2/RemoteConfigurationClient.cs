using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Dynatrace.Api.Client.Internal.Serialization;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.EnvironmentV2JsonContext;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>
/// Remote configuration management of ActiveGates or OneAgents.
/// </summary>
public sealed class RemoteConfigurationClient
{
    private readonly DynatraceTransport _transport;
    private readonly string _path;
    private readonly string _operation;
    private readonly PagedList<JobsPage<RemoteConfigurationManagementJobSummary>, RemoteConfigurationManagementJobSummary> _list;

    internal RemoteConfigurationClient(DynatraceTransport transport, string target)
    {
        _transport = transport;
        _path = $"api/v2/{target}/remoteConfigurationManagement";
        _operation = target == "activeGates" ? "EnvironmentV2.ActiveGatesRemoteConfiguration" : "EnvironmentV2.OneAgentsRemoteConfiguration";
        _list = new(transport, _path, $"{_operation}.List", Ctx.Default.JobsPageRemoteConfigurationManagementJobSummary);
    }

    /// <summary>Lists remote configuration jobs, following all pages.</summary>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The jobs.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<RemoteConfigurationManagementJobSummary> ListAsync(DynatraceTime? from = null, DynatraceTime? to = null, CancellationToken cancellationToken = default)
        => _list.ListAsync(() => new QueryBuilder().AddIso("from", from).AddIso("to", to), cancellationToken);

    /// <summary>Gets one page of remote configuration jobs.</summary>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<RemoteConfigurationManagementJobSummary>> GetPageAsync(
        DynatraceTime? from = null, DynatraceTime? to = null, string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, () => new QueryBuilder().AddIso("from", from).AddIso("to", to), cancellationToken);

    /// <summary>Starts a remote configuration job (body <c>{entities, operations}</c>).</summary>
    /// <param name="entities">The entity identifiers.</param>
    /// <param name="operations">The operations.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The job.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<RemoteConfigurationManagementJob> CreateAsync(
        IEnumerable<string> entities, IEnumerable<RemoteConfigurationManagementOperation> operations, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.WithNode(HttpMethod.Post, _path, $"{_operation}.Create", Body(entities, operations)),
            Ctx.Default.RemoteConfigurationManagementJob,
            cancellationToken);

    /// <summary>Gets the currently running job.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The job, or <see langword="null"/> when the response is empty (no job running).</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<RemoteConfigurationManagementJob?> GetCurrentAsync(CancellationToken cancellationToken = default)
        => _transport.SendOptionalJsonAsync(OperationRequest.Get($"{_path}/current", $"{_operation}.GetCurrent"), Ctx.Default.RemoteConfigurationManagementJob, cancellationToken);

    /// <summary>
    /// Previews the effect of operations, following all pages. Sent as <c>POST …/preview</c> with a JSON body; later pages send only <c>nextPageKey</c> in the query.
    /// </summary>
    /// <param name="entities">The entity identifiers.</param>
    /// <param name="operations">The operations.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The previews.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<RemoteConfigurationManagementJobPreview> PreviewAsync(
        IEnumerable<string> entities, IEnumerable<RemoteConfigurationManagementOperation> operations, CancellationToken cancellationToken = default)
    {
        var body = Body(entities, operations);
        return Pager.EnumerateAsync<PreviewsPage<RemoteConfigurationManagementJobPreview>, RemoteConfigurationManagementJobPreview>(
            (nextPageKey, token) => _transport.SendJsonAsync(
                OperationRequest.WithNode(
                    HttpMethod.Post,
                    $"{_path}/preview",
                    $"{_operation}.Preview",
                    body.DeepClone(),
                    nextPageKey is null ? null : new QueryBuilder().Add("nextPageKey", nextPageKey)),
                Ctx.Default.PreviewsPageRemoteConfigurationManagementJobPreview,
                token),
            $"{_operation}.Preview",
            cancellationToken);
    }

    /// <summary>Validates operations.</summary>
    /// <param name="entities">The entity identifiers.</param>
    /// <param name="operations">The operations.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The validation errors, or <see langword="null"/> when the response is empty (valid).</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<RemoteConfigurationManagementValidationResult?> ValidateAsync(
        IEnumerable<string> entities, IEnumerable<RemoteConfigurationManagementOperation> operations, CancellationToken cancellationToken = default)
        => _transport.SendOptionalJsonAsync(
            OperationRequest.WithNode(HttpMethod.Post, $"{_path}/validator", $"{_operation}.Validate", Body(entities, operations)),
            Ctx.Default.RemoteConfigurationManagementValidationResult,
            cancellationToken);

    /// <summary>Gets a job.</summary>
    /// <param name="jobId">The job identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The job.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<RemoteConfigurationManagementJob> GetAsync(string jobId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get($"{_path}/{RequestUri.Segment(jobId, nameof(jobId))}", $"{_operation}.Get"), Ctx.Default.RemoteConfigurationManagementJob, cancellationToken);

    private static JsonObject Body(IEnumerable<string> entities, IEnumerable<RemoteConfigurationManagementOperation> operations)
    {
        ArgumentNullException.ThrowIfNull(entities);
        ArgumentNullException.ThrowIfNull(operations);
        return new JsonObject
        {
            ["entities"] = JsonBody.Strings(entities),
            ["operations"] = JsonBody.Array(
                operations,
                operation => new JsonObject { ["attribute"] = operation.Attribute, ["operation"] = operation.Operation }.Set("value", operation.Value)),
        };
    }
}

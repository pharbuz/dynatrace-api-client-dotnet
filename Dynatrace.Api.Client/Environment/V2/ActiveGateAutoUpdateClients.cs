using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.EnvironmentV2JsonContext;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>ActiveGate auto-update configuration.</summary>
public sealed class ActiveGateAutoUpdateConfigurationClient
{
    private const string GlobalPath = "api/v2/activeGates/autoUpdate";
    private readonly DynatraceTransport _transport;

    internal ActiveGateAutoUpdateConfigurationClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Gets the environment-wide auto-update setting.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ActiveGateGlobalAutoUpdateConfig> GetGlobalAsync(CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(GlobalPath, "EnvironmentV2.ActiveGateAutoUpdate.GetGlobal"), Ctx.Default.ActiveGateGlobalAutoUpdateConfig, cancellationToken);

    /// <summary>Sets the environment-wide auto-update setting (body <c>{"globalSetting": …}</c>).</summary>
    /// <param name="setting">The setting, for example <c>ENABLED</c>.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the setting has been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateGlobalAsync(string setting, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.WithNode(HttpMethod.Put, GlobalPath, "EnvironmentV2.ActiveGateAutoUpdate.UpdateGlobal", new JsonObject { ["globalSetting"] = setting }),
            cancellationToken);

    /// <summary>Validates an environment-wide auto-update setting.</summary>
    /// <param name="setting">The setting.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the setting is valid.</returns>
    /// <exception cref="DynatraceApiException">The setting is invalid or Dynatrace returned another error status.</exception>
    public Task ValidateGlobalAsync(string setting, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.WithNode(
                HttpMethod.Post, $"{GlobalPath}/validator", "EnvironmentV2.ActiveGateAutoUpdate.ValidateGlobal", new JsonObject { ["globalSetting"] = setting }),
            cancellationToken);

    /// <summary>Gets the auto-update configuration of an ActiveGate.</summary>
    /// <param name="activeGateId">The ActiveGate identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The configuration.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ActiveGateAutoUpdateConfig> GetAsync(string activeGateId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(ItemPath(activeGateId), "EnvironmentV2.ActiveGateAutoUpdate.Get"), Ctx.Default.ActiveGateAutoUpdateConfig, cancellationToken);

    /// <summary>Sets the auto-update setting of an ActiveGate (body <c>{"setting": …}</c>).</summary>
    /// <param name="activeGateId">The ActiveGate identifier.</param>
    /// <param name="setting">The setting, for example <c>INHERITED</c>.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the setting has been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateAsync(string activeGateId, string setting, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.WithNode(HttpMethod.Put, ItemPath(activeGateId), "EnvironmentV2.ActiveGateAutoUpdate.Update", new JsonObject { ["setting"] = setting }),
            cancellationToken);

    /// <summary>Validates an auto-update setting for an ActiveGate.</summary>
    /// <param name="activeGateId">The ActiveGate identifier.</param>
    /// <param name="setting">The setting.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the setting is valid.</returns>
    /// <exception cref="DynatraceApiException">The setting is invalid or Dynatrace returned another error status.</exception>
    public Task ValidateAsync(string activeGateId, string setting, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.WithNode(
                HttpMethod.Post, $"{ItemPath(activeGateId)}/validator", "EnvironmentV2.ActiveGateAutoUpdate.Validate", new JsonObject { ["setting"] = setting }),
            cancellationToken);

    private static string ItemPath(string activeGateId) => $"api/v2/activeGates/{RequestUri.Segment(activeGateId, nameof(activeGateId))}/autoUpdate";
}

/// <summary>ActiveGate update jobs.</summary>
public sealed class ActiveGateAutoUpdateJobsClient
{
    private readonly DynatraceTransport _transport;
    private readonly PagedList<AllUpdateJobsPage<UpdateJobList>, UpdateJobList> _list;

    internal ActiveGateAutoUpdateJobsClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, "api/v2/activeGates/updateJobs", "EnvironmentV2.ActiveGateUpdateJobs.List", Ctx.Default.AllUpdateJobsPageUpdateJobList);
    }

    /// <summary>Lists the update jobs of all ActiveGates (one entry per ActiveGate), following all pages.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The update jobs per ActiveGate.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<UpdateJobList> ListAsync(UpdateJobsQuery? query = null, CancellationToken cancellationToken = default)
        => _list.ListAsync((query ?? new UpdateJobsQuery()).ToQuery, cancellationToken);

    /// <summary>Gets one page of update jobs.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<UpdateJobList>> GetPageAsync(UpdateJobsQuery? query = null, string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, (query ?? new UpdateJobsQuery()).ToQuery, cancellationToken);

    /// <summary>Gets the update jobs of one ActiveGate.</summary>
    /// <param name="activeGateId">The ActiveGate identifier.</param>
    /// <param name="query">The filters.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The update jobs.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<UpdateJobList> GetForActiveGateAsync(string activeGateId, UpdateJobsQuery? query = null, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(JobsPath(activeGateId), "EnvironmentV2.ActiveGateUpdateJobs.GetForActiveGate", (query ?? new UpdateJobsQuery()).ToQuery()),
            Ctx.Default.UpdateJobList,
            cancellationToken);

    /// <summary>Starts an update job (body <c>{"targetVersion": …}</c>).</summary>
    /// <param name="activeGateId">The ActiveGate identifier.</param>
    /// <param name="targetVersion">The target version.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created job.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<UpdateJob> CreateAsync(string activeGateId, string targetVersion, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.WithNode(
                HttpMethod.Post, JobsPath(activeGateId), "EnvironmentV2.ActiveGateUpdateJobs.Create", new JsonObject { ["targetVersion"] = targetVersion }),
            Ctx.Default.UpdateJob,
            cancellationToken);

    /// <summary>Validates an update job.</summary>
    /// <param name="activeGateId">The ActiveGate identifier.</param>
    /// <param name="targetVersion">The target version.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the job is valid.</returns>
    /// <exception cref="DynatraceApiException">The job is invalid or Dynatrace returned another error status.</exception>
    public Task ValidateAsync(string activeGateId, string targetVersion, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.WithNode(
                HttpMethod.Post, $"{JobsPath(activeGateId)}/validator", "EnvironmentV2.ActiveGateUpdateJobs.Validate", new JsonObject { ["targetVersion"] = targetVersion }),
            cancellationToken);

    /// <summary>Gets an update job.</summary>
    /// <param name="activeGateId">The ActiveGate identifier.</param>
    /// <param name="jobId">The job identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The job.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<UpdateJob> GetJobAsync(string activeGateId, string jobId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(JobPath(activeGateId, jobId), "EnvironmentV2.ActiveGateUpdateJobs.GetJob"), Ctx.Default.UpdateJob, cancellationToken);

    /// <summary>Deletes an update job.</summary>
    /// <param name="activeGateId">The ActiveGate identifier.</param>
    /// <param name="jobId">The job identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the job has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteJobAsync(string activeGateId, string jobId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(OperationRequest.Delete(JobPath(activeGateId, jobId), "EnvironmentV2.ActiveGateUpdateJobs.DeleteJob"), cancellationToken);

    private static string JobsPath(string activeGateId) => $"api/v2/activeGates/{RequestUri.Segment(activeGateId, nameof(activeGateId))}/updateJobs";

    private static string JobPath(string activeGateId, string jobId) => $"{JobsPath(activeGateId)}/{RequestUri.Segment(jobId, nameof(jobId))}";
}

/// <summary>Filters of the ActiveGate update-job lists.</summary>
public sealed class UpdateJobsQuery
{
    /// <summary>Gets <c>from</c>.</summary>
    public DynatraceTime? From { get; init; }

    /// <summary>Gets <c>to</c>.</summary>
    public DynatraceTime? To { get; init; }

    /// <summary>Gets <c>startVersionCompareType</c>; see <see cref="VersionCompareTypeValues"/>.</summary>
    public string? StartVersionCompareType { get; init; }

    /// <summary>Gets <c>startVersion</c>.</summary>
    public string? StartVersion { get; init; }

    /// <summary>Gets <c>updateType</c>; see <see cref="UpdateTypeValues"/>.</summary>
    public string? UpdateType { get; init; }

    /// <summary>Gets <c>targetVersionCompareType</c>; see <see cref="VersionCompareTypeValues"/>.</summary>
    public string? TargetVersionCompareType { get; init; }

    /// <summary>Gets <c>targetVersion</c>.</summary>
    public string? TargetVersion { get; init; }

    internal QueryBuilder ToQuery()
        => new QueryBuilder()
            .AddIso("from", From)
            .AddIso("to", To)
            .Add("startVersionCompareType", StartVersionCompareType)
            .Add("startVersion", StartVersion)
            .Add("updateType", UpdateType)
            .Add("targetVersionCompareType", TargetVersionCompareType)
            .Add("targetVersion", TargetVersion);
}

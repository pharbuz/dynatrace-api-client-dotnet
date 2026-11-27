using System.Text.Json;
using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Dynatrace.Api.Client.Internal.Serialization;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.EnvironmentV2JsonContext;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Problems and problem comments.</summary>
public sealed class ProblemsClient
{
    private const string Path = "api/v2/problems";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<ProblemsPage<Problem>, Problem> _list;

    internal ProblemsClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "EnvironmentV2.Problems.List", Ctx.Default.ProblemsPageProblem);
    }

    /// <summary>Lists problems, following all pages.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The problems.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<Problem> ListAsync(ProblemsQuery? query = null, CancellationToken cancellationToken = default)
        => _list.ListAsync((query ?? new ProblemsQuery()).ToQuery, cancellationToken);

    /// <summary>Gets one page of problems.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<Problem>> GetPageAsync(ProblemsQuery? query = null, string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, (query ?? new ProblemsQuery()).ToQuery, cancellationToken);

    /// <summary>Gets a problem; evidence and impacts are read as the class for their type.</summary>
    /// <param name="problemId">The problem identifier.</param>
    /// <param name="fields">The fields to include (<c>fields</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The problem.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<Problem> GetAsync(string problemId, string? fields = null, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(ItemPath(problemId), "EnvironmentV2.Problems.Get", new QueryBuilder().Add("fields", fields)), Ctx.Default.Problem, cancellationToken);

    /// <summary>Closes a problem (body <c>{"message": …}</c>).</summary>
    /// <param name="problemId">The problem identifier.</param>
    /// <param name="message">The closing comment.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The close result.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<ProblemCloseResult> CloseAsync(string problemId, string message, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.WithNode(HttpMethod.Post, $"{ItemPath(problemId)}/close", "EnvironmentV2.Problems.Close", new JsonObject { ["message"] = message }),
            Ctx.Default.ProblemCloseResult,
            cancellationToken);

    /// <summary>Lists the comments of a problem, following all pages.</summary>
    /// <param name="problemId">The problem identifier.</param>
    /// <param name="pageSize">The page size (<c>pageSize</c>, default 10).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The comments.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<Comment> ListCommentsAsync(string problemId, int? pageSize = 10, CancellationToken cancellationToken = default)
        => new PagedList<CommentsPage<Comment>, Comment>(_transport, $"{ItemPath(problemId)}/comments", "EnvironmentV2.Problems.ListComments", Ctx.Default.CommentsPageComment)
            .ListAsync(() => new QueryBuilder().Add("pageSize", pageSize), cancellationToken);

    /// <summary>Gets a comment.</summary>
    /// <param name="problemId">The problem identifier.</param>
    /// <param name="commentId">The comment identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The comment.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<Comment> GetCommentAsync(string problemId, string commentId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(OperationRequest.Get(CommentPath(problemId, commentId), "EnvironmentV2.Problems.GetComment"), Ctx.Default.Comment, cancellationToken);

    /// <summary>Adds a comment (body <c>{message, context}</c>).</summary>
    /// <param name="problemId">The problem identifier.</param>
    /// <param name="message">The comment text.</param>
    /// <param name="context">The comment context.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The created comment, as returned, or <see langword="null"/> for an empty response.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<Comment?> AddCommentAsync(string problemId, string message, string? context = null, CancellationToken cancellationToken = default)
        => _transport.SendOptionalJsonAsync(
            OperationRequest.WithNode(HttpMethod.Post, $"{ItemPath(problemId)}/comments", "EnvironmentV2.Problems.AddComment", CommentBody(message, context)),
            Ctx.Default.Comment,
            cancellationToken);

    /// <summary>Updates a comment (body <c>{message, context}</c>).</summary>
    /// <param name="problemId">The problem identifier.</param>
    /// <param name="commentId">The comment identifier.</param>
    /// <param name="message">The comment text.</param>
    /// <param name="context">The comment context.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the comment has been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateCommentAsync(string problemId, string commentId, string message, string? context = null, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.WithNode(HttpMethod.Put, CommentPath(problemId, commentId), "EnvironmentV2.Problems.UpdateComment", CommentBody(message, context)),
            cancellationToken);

    /// <summary>Deletes a comment.</summary>
    /// <param name="problemId">The problem identifier.</param>
    /// <param name="commentId">The comment identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the comment has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteCommentAsync(string problemId, string commentId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(OperationRequest.Delete(CommentPath(problemId, commentId), "EnvironmentV2.Problems.DeleteComment"), cancellationToken);

    private static JsonObject CommentBody(string message, string? context)
    {
        ArgumentNullException.ThrowIfNull(message);
        return new JsonObject { ["message"] = message }.Set("context", context);
    }

    private static string ItemPath(string problemId) => $"{Path}/{RequestUri.Segment(problemId, nameof(problemId))}";

    private static string CommentPath(string problemId, string commentId) => $"{ItemPath(problemId)}/comments/{RequestUri.Segment(commentId, nameof(commentId))}";
}

/// <summary>Filters of <see cref="ProblemsClient.ListAsync"/>.</summary>
public sealed class ProblemsQuery
{
    /// <summary>Gets <c>problemSelector</c>.</summary>
    public string? ProblemSelector { get; init; }

    /// <summary>Gets <c>entitySelector</c>.</summary>
    public string? EntitySelector { get; init; }

    /// <summary>Gets <c>fields</c>.</summary>
    public string? Fields { get; init; }

    /// <summary>Gets <c>from</c>.</summary>
    public DynatraceTime? From { get; init; }

    /// <summary>Gets <c>to</c>.</summary>
    public DynatraceTime? To { get; init; }

    /// <summary>Gets <c>sort</c>.</summary>
    public string? Sort { get; init; }

    /// <summary>Gets <c>pageSize</c>.</summary>
    public int? PageSize { get; init; }

    internal QueryBuilder ToQuery()
        => new QueryBuilder()
            .Add("problemSelector", ProblemSelector)
            .Add("entitySelector", EntitySelector)
            .Add("fields", Fields)
            .AddIso("from", From)
            .AddIso("to", To)
            .Add("sort", Sort)
            .Add("pageSize", PageSize);
}

/// <summary>Security problems, events, muting, remediation and vulnerable functions.</summary>
public sealed class SecurityProblemsClient
{
    private const string Path = "api/v2/securityProblems";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<SecurityProblemsPage<SecurityProblem>, SecurityProblem> _list;

    internal SecurityProblemsClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "EnvironmentV2.SecurityProblems.List", Ctx.Default.SecurityProblemsPageSecurityProblem);
    }

    /// <summary>Lists security problems, following all pages.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The security problems.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<SecurityProblem> ListAsync(SecurityProblemsQuery? query = null, CancellationToken cancellationToken = default)
        => _list.ListAsync((query ?? new SecurityProblemsQuery()).ToQuery, cancellationToken);

    /// <summary>Gets one page of security problems.</summary>
    /// <param name="query">The filters; sent with the first page only.</param>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<SecurityProblem>> GetPageAsync(
        SecurityProblemsQuery? query = null, string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, (query ?? new SecurityProblemsQuery()).ToQuery, cancellationToken);

    /// <summary>Gets a security problem.</summary>
    /// <param name="securityProblemId">The security problem identifier.</param>
    /// <param name="fields">The fields to include (<c>fields</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The security problem.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<SecurityProblem> GetAsync(string securityProblemId, string? fields = null, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(ItemPath(securityProblemId), "EnvironmentV2.SecurityProblems.Get", new QueryBuilder().Add("fields", fields)),
            Ctx.Default.SecurityProblem,
            cancellationToken);

    /// <summary>Lists the events of a security problem, following all pages.</summary>
    /// <param name="securityProblemId">The security problem identifier.</param>
    /// <param name="from">The start of the timeframe (<c>from</c>).</param>
    /// <param name="to">The end of the timeframe (<c>to</c>).</param>
    /// <param name="pageSize">The page size (<c>pageSize</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The events.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<SecurityProblemEvent> ListEventsAsync(
        string securityProblemId, DynatraceTime? from = null, DynatraceTime? to = null, int? pageSize = null, CancellationToken cancellationToken = default)
        => new PagedList<EventsPage<SecurityProblemEvent>, SecurityProblemEvent>(
                _transport, $"{ItemPath(securityProblemId)}/events", "EnvironmentV2.SecurityProblems.ListEvents", Ctx.Default.EventsPageSecurityProblemEvent)
            .ListAsync(() => new QueryBuilder().Add("pageSize", pageSize).AddIso("from", from).AddIso("to", to), cancellationToken);

    /// <summary>Mutes a security problem (body <c>{reason, comment}</c>).</summary>
    /// <param name="securityProblemId">The security problem identifier.</param>
    /// <param name="reason">The reason; see <see cref="MuteReasonValues"/>.</param>
    /// <param name="comment">The comment.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the problem has been muted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task MuteAsync(string securityProblemId, string reason, string? comment = null, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.WithNode(HttpMethod.Post, $"{ItemPath(securityProblemId)}/mute", "EnvironmentV2.SecurityProblems.Mute", MuteBody(reason, comment)),
            cancellationToken);

    /// <summary>Unmutes a security problem (body <c>{reason, comment}</c>).</summary>
    /// <param name="securityProblemId">The security problem identifier.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="comment">The comment.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the problem has been unmuted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UnmuteAsync(string securityProblemId, string reason, string? comment = null, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.WithNode(HttpMethod.Post, $"{ItemPath(securityProblemId)}/unmute", "EnvironmentV2.SecurityProblems.Unmute", MuteBody(reason, comment)),
            cancellationToken);

    /// <summary>Mutes several security problems (body <c>{reason, comment, securityProblemIds}</c>).</summary>
    /// <param name="reason">The reason.</param>
    /// <param name="securityProblemIds">The security problem identifiers.</param>
    /// <param name="comment">The comment.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The result per problem.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<BulkMuteResponse> BulkMuteAsync(string reason, IEnumerable<string> securityProblemIds, string? comment = null, CancellationToken cancellationToken = default)
        => Bulk($"{Path}/mute", "EnvironmentV2.SecurityProblems.BulkMute", reason, comment, "securityProblemIds", securityProblemIds, cancellationToken);

    /// <summary>Unmutes several security problems (body <c>{reason, comment, securityProblemIds}</c>).</summary>
    /// <param name="reason">The reason.</param>
    /// <param name="securityProblemIds">The security problem identifiers.</param>
    /// <param name="comment">The comment.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The result per problem.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<BulkMuteResponse> BulkUnmuteAsync(string reason, IEnumerable<string> securityProblemIds, string? comment = null, CancellationToken cancellationToken = default)
        => Bulk($"{Path}/unmute", "EnvironmentV2.SecurityProblems.BulkUnmute", reason, comment, "securityProblemIds", securityProblemIds, cancellationToken);

    /// <summary>Lists the remediation items of a security problem (the <c>remediationItems</c> list of one response).</summary>
    /// <param name="securityProblemId">The security problem identifier.</param>
    /// <param name="remediationItemSelector">The selector (<c>remediationItemSelector</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The remediation items.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public async Task<IReadOnlyList<RemediationItem>> ListRemediationItemsAsync(
        string securityProblemId, string? remediationItemSelector = null, CancellationToken cancellationToken = default)
    {
        var list = await _transport.SendJsonAsync(
                OperationRequest.Get(
                    RemediationPath(securityProblemId),
                    "EnvironmentV2.SecurityProblems.ListRemediationItems",
                    new QueryBuilder().Add("remediationItemSelector", remediationItemSelector)),
                Ctx.Default.RemediationItemList,
                cancellationToken)
            .ConfigureAwait(false);
        return list.RemediationItems ?? [];
    }

    /// <summary>Gets a remediation item.</summary>
    /// <param name="securityProblemId">The security problem identifier.</param>
    /// <param name="remediationItemId">The remediation item identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The remediation item.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<RemediationItem> GetRemediationItemAsync(string securityProblemId, string remediationItemId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(RemediationItemPath(securityProblemId, remediationItemId), "EnvironmentV2.SecurityProblems.GetRemediationItem"),
            Ctx.Default.RemediationItem,
            cancellationToken);

    /// <summary>Sets the mute state of a remediation item (body <c>{muted, reason, comment}</c>).</summary>
    /// <param name="securityProblemId">The security problem identifier.</param>
    /// <param name="remediationItemId">The remediation item identifier.</param>
    /// <param name="muted">Whether the item is muted.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="comment">The comment.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the mute state has been set.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task SetRemediationItemMuteStateAsync(
        string securityProblemId, string remediationItemId, bool muted, string reason, string comment, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.WithNode(
                HttpMethod.Put,
                $"{RemediationItemPath(securityProblemId, remediationItemId)}/muteState",
                "EnvironmentV2.SecurityProblems.SetRemediationItemMuteState",
                new JsonObject { ["muted"] = muted, ["reason"] = reason, ["comment"] = comment }),
            cancellationToken);

    /// <summary>Lists the progress entities of a remediation item (the <c>remediationProgressEntities</c> list of one response).</summary>
    /// <param name="securityProblemId">The security problem identifier.</param>
    /// <param name="remediationItemId">The remediation item identifier.</param>
    /// <param name="remediationProgressEntitySelector">The selector (<c>remediationProgressEntitySelector</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The progress entities.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public async Task<IReadOnlyList<RemediationProgressEntity>> ListRemediationProgressEntitiesAsync(
        string securityProblemId, string remediationItemId, string? remediationProgressEntitySelector = null, CancellationToken cancellationToken = default)
    {
        var list = await _transport.SendJsonAsync(
                OperationRequest.Get(
                    $"{RemediationItemPath(securityProblemId, remediationItemId)}/remediationProgressEntities",
                    "EnvironmentV2.SecurityProblems.ListRemediationProgressEntities",
                    new QueryBuilder().Add("remediationProgressEntitySelector", remediationProgressEntitySelector)),
                Ctx.Default.RemediationProgressEntityList,
                cancellationToken)
            .ConfigureAwait(false);
        return list.RemediationProgressEntities ?? [];
    }

    /// <summary>Mutes several remediation items (body <c>{reason, comment, remediationItemIds}</c>).</summary>
    /// <param name="securityProblemId">The security problem identifier.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="remediationItemIds">The remediation item identifiers.</param>
    /// <param name="comment">The comment.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The result per item.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<BulkMuteResponse> BulkMuteRemediationItemsAsync(
        string securityProblemId, string reason, IEnumerable<string> remediationItemIds, string? comment = null, CancellationToken cancellationToken = default)
        => Bulk(
            $"{RemediationPath(securityProblemId)}/mute", "EnvironmentV2.SecurityProblems.BulkMuteRemediationItems", reason, comment, "remediationItemIds", remediationItemIds, cancellationToken);

    /// <summary>Unmutes several remediation items (body <c>{reason, comment, remediationItemIds}</c>).</summary>
    /// <param name="securityProblemId">The security problem identifier.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="remediationItemIds">The remediation item identifiers.</param>
    /// <param name="comment">The comment.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The result per item.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<BulkMuteResponse> BulkUnmuteRemediationItemsAsync(
        string securityProblemId, string reason, IEnumerable<string> remediationItemIds, string? comment = null, CancellationToken cancellationToken = default)
        => Bulk(
            $"{RemediationPath(securityProblemId)}/unmute", "EnvironmentV2.SecurityProblems.BulkUnmuteRemediationItems", reason, comment, "remediationItemIds", remediationItemIds, cancellationToken);

    /// <summary>Updates and deletes tracking links of remediation items (body <c>{updates, deletes}</c>; both default to empty arrays).</summary>
    /// <param name="securityProblemId">The security problem identifier.</param>
    /// <param name="updates">The link updates, sent unchanged.</param>
    /// <param name="deletes">The remediation item identifiers whose links are deleted.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the links have been updated.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task UpdateRemediationItemsTrackingLinksAsync(
        string securityProblemId, IEnumerable<JsonElement>? updates = null, IEnumerable<string>? deletes = null, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.WithNode(
                HttpMethod.Post,
                $"{RemediationPath(securityProblemId)}/trackingLinks",
                "EnvironmentV2.SecurityProblems.UpdateRemediationItemsTrackingLinks",
                new JsonObject
                {
                    ["updates"] = JsonBody.Array(updates ?? [], update => JsonNode.Parse(update.GetRawText())),
                    ["deletes"] = JsonBody.Strings(deletes ?? []),
                }),
            cancellationToken);

    /// <summary>Lists the vulnerable functions of a security problem.</summary>
    /// <param name="securityProblemId">The security problem identifier.</param>
    /// <param name="vulnerableFunctionsSelector">The selector (<c>vulnerableFunctionsSelector</c>).</param>
    /// <param name="groupBy">The grouping (<c>groupBy</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The vulnerable functions.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<VulnerableFunctionsContainer> ListVulnerableFunctionsAsync(
        string securityProblemId, string? vulnerableFunctionsSelector = null, string? groupBy = null, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(
                $"{ItemPath(securityProblemId)}/vulnerableFunctions",
                "EnvironmentV2.SecurityProblems.ListVulnerableFunctions",
                new QueryBuilder().Add("vulnerableFunctionsSelector", vulnerableFunctionsSelector).Add("groupBy", groupBy)),
            Ctx.Default.VulnerableFunctionsContainer,
            cancellationToken);

    private static JsonObject MuteBody(string reason, string? comment)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        return new JsonObject { ["reason"] = reason }.Set("comment", comment);
    }

    private static string ItemPath(string securityProblemId) => $"{Path}/{RequestUri.Segment(securityProblemId, nameof(securityProblemId))}";

    private static string RemediationPath(string securityProblemId) => $"{ItemPath(securityProblemId)}/remediationItems";

    private static string RemediationItemPath(string securityProblemId, string remediationItemId)
        => $"{RemediationPath(securityProblemId)}/{RequestUri.Segment(remediationItemId, nameof(remediationItemId))}";

    private Task<BulkMuteResponse> Bulk(
        string path, string operation, string reason, string? comment, string idsKey, IEnumerable<string> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        var body = MuteBody(reason, comment);
        body[idsKey] = JsonBody.Strings(ids);
        return _transport.SendJsonAsync(OperationRequest.WithNode(HttpMethod.Post, path, operation, body), Ctx.Default.BulkMuteResponse, cancellationToken);
    }
}

/// <summary>Filters of <see cref="SecurityProblemsClient.ListAsync"/>.</summary>
public sealed class SecurityProblemsQuery
{
    /// <summary>Gets <c>pageSize</c>.</summary>
    public int? PageSize { get; init; }

    /// <summary>Gets <c>securityProblemSelector</c>.</summary>
    public string? SecurityProblemSelector { get; init; }

    /// <summary>Gets <c>sort</c>.</summary>
    public string? Sort { get; init; }

    /// <summary>Gets <c>fields</c>.</summary>
    public string? Fields { get; init; }

    /// <summary>Gets <c>from</c>.</summary>
    public DynatraceTime? From { get; init; }

    /// <summary>Gets <c>to</c>.</summary>
    public DynatraceTime? To { get; init; }

    internal QueryBuilder ToQuery()
        => new QueryBuilder()
            .Add("pageSize", PageSize)
            .Add("securityProblemSelector", SecurityProblemSelector)
            .Add("sort", Sort)
            .Add("fields", Fields)
            .AddIso("from", From)
            .AddIso("to", To);
}

/// <summary>The <c>remediationItems</c> list of a response.</summary>
internal sealed class RemediationItemList : DynatraceModel
{
    public IReadOnlyList<RemediationItem>? RemediationItems { get; set; }
}

/// <summary>The <c>remediationProgressEntities</c> list of a response.</summary>
internal sealed class RemediationProgressEntityList : DynatraceModel
{
    public IReadOnlyList<RemediationProgressEntity>? RemediationProgressEntities { get; set; }
}

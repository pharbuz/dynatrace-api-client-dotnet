using System.Text.Json;
using Dynatrace.Api.Client.Internal.Http;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.PlatformJsonContext;

namespace Dynatrace.Api.Client.Platform.DavisCopilot;

/// <summary>Davis CoPilot skills.</summary>
public sealed class DavisCopilotClient
{
    private const string BasePath = "platform/davis/copilot/v1/skills";
    private readonly DynatraceTransport _transport;

    internal DavisCopilotClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Lists the skills available to the token.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The skills.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AvailableSkillsResponse> ListSkillsAsync(CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(OperationRequest.Get(BasePath, "Platform.DavisCopilot.ListSkills"), Ctx.Default.AvailableSkillsResponse, cancellationToken);

    /// <summary>Sends a conversation message and reads the JSON response (<c>Accept: application/json</c>).</summary>
    /// <param name="payload">The message, sent unchanged.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The response.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<RecommenderResponse> SendConversationMessageAsync(JsonElement payload, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(MessageRequest(payload, DynatraceRequest.JsonAccept), Ctx.Default.RecommenderResponse, cancellationToken);

    /// <summary>
    /// Sends a conversation message and returns the raw streamed response, for example NDJSON tokens with
    /// <c>application/x-ndjson</c>. Dispose the result.
    /// </summary>
    /// <param name="payload">The message, sent unchanged.</param>
    /// <param name="accept">The <c>Accept</c> header (default <c>application/x-ndjson</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The streamed response.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatraceBinaryResponse> SendConversationMessageRawAsync(
        JsonElement payload, string accept = "application/x-ndjson", CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accept);
        return _transport.SendBinaryAsync(MessageRequest(payload, accept), cancellationToken);
    }

    /// <summary>Submits feedback on a conversation.</summary>
    /// <param name="payload">The feedback, sent unchanged.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the feedback has been accepted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task SubmitConversationFeedbackAsync(JsonElement payload, CancellationToken cancellationToken = default)
        => _transport.SendAsync(Post("conversations:feedback", "Platform.DavisCopilot.SubmitConversationFeedback", payload), cancellationToken);

    /// <summary>Searches documents.</summary>
    /// <param name="payload">The search request, sent unchanged.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The results.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DocumentSearchResponse> DocumentSearchAsync(JsonElement payload, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(Post("document-search:execute", "Platform.DavisCopilot.DocumentSearch", payload), Ctx.Default.DocumentSearchResponse, cancellationToken);

    /// <summary>Explains a DQL query in natural language.</summary>
    /// <param name="payload">The request, sent unchanged.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The explanation.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<Dql2NlResponse> ExplainDqlQueryAsync(JsonElement payload, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(Post("dql2nl:explain", "Platform.DavisCopilot.ExplainDqlQuery", payload), Ctx.Default.Dql2NlResponse, cancellationToken);

    /// <summary>Submits feedback on a DQL explanation.</summary>
    /// <param name="payload">The feedback, sent unchanged.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the feedback has been accepted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task SubmitDql2NlFeedbackAsync(JsonElement payload, CancellationToken cancellationToken = default)
        => _transport.SendAsync(Post("dql2nl:feedback", "Platform.DavisCopilot.SubmitDql2NlFeedback", payload), cancellationToken);

    /// <summary>Generates a DQL query from natural language.</summary>
    /// <param name="payload">The request, sent unchanged.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The generated query.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<Nl2DqlResponse> GenerateDqlQueryAsync(JsonElement payload, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(Post("nl2dql:generate", "Platform.DavisCopilot.GenerateDqlQuery", payload), Ctx.Default.Nl2DqlResponse, cancellationToken);

    /// <summary>Submits feedback on a generated DQL query.</summary>
    /// <param name="payload">The feedback, sent unchanged.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the feedback has been accepted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task SubmitNl2DqlFeedbackAsync(JsonElement payload, CancellationToken cancellationToken = default)
        => _transport.SendAsync(Post("nl2dql:feedback", "Platform.DavisCopilot.SubmitNl2DqlFeedback", payload), cancellationToken);

    private static DynatraceRequest MessageRequest(JsonElement payload, string accept)
        => new(HttpMethod.Post, $"{BasePath}/conversations:message", "Platform.DavisCopilot.SendConversationMessage")
        {
            Content = Contents.Json(payload),
            Accept = accept,
        };

    private static DynatraceRequest Post(string action, string operation, JsonElement payload)
        => new(HttpMethod.Post, $"{BasePath}/{action}", operation) { Content = Contents.Json(payload) };
}

using System.Text.Json;
using Dynatrace.Api.Client.Internal.Http;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.PlatformJsonContext;

namespace Dynatrace.Api.Client.Platform.Davis;

/// <summary>Davis analyzers.</summary>
public sealed class DavisAnalyzersClient
{
    private readonly DynatraceTransport _transport;

    internal DavisAnalyzersClient(DynatraceTransport transport) => _transport = transport;

    /// <summary>Starts an analyzer (<c>POST …/analyzers/{name}:execute</c>).</summary>
    /// <param name="analyzerName">The analyzer name, for example <c>dt.statistics.GenericForecastAnalyzer</c>.</param>
    /// <param name="payload">The analyzer input, sent unchanged.</param>
    /// <param name="timeoutSeconds">How long to wait for the result (<c>timeout-seconds</c>).</param>
    /// <param name="enablePreview">Whether to enable preview analyzers (<c>enable-preview</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The result, or a request token to poll.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AnalyzerExecuteResult> ExecuteAsync(
        string analyzerName, JsonElement payload, int? timeoutSeconds = null, bool? enablePreview = null, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            new DynatraceRequest(HttpMethod.Post, $"{AnalyzerPath(analyzerName)}:execute", "Platform.DavisAnalyzers.Execute")
            {
                Query = new QueryBuilder().Add("timeout-seconds", timeoutSeconds).Add("enable-preview", enablePreview),
                Content = Contents.Json(payload),
            },
            Ctx.Default.AnalyzerExecuteResult,
            cancellationToken);

    /// <summary>Polls an analyzer execution (<c>GET …/analyzers/{name}:poll</c>).</summary>
    /// <param name="analyzerName">The analyzer name.</param>
    /// <param name="requestToken">The request token from <see cref="ExecuteAsync"/> (<c>request-token</c>).</param>
    /// <param name="timeoutSeconds">How long to wait for the result (<c>timeout-seconds</c>).</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The result.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AnalyzerPollResult> PollAsync(string analyzerName, string requestToken, int? timeoutSeconds = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(requestToken);
        return _transport.SendJsonAsync(
            OperationRequest.Get(
                $"{AnalyzerPath(analyzerName)}:poll", "Platform.DavisAnalyzers.Poll", new QueryBuilder().Add("request-token", requestToken).Add("timeout-seconds", timeoutSeconds)),
            Ctx.Default.AnalyzerPollResult,
            cancellationToken);
    }

    /// <summary>Only the analyzer name is escaped; the <c>:execute</c>/<c>:poll</c> suffix stays literal.</summary>
    private static string AnalyzerPath(string analyzerName)
        => $"platform/davis/analyzers/v1/analyzers/{RequestUri.Segment(analyzerName, nameof(analyzerName))}";
}

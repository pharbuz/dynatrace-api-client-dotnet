using System.Diagnostics;
using System.Diagnostics.Metrics;
using Microsoft.Extensions.Logging;

namespace Dynatrace.Api.Client.Internal.Http;

/// <summary>Log messages. Never log headers, query strings, tokens or bodies.</summary>
internal static partial class HttpLog
{
    [LoggerMessage(EventId = 1, Level = LogLevel.Debug, Message = "Sending {Method} {Path} ({Operation})")]
    internal static partial void Sending(ILogger logger, string method, string path, string operation);

    [LoggerMessage(EventId = 2, Level = LogLevel.Debug, Message = "{Method} {Path} returned {StatusCode} after {ElapsedMilliseconds} ms")]
    internal static partial void Received(ILogger logger, string method, string path, int statusCode, long elapsedMilliseconds);

    [LoggerMessage(EventId = 3, Level = LogLevel.Debug, Message = "Retrying {Method} {Path} after {Reason} (retry {Retry})")]
    internal static partial void Retrying(ILogger logger, string method, string path, string reason, int retry);

    [LoggerMessage(EventId = 4, Level = LogLevel.Warning, Message = "Sleeping for {DelaySeconds}s because we have received an HTTP 429 for {Method} {Path}")]
    internal static partial void RateLimited(ILogger logger, double delaySeconds, string method, string path);

    [LoggerMessage(EventId = 5, Level = LogLevel.Debug, Message = "Obtained an OAuth access token from Dynatrace SSO")]
    internal static partial void TokenAcquired(ILogger logger);

    [LoggerMessage(EventId = 6, Level = LogLevel.Debug, Message = "Replaying {Method} {Path} with a new OAuth token after HTTP 401")]
    internal static partial void ReplayingUnauthorized(ILogger logger, string method, string path);

    [LoggerMessage(EventId = 7, Level = LogLevel.Warning, Message = "Some data points were invalid, removing data points older than {Cutoff}")]
    internal static partial void InvalidDataPointsRemoved(ILogger logger, DateTimeOffset cutoff);
}

internal static class Telemetry
{
    internal const string Name = "Dynatrace.Api.Client";

    internal static readonly ActivitySource ActivitySource = new(Name);

    private static readonly Meter Meter = new(Name);

    internal static readonly Counter<long> Retries = Meter.CreateCounter<long>("dynatrace.api.retries");
}

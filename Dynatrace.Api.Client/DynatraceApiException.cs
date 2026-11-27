using System.Net;

namespace Dynatrace.Api.Client;

/// <summary>
/// Dynatrace answered an operation with an unsuccessful HTTP status (after any retries).
/// The response body is available in <see cref="ResponseBody"/> and is deliberately not part of <see cref="Exception.Message"/>.
/// </summary>
public sealed class DynatraceApiException : HttpRequestException
{
    internal DynatraceApiException(
        HttpStatusCode statusCode,
        string operation,
        string method,
        string requestPath,
        TimeSpan? retryAfter,
        string? responseBody,
        string? responseContentType)
        : base(
            $"Dynatrace operation '{operation}' ({method} {requestPath}) returned HTTP {(int)statusCode}.",
            null,
            statusCode)
    {
        Operation = operation;
        Method = method;
        RequestPath = requestPath;
        RetryAfter = retryAfter;
        ResponseBody = responseBody;
        ResponseContentType = responseContentType;
    }

    /// <summary>Gets the name of the client operation that failed.</summary>
    public string Operation { get; }

    /// <summary>Gets the HTTP method of the request.</summary>
    public string Method { get; }

    /// <summary>Gets the request path, without the query string.</summary>
    public string RequestPath { get; }

    /// <summary>Gets the delay the server asked for in <c>Retry-After</c>, if any.</summary>
    public TimeSpan? RetryAfter { get; }

    /// <summary>Gets the response body as text, truncated to 64 KiB, or <see langword="null"/> when there was none.</summary>
    public string? ResponseBody { get; }

    /// <summary>Gets the media type of the response body, if any.</summary>
    public string? ResponseContentType { get; }
}

using System.Net;

namespace Dynatrace.Api.Client;

/// <summary>An OAuth access token could not be obtained from Dynatrace SSO.</summary>
public sealed class DynatraceAuthenticationException : Exception
{
    internal DynatraceAuthenticationException(
        string message, HttpStatusCode? statusCode = null, string? responseBody = null, Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
    }

    /// <summary>Gets the HTTP status returned by SSO, when it answered.</summary>
    public HttpStatusCode? StatusCode { get; }

    /// <summary>Gets the SSO response body, truncated to 64 KiB, when it answered with an error.</summary>
    public string? ResponseBody { get; }
}

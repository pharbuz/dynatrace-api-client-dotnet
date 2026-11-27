namespace Dynatrace.Api.Client;

/// <summary>How a client reacts to HTTP 429 (Too Many Requests) after its retries are exhausted.</summary>
public enum TooManyRequestsStrategy
{
    /// <summary>Report the 429 response as a <see cref="DynatraceApiException"/>. The default.</summary>
    Fail = 0,

    /// <summary>
    /// Wait for the <c>Retry-After</c> delay (5 seconds when absent) and send the request again, for as long as the
    /// server answers 429.
    /// </summary>
    Wait = 1,
}

using System.Net;
using Microsoft.Extensions.Logging;

namespace Dynatrace.Api.Client;

/// <summary>
/// Settings for a Dynatrace client.
/// </summary>
public sealed class DynatraceClientOptions
{
    /// <summary>
    /// Gets the HTTPS base address: the environment URL, its <c>apps</c> URL for the platform client, or the
    /// Account Management URL. Required for environment and platform clients; the account client defaults to
    /// <c>https://api.dynatrace.com/</c>.
    /// </summary>
    public Uri? Endpoint { get; init; }

    /// <summary>
    /// Gets the time budget of one operation, including retries and waits for HTTP 429.
    /// <see langword="null"/> (the default) means no time limit.
    /// </summary>
    public TimeSpan? Timeout { get; init; }

    /// <summary>Gets the time limit for an OAuth token request. Defaults to 30 seconds.</summary>
    public TimeSpan TokenTimeout { get; init; } = TimeSpan.FromSeconds(30);

    /// <summary>Gets the retry settings. Retries are off by default.</summary>
    public DynatraceRetryOptions Retry { get; init; } = new();

    /// <summary>Gets the reaction to HTTP 429. Defaults to <see cref="TooManyRequestsStrategy.Fail"/>.</summary>
    public TooManyRequestsStrategy TooManyRequests { get; init; } = TooManyRequestsStrategy.Fail;

    /// <summary>
    /// Gets headers added to every request. Operation-specific headers replace them; <c>Authorization</c>,
    /// <c>Cookie</c> and content headers cannot be set here.
    /// </summary>
    public IReadOnlyDictionary<string, string>? DefaultHeaders { get; init; }

    /// <summary>Gets the Dynatrace Managed session cookies to send, if any.</summary>
    public ManagedClusterSession? ManagedClusterSession { get; init; }

    /// <summary>
    /// Gets the proxy used by an <see cref="HttpClient"/> the library creates. Ignored when you supply your own
    /// <see cref="HttpClient"/>.
    /// </summary>
    public IWebProxy? Proxy { get; init; }

    /// <summary>
    /// Gets a value indicating whether an <see cref="HttpClient"/> created by the library follows redirects.
    /// Defaults to <see langword="true"/>. Ignored for a supplied <see cref="HttpClient"/>.
    /// </summary>
    public bool FollowRedirects { get; init; } = true;

    /// <summary>Gets the factory for the client's loggers. No logging when <see langword="null"/>.</summary>
    public ILoggerFactory? LoggerFactory { get; init; }

    internal TimeProvider TimeProvider { get; init; } = TimeProvider.System;

    internal void Validate(string parameterName)
    {
        if (Timeout is { } timeout && (timeout <= TimeSpan.Zero || timeout.TotalMilliseconds > uint.MaxValue - 1d))
        {
            throw new ArgumentOutOfRangeException(parameterName, "The timeout must be positive and at most about 49 days.");
        }

        if (TokenTimeout <= TimeSpan.Zero || TokenTimeout.TotalMilliseconds > uint.MaxValue - 1d)
        {
            throw new ArgumentOutOfRangeException(parameterName, "The token timeout must be positive and at most about 49 days.");
        }

        if (Retry is null)
        {
            throw new ArgumentException("Retry options are required.", parameterName);
        }

        if (Retry.MaxRetries < 0 || Retry.RetryDelay < TimeSpan.Zero || Retry.RetryStatusCodes is null)
        {
            throw new ArgumentOutOfRangeException(
                parameterName, "Retries and the retry delay cannot be negative, and retry status codes are required.");
        }

        if (!Enum.IsDefined(TooManyRequests))
        {
            throw new ArgumentOutOfRangeException(parameterName, "Unknown too-many-requests strategy.");
        }

        if (TimeProvider is null)
        {
            throw new ArgumentException("A time provider is required.", parameterName);
        }

        foreach (var (name, value) in DefaultHeaders ?? new Dictionary<string, string>())
        {
            Internal.Http.HeaderValidation.ValidateDefaultHeader(name, value, parameterName);
        }
    }
}

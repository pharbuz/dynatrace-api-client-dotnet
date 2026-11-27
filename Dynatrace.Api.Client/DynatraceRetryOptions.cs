using System.Collections.Frozen;

namespace Dynatrace.Api.Client;

/// <summary>
/// Retry settings.
/// Retries are off by default.
/// </summary>
/// <remarks>
/// When enabled, every HTTP method is retried, after a fixed delay, on a status in <see cref="RetryStatusCodes"/> or
/// on a transport failure. Retrying non-idempotent requests can repeat their effect.
/// </remarks>
public sealed class DynatraceRetryOptions
{
    /// <summary>Gets the status codes retried by default: 400, 401, 403, 404, 413, 429, 500, 502, 503 and 504.</summary>
    public static IReadOnlySet<int> DefaultRetryStatusCodes { get; } =
        new[] { 400, 401, 403, 404, 413, 429, 500, 502, 503, 504 }.ToFrozenSet();

    /// <summary>Gets the number of additional attempts after the first one. Defaults to 0.</summary>
    public int MaxRetries { get; init; }

    /// <summary>Gets the fixed delay between attempts. Defaults to <see cref="TimeSpan.Zero"/>.</summary>
    public TimeSpan RetryDelay { get; init; } = TimeSpan.Zero;

    /// <summary>Gets the HTTP status codes that trigger a retry. Defaults to <see cref="DefaultRetryStatusCodes"/>.</summary>
    public IReadOnlySet<int> RetryStatusCodes { get; init; } = DefaultRetryStatusCodes;
}

namespace Dynatrace.Api.Client.Internal.Http;

internal static class RetryAfter
{
    /// <summary>The wait used when a 429 response has no <c>Retry-After</c> header.</summary>
    internal static readonly TimeSpan DefaultTooManyRequestsDelay = TimeSpan.FromSeconds(5);

    /// <summary>Reads <c>Retry-After</c> as delta seconds or an HTTP date; never negative.</summary>
    internal static TimeSpan? Parse(HttpResponseMessage response, TimeProvider timeProvider)
    {
        var header = response.Headers.RetryAfter;
        var delay = header?.Delta ?? (header?.Date - timeProvider.GetUtcNow());
        return delay < TimeSpan.Zero ? TimeSpan.Zero : delay;
    }
}

using System.Diagnostics.CodeAnalysis;
using System.Net;

namespace Dynatrace.Api.Client.Internal.Http;

/// <summary>Creates the long-lived <see cref="HttpClient"/> a client owns when the caller does not supply one.</summary>
internal static class DynatraceHttpClient
{
    internal static readonly TimeSpan PooledConnectionLifetime = TimeSpan.FromMinutes(2);

    internal static SocketsHttpHandler CreateHandler(DynatraceClientOptions options) => new()
    {
        PooledConnectionLifetime = PooledConnectionLifetime,
        UseCookies = false,
        AllowAutoRedirect = options.FollowRedirects,
        AutomaticDecompression = DecompressionMethods.All,
        Proxy = options.Proxy,
        UseProxy = true,
    };

    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "The HttpClient owns and disposes the handler.")]
    internal static HttpClient Create(DynatraceClientOptions options)
        => new(CreateHandler(options), disposeHandler: true) { Timeout = Timeout.InfiniteTimeSpan };
}

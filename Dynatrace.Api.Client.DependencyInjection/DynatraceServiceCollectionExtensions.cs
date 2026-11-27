using System.Net;
using Dynatrace.Api.Client;
using Dynatrace.Api.Client.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Registers Dynatrace clients in a service collection. Each client is a singleton that borrows a named
/// <see cref="HttpClient"/> from <see cref="IHttpClientFactory"/>; the returned <see cref="IHttpClientBuilder"/>
/// configures that HTTP client (for example to add a <see cref="DelegatingHandler"/>).
/// </summary>
/// <remarks>
/// <para>
/// The primary handler is a <see cref="SocketsHttpHandler"/> with a two-minute pooled connection lifetime, so DNS
/// changes are picked up although the handler lives as long as the client
/// (<see cref="HttpClientBuilderExtensions.SetHandlerLifetime"/> is infinite). Proxy and redirect settings come from
/// <see cref="DynatraceClientOptions"/>.
/// </para>
/// <para>
/// When <see cref="DynatraceClientOptions.LoggerFactory"/> is not set, the container's <see cref="ILoggerFactory"/>
/// is used. Registrations use <c>TryAdd</c> semantics: the first registration of a client (or key) wins.
/// </para>
/// <para>
/// Resilience: the library already retries as configured in <see cref="DynatraceClientOptions.Retry"/>. When you add a
/// resilience handler (for example <c>.AddStandardResilienceHandler()</c>) to the returned builder, keep
/// <see cref="DynatraceRetryOptions.MaxRetries"/> at 0 so requests are not retried twice.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// services.AddDynatraceEnvironmentClient(
///         _ => new DynatraceClientOptions { Endpoint = new Uri("https://abc12345.live.dynatrace.com/") },
///         sp => new ApiTokenCredential(sp.GetRequiredService&lt;IConfiguration&gt;()["Dynatrace:Token"]!))
///     .AddHttpMessageHandler&lt;MyAuditHandler&gt;();
///
/// var client = provider.GetRequiredService&lt;DynatraceEnvironmentClient&gt;();
/// </code>
/// </example>
public static class DynatraceServiceCollectionExtensions
{
    /// <summary>Registers a <see cref="DynatraceEnvironmentClient"/> that uses an access token.</summary>
    /// <param name="services">The service collection.</param>
    /// <param name="options">Creates the client settings; <see cref="DynatraceClientOptions.Endpoint"/> is required.</param>
    /// <param name="credential">Creates the access token.</param>
    /// <returns>The builder of the named HTTP client the environment client uses.</returns>
    public static IHttpClientBuilder AddDynatraceEnvironmentClient(
        this IServiceCollection services, Func<IServiceProvider, DynatraceClientOptions> options, Func<IServiceProvider, ApiTokenCredential> credential)
    {
        ArgumentNullException.ThrowIfNull(credential);
        return AddClient(services, null, DynatraceHttpClientNames.Environment, options, ssoName: null,
            (sp, http, _, resolved) => new DynatraceEnvironmentClient(http, resolved, credential(sp)));
    }

    /// <summary>Registers a <see cref="DynatraceEnvironmentClient"/> that uses OAuth (Environment API v2 only).</summary>
    /// <param name="services">The service collection.</param>
    /// <param name="options">Creates the client settings; <see cref="DynatraceClientOptions.Endpoint"/> is required.</param>
    /// <param name="credentials">Creates the OAuth client credentials.</param>
    /// <returns>The builder of the named HTTP client for API requests; the SSO client is named by <see cref="DynatraceHttpClientNames.Sso"/>.</returns>
    public static IHttpClientBuilder AddDynatraceEnvironmentClient(
        this IServiceCollection services, Func<IServiceProvider, DynatraceClientOptions> options, Func<IServiceProvider, OAuthClientCredentials> credentials)
    {
        ArgumentNullException.ThrowIfNull(credentials);
        return AddClient(services, null, DynatraceHttpClientNames.Environment, options, DynatraceHttpClientNames.Sso(DynatraceHttpClientNames.Environment),
            (sp, http, sso, resolved) => new DynatraceEnvironmentClient(http, sso!, resolved, credentials(sp)));
    }

    /// <summary>Registers a keyed <see cref="DynatraceEnvironmentClient"/> that uses an access token (one per tenant).</summary>
    /// <param name="services">The service collection.</param>
    /// <param name="serviceKey">The service key; resolve with <c>GetRequiredKeyedService</c> or <c>[FromKeyedServices]</c>.</param>
    /// <param name="options">Creates the client settings; <see cref="DynatraceClientOptions.Endpoint"/> is required.</param>
    /// <param name="credential">Creates the access token.</param>
    /// <returns>The builder of the key's named HTTP client.</returns>
    public static IHttpClientBuilder AddDynatraceEnvironmentClient(
        this IServiceCollection services,
        object serviceKey,
        Func<IServiceProvider, DynatraceClientOptions> options,
        Func<IServiceProvider, ApiTokenCredential> credential)
    {
        ArgumentNullException.ThrowIfNull(serviceKey);
        ArgumentNullException.ThrowIfNull(credential);
        return AddClient(services, serviceKey, DynatraceHttpClientNames.ForKey(DynatraceHttpClientNames.Environment, serviceKey), options, ssoName: null,
            (sp, http, _, resolved) => new DynatraceEnvironmentClient(http, resolved, credential(sp)));
    }

    /// <summary>Registers a keyed <see cref="DynatraceEnvironmentClient"/> that uses OAuth (one per tenant).</summary>
    /// <param name="services">The service collection.</param>
    /// <param name="serviceKey">The service key.</param>
    /// <param name="options">Creates the client settings; <see cref="DynatraceClientOptions.Endpoint"/> is required.</param>
    /// <param name="credentials">Creates the OAuth client credentials.</param>
    /// <returns>The builder of the key's named HTTP client for API requests.</returns>
    public static IHttpClientBuilder AddDynatraceEnvironmentClient(
        this IServiceCollection services,
        object serviceKey,
        Func<IServiceProvider, DynatraceClientOptions> options,
        Func<IServiceProvider, OAuthClientCredentials> credentials)
    {
        ArgumentNullException.ThrowIfNull(serviceKey);
        ArgumentNullException.ThrowIfNull(credentials);
        var name = DynatraceHttpClientNames.ForKey(DynatraceHttpClientNames.Environment, serviceKey);
        return AddClient(services, serviceKey, name, options, DynatraceHttpClientNames.Sso(name),
            (sp, http, sso, resolved) => new DynatraceEnvironmentClient(http, sso!, resolved, credentials(sp)));
    }

    /// <summary>Registers a <see cref="DynatraceAccountClient"/>.</summary>
    /// <param name="services">The service collection.</param>
    /// <param name="credentials">Creates the OAuth client credentials.</param>
    /// <param name="options">Creates the client settings, or <see langword="null"/> for the defaults (<c>https://api.dynatrace.com/</c>).</param>
    /// <returns>The builder of the named HTTP client for API requests; the SSO client is named by <see cref="DynatraceHttpClientNames.Sso"/>.</returns>
    public static IHttpClientBuilder AddDynatraceAccountClient(
        this IServiceCollection services, Func<IServiceProvider, OAuthClientCredentials> credentials, Func<IServiceProvider, DynatraceClientOptions>? options = null)
    {
        ArgumentNullException.ThrowIfNull(credentials);
        return AddClient(services, null, DynatraceHttpClientNames.Account, options ?? (_ => new DynatraceClientOptions()), DynatraceHttpClientNames.Sso(DynatraceHttpClientNames.Account),
            (sp, http, sso, resolved) => new DynatraceAccountClient(http, sso!, credentials(sp), resolved));
    }

    /// <summary>Registers a <see cref="DynatracePlatformClient"/>.</summary>
    /// <param name="services">The service collection.</param>
    /// <param name="options">Creates the client settings; <see cref="DynatraceClientOptions.Endpoint"/> (the apps URL) is required.</param>
    /// <param name="credentials">Creates the OAuth client credentials.</param>
    /// <returns>The builder of the named HTTP client for API requests; the SSO client is named by <see cref="DynatraceHttpClientNames.Sso"/>.</returns>
    public static IHttpClientBuilder AddDynatracePlatformClient(
        this IServiceCollection services, Func<IServiceProvider, DynatraceClientOptions> options, Func<IServiceProvider, OAuthClientCredentials> credentials)
    {
        ArgumentNullException.ThrowIfNull(credentials);
        return AddClient(services, null, DynatraceHttpClientNames.Platform, options, DynatraceHttpClientNames.Sso(DynatraceHttpClientNames.Platform),
            (sp, http, sso, resolved) => new DynatracePlatformClient(http, sso!, resolved, credentials(sp)));
    }

    private static IHttpClientBuilder AddClient<TClient>(
        IServiceCollection services,
        object? serviceKey,
        string name,
        Func<IServiceProvider, DynatraceClientOptions> options,
        string? ssoName,
        Func<IServiceProvider, HttpClient, HttpClient?, DynatraceClientOptions, TClient> create)
        where TClient : class
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(options);

        // One options instance per registration and service provider, shared by the HTTP handlers and the client.
        services.TryAddKeyedSingleton(name, (sp, _) => new RegisteredOptions(WithLogging(options(sp), sp)));
        DynatraceClientOptions Resolve(IServiceProvider sp) => sp.GetRequiredKeyedService<RegisteredOptions>(name).Options;

        if (ssoName is not null)
        {
            ConfigureHttpClient(services.AddHttpClient(ssoName), Resolve);
        }

        var builder = ConfigureHttpClient(services.AddHttpClient(name), Resolve);
        Func<IServiceProvider, TClient> factory = sp =>
        {
            var httpClients = sp.GetRequiredService<IHttpClientFactory>();
            var resolved = Resolve(sp);
            return create(sp, httpClients.CreateClient(name), ssoName is null ? null : httpClients.CreateClient(ssoName), resolved);
        };

        if (serviceKey is null)
        {
            services.TryAddSingleton(factory);
        }
        else
        {
            services.TryAddKeyedSingleton<TClient>(serviceKey, (sp, _) => factory(sp));
        }

        return builder;
    }

    private static IHttpClientBuilder ConfigureHttpClient(IHttpClientBuilder builder, Func<IServiceProvider, DynatraceClientOptions> options)
        => builder
            .ConfigureHttpClient(client => client.Timeout = Timeout.InfiniteTimeSpan)
            .ConfigurePrimaryHttpMessageHandler(sp =>
            {
                var resolved = options(sp);
                return new SocketsHttpHandler
                {
                    PooledConnectionLifetime = TimeSpan.FromMinutes(2),
                    UseCookies = false,
                    AllowAutoRedirect = resolved.FollowRedirects,
                    AutomaticDecompression = DecompressionMethods.All,
                    Proxy = resolved.Proxy,
                    UseProxy = true,
                };
            })
            .SetHandlerLifetime(Timeout.InfiniteTimeSpan);

    /// <summary>Uses the container's logger factory when the options do not name one.</summary>
    private static DynatraceClientOptions WithLogging(DynatraceClientOptions options, IServiceProvider services)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (options.LoggerFactory is not null || services.GetService<ILoggerFactory>() is not { } loggerFactory)
        {
            return options;
        }

        return new DynatraceClientOptions
        {
            Endpoint = options.Endpoint,
            Timeout = options.Timeout,
            TokenTimeout = options.TokenTimeout,
            Retry = options.Retry,
            TooManyRequests = options.TooManyRequests,
            DefaultHeaders = options.DefaultHeaders,
            ManagedClusterSession = options.ManagedClusterSession,
            Proxy = options.Proxy,
            FollowRedirects = options.FollowRedirects,
            LoggerFactory = loggerFactory,
        };
    }

    /// <summary>The resolved options of one registration.</summary>
    private sealed record RegisteredOptions(DynatraceClientOptions Options);
}

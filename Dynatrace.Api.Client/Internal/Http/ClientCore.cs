using System.Diagnostics.CodeAnalysis;
using Dynatrace.Api.Client.Internal.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Dynatrace.Api.Client.Internal.Http;

/// <summary>Shared construction of the top-level clients.</summary>
internal static class ClientCore
{
    internal const string AccountManagementHost = "api.dynatrace.com";

    internal static ILogger CreateLogger(DynatraceClientOptions options)
        => (options.LoggerFactory ?? NullLoggerFactory.Instance).CreateLogger(Telemetry.Name);

    /// <summary>Validates options and resolves the endpoint; environment and platform clients require one.</summary>
    internal static Uri ResolveEndpoint(DynatraceClientOptions options, Uri? defaultEndpoint, bool rejectAccountManagementHost)
    {
        ArgumentNullException.ThrowIfNull(options);
        options.Validate(nameof(options));
        if (options.Endpoint is null && defaultEndpoint is null)
        {
            throw new ArgumentException("Set DynatraceClientOptions.Endpoint to the Dynatrace environment address.", nameof(options));
        }

        var endpoint = RequestUri.ValidateEndpoint(options.Endpoint ?? defaultEndpoint, nameof(options));
        if (rejectAccountManagementHost && endpoint.Host.Equals(AccountManagementHost, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Set the endpoint to the environment (or its ActiveGate), not to Account Management.", nameof(options));
        }

        return endpoint;
    }

    internal static IRequestAuthenticator CreateOAuth(
        HttpClient ssoClient, OAuthClientCredentials credentials, DynatraceClientOptions options, ILogger logger, ClientLifetime lifetime)
        => new OAuthTokenProvider(ssoClient, credentials, options.TokenTimeout, options.TimeProvider, logger, lifetime.Token);

    /// <summary>Creates library-owned HTTP clients, disposing them if construction fails.</summary>
    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "Ownership moves to the created client.")]
    internal static TClient CreateOwning<TClient>(
        DynatraceClientOptions options, int httpClientCount, Func<HttpClient[], TClient> create)
    {
        ArgumentNullException.ThrowIfNull(options);
        var clients = new HttpClient[httpClientCount];
        try
        {
            for (var index = 0; index < clients.Length; index++)
            {
                clients[index] = DynatraceHttpClient.Create(options);
            }

            return create(clients);
        }
        catch
        {
            foreach (var client in clients)
            {
                client?.Dispose();
            }

            throw;
        }
    }
}

using System.Globalization;

namespace Dynatrace.Api.Client.DependencyInjection;

/// <summary>
/// The names of the <see cref="HttpClient"/> instances the registrations in
/// <see cref="Microsoft.Extensions.DependencyInjection.DynatraceServiceCollectionExtensions"/> use, for configuring them
/// with <c>services.AddHttpClient(name)</c>.
/// </summary>
public static class DynatraceHttpClientNames
{
    /// <summary>The HTTP client of the (unkeyed) environment client.</summary>
    public const string Environment = "Dynatrace.Api.Client.Environment";

    /// <summary>The HTTP client of the account client.</summary>
    public const string Account = "Dynatrace.Api.Client.Account";

    /// <summary>The HTTP client of the platform client.</summary>
    public const string Platform = "Dynatrace.Api.Client.Platform";

    /// <summary>Gets the name of the Dynatrace SSO (token) HTTP client that belongs to <paramref name="clientName"/>.</summary>
    /// <param name="clientName">The API HTTP client name.</param>
    /// <returns>The SSO client name.</returns>
    public static string Sso(string clientName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(clientName);
        return $"{clientName}:Sso";
    }

    /// <summary>Gets the HTTP client name of a keyed registration.</summary>
    /// <param name="clientName">The base name, for example <see cref="Environment"/>.</param>
    /// <param name="serviceKey">The service key.</param>
    /// <returns>The name.</returns>
    public static string ForKey(string clientName, object serviceKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(clientName);
        ArgumentNullException.ThrowIfNull(serviceKey);
        return $"{clientName}[{Convert.ToString(serviceKey, CultureInfo.InvariantCulture)}]";
    }
}

using System.Reflection;
using Dynatrace.Api.Client.Environment.V2;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Coverage;

/// <summary>
/// Every deliberate design choice listed in <see cref="Differences"/> is asserted by at least one test tagged
/// <c>[Trait("Difference", "I-xx")]</c>; the API-shape choices without another natural test are asserted here.
/// </summary>
public sealed class DifferenceCoverageTests
{
    private const string DifferenceTrait = "Difference";

    /// <summary>The deliberate design choices and what they mean for callers.</summary>
    public static IReadOnlyDictionary<string, string> Differences { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["I-01"] = "One client per host; API families a credential cannot use throw InvalidOperationException.",
        ["I-02"] = "Sub-clients are grouped by API family (EnvironmentV2.Metrics, ConfigurationV1.ManagementZones).",
        ["I-03"] = "The account ID is bound once from the OAuth credentials.",
        ["I-04"] = "Models are plain data; operations live on sub-clients.",
        ["I-05"] = "Lists are lazy IAsyncEnumerable<T>; counts come from Get…PageAsync.",
        ["I-06"] = "Operations return Task or typed results, never transport types.",
        ["I-07"] = "Typed exceptions; the response body is a property, not part of the message.",
        ["I-08"] = "HTTPS only and TLS always validated.",
        ["I-09"] = "Content headers are sent only with content.",
        ["I-10"] = "A 429 wait re-sends the full content and reads HTTP-date Retry-After values.",
        ["I-11"] = "Request diagnostics go through ILogger without secrets.",
        ["I-12"] = "One IWebProxy for the owned handler.",
        ["I-13"] = "Null members are left out of request bodies.",
        ["I-14"] = "An optional Timeout covers retries and 429 waits.",
        ["I-15"] = "Each operation has one method; no aliases.",
        ["I-16"] = "Typed properties plus AdditionalProperties for undeclared fields.",
        ["I-17"] = "Instants are converted to UTC correctly.",
        ["I-18"] = "Validators return false only for HTTP error statuses; transport errors and cancellation propagate.",
    };

    private static Assembly Library => typeof(DynatraceEnvironmentClient).Assembly;

    [Fact]
    public void EveryDifferenceHasATaggedTestAndEveryTagIsKnown()
    {
        var tags = OperationCoverageTests.CollectTags(typeof(DifferenceCoverageTests).Assembly, DifferenceTrait);

        Assert.DoesNotContain(Differences.Keys, id => !tags.ContainsKey(id));
        Assert.DoesNotContain(tags.Keys, id => !Differences.ContainsKey(id));
    }

    [Fact]
    [Trait("Difference", "I-04")]
    public void ModelsDeclareNoAsyncOperations()
    {
        var offenders = Library.GetExportedTypes()
            .Where(type => typeof(DynatraceModel).IsAssignableFrom(type))
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(method => IsAsync(method.ReturnType))
            .Select(method => $"{method.DeclaringType!.Name}.{method.Name}")
            .ToList();

        Assert.Empty(offenders);
        Assert.Contains(Library.GetExportedTypes(), type => typeof(DynatraceModel).IsAssignableFrom(type) && type != typeof(DynatraceModel));
    }

    [Fact]
    [Trait("Difference", "I-06")]
    public void PublicApiExposesNoTransportTypes()
    {
        var offenders = Library.GetExportedTypes()
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Where(method => Mentions(method.ReturnType) || method.GetParameters().Any(parameter => Mentions(parameter.ParameterType)))
                .Select(method => $"{type.Name}.{method.Name}"))
            .ToList();

        Assert.Empty(offenders);

        static bool Mentions(Type type)
            => type == typeof(HttpResponseMessage) || type == typeof(HttpRequestMessage)
                || (type.IsGenericType && type.GetGenericArguments().Any(Mentions));
    }

    [Fact]
    [Trait("Difference", "I-15")]
    public void OperationsHaveOneMethodEach()
    {
        Assert.Equal(
            ["DeleteAsync", "GetAsync", "GetGlobalConfigurationAsync", "GetHostStatisticsAsync", "ListAsync", "UpdateAsync", "UpdateGlobalConfigurationAsync"],
            AsyncMethods(typeof(NetworkZonesClient)));
        Assert.Equal(
            ["CreateAsync", "DeleteAsync", "GetAsync", "GetPageAsync", "ListAsync", "UpdateAsync"],
            AsyncMethods(typeof(CredentialVaultClient)));
        Assert.DoesNotContain("GetInstanceConfigurationAsync", AsyncMethods(typeof(Dynatrace.Api.Client.Configuration.V1.ExtensionsClient)));
        Assert.Contains("GetInstanceAsync", AsyncMethods(typeof(Dynatrace.Api.Client.Configuration.V1.ExtensionsClient)));
    }

    private static string[] AsyncMethods(Type type)
        => [.. type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => method.Name.EndsWith("Async", StringComparison.Ordinal))
            .Select(method => method.Name)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)];

    private static bool IsAsync(Type type)
        => typeof(Task).IsAssignableFrom(type)
            || (type.IsGenericType && type.GetGenericTypeDefinition() is var definition
                && (definition == typeof(ValueTask<>) || definition == typeof(IAsyncEnumerable<>)))
            || type == typeof(ValueTask);
}

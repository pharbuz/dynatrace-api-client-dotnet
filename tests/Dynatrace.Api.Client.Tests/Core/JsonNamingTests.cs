using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Core;

/// <summary>
/// Naming gate (CORE-12): every source-generated context in the library uses the camelCase policy, and every
/// serialized property is either the camelCase of its CLR name or has an explicit <see cref="JsonPropertyNameAttribute"/>.
/// Contexts are discovered, so a new context is covered as soon as it exists.
/// </summary>
public sealed class JsonNamingTests
{
    private static readonly Assembly Library = typeof(DynatraceClientOptions).Assembly;

    public static TheoryData<string> ContextNames()
    {
        var data = new TheoryData<string>();
        foreach (var type in DiscoverContexts())
        {
            data.Add(type.FullName!);
        }

        return data;
    }

    [Fact]
    public void ContextsAreDiscovered() => Assert.True(DiscoverContexts().Count >= 2);

    [Theory]
    [MemberData(nameof(ContextNames))]
    public void ContextUsesCamelCaseAndExplicitOrPolicyNames(string contextName)
    {
        var contextType = Library.GetType(contextName, throwOnError: true)!;
        var context = (JsonSerializerContext)contextType.GetProperty("Default", BindingFlags.Public | BindingFlags.Static)!.GetValue(null)!;

        Assert.Same(JsonNamingPolicy.CamelCase, context.Options.PropertyNamingPolicy);
        var visited = new HashSet<Type>();
        foreach (var root in RootTypes(contextType))
        {
            Walk(context, root, visited);
        }
    }

    private static List<Type> DiscoverContexts()
        => [.. Library.GetTypes().Where(type => typeof(JsonSerializerContext).IsAssignableFrom(type) && !type.IsAbstract)];

    private static IEnumerable<Type> RootTypes(Type contextType)
        => contextType.GetCustomAttributesData()
            .Where(attribute => attribute.AttributeType == typeof(JsonSerializableAttribute))
            .Select(attribute => (Type)attribute.ConstructorArguments[0].Value!);

    private static void Walk(JsonSerializerContext context, Type type, HashSet<Type> visited)
    {
        if (!visited.Add(type) || context.GetTypeInfo(type) is not { } info)
        {
            return;
        }

        if (info.Kind == JsonTypeInfoKind.Enumerable && info.ElementType is { } element)
        {
            Walk(context, element, visited);
            return;
        }

        if (info.Kind != JsonTypeInfoKind.Object)
        {
            return;
        }

        // Public response models keep unknown fields; request types (named *Request) are exempt.
        if (type.IsPublic && !type.Name.EndsWith("Request", StringComparison.Ordinal) && type.Namespace?.StartsWith("Dynatrace.Api.Client", StringComparison.Ordinal) == true)
        {
            Assert.True(typeof(DynatraceModel).IsAssignableFrom(type), $"{type.FullName} must derive from DynatraceModel.");
        }

        foreach (var property in info.Properties)
        {
            if (property.IsExtensionData)
            {
                continue;
            }

            var explicitName = property.AttributeProvider?.GetCustomAttributes(typeof(JsonPropertyNameAttribute), inherit: true).Length > 0;
            if (!explicitName && property.AttributeProvider is MemberInfo member)
            {
                Assert.Equal(JsonNamingPolicy.CamelCase.ConvertName(member.Name), property.Name);
            }

            Walk(context, property.PropertyType, visited);
        }
    }
}

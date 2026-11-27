using System.Reflection;
using Xunit;

namespace Dynatrace.Api.Client.Tests;

public sealed class SmokeTests
{
    [Fact]
    public void LibraryAssemblyLoads()
    {
        var assembly = Assembly.Load("Dynatrace.Api.Client");

        Assert.Equal("Dynatrace.Api.Client", assembly.GetName().Name);
    }
}

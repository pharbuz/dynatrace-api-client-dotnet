using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Coverage;

/// <summary>Every recorded response deserializes as the .NET type of its operation.</summary>
public sealed class FixtureSweepTests
{
    public static TheoryData<string> Fixtures => [.. Fixture.RecordedFileNames()];

    [Theory]
    [MemberData(nameof(Fixtures))]
    public void FixtureDeserializesAsItsResponseType(string fileName)
    {
        Assert.True(FixtureMap.Entries.TryGetValue(fileName, out var deserialize), $"{fileName} has no entry in FixtureMap.");

        _ = deserialize(Fixture.ReadText(fileName));
    }

    [Fact]
    public void MapHasNoStaleEntries()
    {
        var files = Fixture.RecordedFileNames().ToHashSet(StringComparer.Ordinal);

        Assert.DoesNotContain(FixtureMap.Entries.Keys, name => !files.Contains(name));
        Assert.Equal(140, files.Count);
    }
}

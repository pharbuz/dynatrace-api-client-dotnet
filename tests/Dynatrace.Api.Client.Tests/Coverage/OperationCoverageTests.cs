using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Coverage;

/// <summary>
/// Every <see cref="OperationStatus.Done"/> row of <see cref="OperationMatrix"/> must be verified by at least one test
/// tagged <c>[Trait("Matrix", "T-…")]</c>, and every tagged ID must exist. A trait value may list several IDs separated
/// by commas and ranges such as <c>T-E2-46..75</c>; a trait on a test class applies to all its tests.
/// </summary>
public sealed partial class OperationCoverageTests
{
    internal const string MatrixTrait = "Matrix";

    [Fact]
    public void EveryDoneRowHasATaggedTestAndEveryTagIsKnown()
    {
        var result = Evaluate(OperationMatrix.Rows, CollectTags(typeof(OperationCoverageTests).Assembly));

        Assert.True(result.Untested.Count == 0, $"Rows without a [Trait(\"Matrix\", …)] test: {string.Join(", ", result.Untested)}");
        Assert.True(result.Unknown.Count == 0, $"Matrix tags not in OperationMatrix: {string.Join(", ", result.Unknown)}");
    }

    [Fact]
    public void MatrixIdsAreUniqueAndWellFormed()
    {
        Assert.Equal(OperationMatrix.Rows.Count, OperationMatrix.Rows.Select(row => row.Id).Distinct(StringComparer.Ordinal).Count());
        Assert.All(OperationMatrix.Rows, row => Assert.Matches(IdPattern(), row.Id));
        Assert.True(OperationMatrix.Rows.Count >= 300, "The matrix lost rows.");
    }

    [Fact]
    public void RemovingATagMakesTheGateFail()
    {
        var tags = CollectTags(typeof(OperationCoverageTests).Assembly);
        var onlyTest = tags.Where(tag => tag.Value.Count == 1).Select(tag => tag.Key).First();
        var baseline = Evaluate(OperationMatrix.Rows, tags).Untested;

        var result = Evaluate(OperationMatrix.Rows, tags.Where(tag => tag.Key != onlyTest).ToDictionary());

        Assert.Equal([onlyTest], result.Untested.Except(baseline));
    }

    [Fact]
    public void UnknownTagsMakeTheGateFail()
    {
        var tags = new Dictionary<string, IReadOnlyList<string>>(CollectTags(typeof(OperationCoverageTests).Assembly)) { ["T-E2-999"] = ["Fake"] };

        Assert.Equal(["T-E2-999"], Evaluate(OperationMatrix.Rows, tags).Unknown);
    }

    [Theory]
    [InlineData("T-E2-90", "T-E2-90")]
    [InlineData("T-C1-06..09", "T-C1-06,T-C1-07,T-C1-08,T-C1-09")]
    [InlineData("T-E2-98..101", "T-E2-98,T-E2-99,T-E2-100,T-E2-101")]
    [InlineData("T-PL-08, T-PL-10", "T-PL-08,T-PL-10")]
    public void TraitValuesExpandRanges(string value, string expected)
        => Assert.Equal(expected.Split(','), ExpandIds(value));

    /// <summary>Maps each tagged parity ID to the tests that carry it.</summary>
    internal static Dictionary<string, IReadOnlyList<string>> CollectTags(Assembly assembly, string traitName = MatrixTrait)
    {
        var tags = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var type in assembly.GetTypes())
        {
            var classIds = TraitIds(type, traitName).ToList();
            foreach (var method in type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.DeclaredOnly))
            {
                if (method.GetCustomAttribute<FactAttribute>() is null)
                {
                    continue;
                }

                foreach (var id in classIds.Concat(TraitIds(method, traitName)))
                {
                    if (!tags.TryGetValue(id, out var tests))
                    {
                        tags[id] = tests = [];
                    }

                    tests.Add($"{type.Name}.{method.Name}");
                }
            }
        }

        return tags.ToDictionary(pair => pair.Key, pair => (IReadOnlyList<string>)pair.Value, StringComparer.Ordinal);
    }

    internal static (IReadOnlyList<string> Untested, IReadOnlyList<string> Unknown) Evaluate(
        IReadOnlyList<OperationRow> rows, IReadOnlyDictionary<string, IReadOnlyList<string>> tags)
    {
        var known = rows.Select(row => row.Id).ToHashSet(StringComparer.Ordinal);
        var untested = rows.Where(row => row.Status == OperationStatus.Done && !tags.ContainsKey(row.Id)).Select(row => row.Id).ToList();
        var unknown = tags.Keys.Where(id => !known.Contains(id)).Order(StringComparer.Ordinal).ToList();
        return (untested, unknown);
    }

    /// <summary>Splits a trait value into IDs, expanding <c>T-X-nn..mm</c> ranges (keeping the zero padding).</summary>
    internal static IEnumerable<string> ExpandIds(string value)
    {
        foreach (var part in value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            var range = RangePattern().Match(part);
            if (!range.Success)
            {
                yield return part;
                continue;
            }

            var prefix = range.Groups["prefix"].Value;
            var first = range.Groups["first"].Value;
            var last = int.Parse(range.Groups["last"].Value, CultureInfo.InvariantCulture);
            for (var number = int.Parse(first, CultureInfo.InvariantCulture); number <= last; number++)
            {
                yield return prefix + number.ToString(CultureInfo.InvariantCulture).PadLeft(first.Length, '0');
            }
        }
    }

    private static IEnumerable<string> TraitIds(MemberInfo member, string traitName)
        => member.GetCustomAttributes<TraitAttribute>()
            .Where(trait => trait.Name == traitName)
            .SelectMany(trait => ExpandIds(trait.Value));

    [GeneratedRegex(@"^(?<prefix>T-[A-Z0-9]+-)(?<first>\d+)\.\.(?<last>\d+)$")]
    private static partial Regex RangePattern();

    [GeneratedRegex(@"^T-(INF|E1|C1|E2|AC|PL)-\d{2,3}$")]
    private static partial Regex IdPattern();
}

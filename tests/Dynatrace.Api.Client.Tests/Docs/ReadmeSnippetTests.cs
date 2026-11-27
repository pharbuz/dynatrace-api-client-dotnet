using System.Text.RegularExpressions;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Docs;

/// <summary>Every line of the README's C# blocks also appears in <see cref="ReadmeSnippets"/>, which must compile.</summary>
public sealed partial class ReadmeSnippetTests
{
    /// <summary>Lines that need packages the test project does not reference.</summary>
    private static readonly HashSet<string> NotCompiled = new(StringComparer.Ordinal) { ".AddStandardResilienceHandler()" };

    [Fact]
    public void ReadmeCodeBlocksAreCompiledSnippets()
    {
        var root = RepositoryRoot();
        var readme = File.ReadAllText(Path.Combine(root, "README.md"));
        var snippets = File.ReadAllLines(Path.Combine(root, "tests", "Dynatrace.Api.Client.Tests", "Docs", "ReadmeSnippets.cs"))
            .Select(Normalize)
            .ToHashSet(StringComparer.Ordinal);

        var blocks = CSharpBlock().Matches(readme).Select(match => match.Groups["code"].Value).ToList();
        var missing = blocks
            .SelectMany(block => block.Split('\n'))
            .Select(Normalize)
            .Where(line => line.Length > 0 && !NotCompiled.Contains(line) && !snippets.Contains(line))
            .ToList();

        Assert.True(blocks.Count >= 10, $"Only {blocks.Count} C# blocks were found in README.md.");
        Assert.True(missing.Count == 0, "README lines missing from ReadmeSnippets.cs:" + System.Environment.NewLine + string.Join(System.Environment.NewLine, missing));
    }

    /// <summary>Trims the line; a trailing <c>;</c> is optional so a README expression may end a snippet statement.</summary>
    private static string Normalize(string line) => line.Trim().TrimEnd(';').Trim();

    private static string RepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Dynatrace.Api.Client.slnx")))
            {
                return directory.FullName;
            }
        }

        throw new DirectoryNotFoundException("The repository root (Dynatrace.Api.Client.slnx) was not found.");
    }

    [GeneratedRegex(@"```csharp\r?\n(?<code>.*?)```", RegexOptions.Singleline)]
    private static partial Regex CSharpBlock();
}

using System.Net;
using System.Text;

namespace Dynatrace.Api.Client.Tests.Infrastructure;

/// <summary>Loads recorded responses from <c>Fixtures/Recorded</c> and builds canned responses.</summary>
public static class Fixture
{
    public static string MockDataDirectory { get; } =
        Path.Combine(AppContext.BaseDirectory, "Fixtures", "Recorded");

    /// <summary>Gets the names of all recorded response files, sorted ordinally.</summary>
    public static IReadOnlyList<string> RecordedFileNames()
        => [.. Directory.EnumerateFiles(MockDataDirectory, "*.json")
            .Select(path => Path.GetFileName(path))
            .Order(StringComparer.Ordinal)];

    public static string ReadText(string fileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        var path = Path.Combine(MockDataDirectory, fileName);
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Recorded response '{fileName}' does not exist.", path);
        }

        return File.ReadAllText(path, Encoding.UTF8);
    }

    /// <summary>Creates a response whose body is the fixture; an empty fixture yields an empty body.</summary>
    public static HttpResponseMessage Load(string fileName, HttpStatusCode statusCode = HttpStatusCode.OK)
        => Json(ReadText(fileName), statusCode);

    public static HttpResponseMessage Json(string json, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        var response = new HttpResponseMessage(statusCode);
        if (json.Length > 0)
        {
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        return response;
    }

    public static HttpResponseMessage Status(HttpStatusCode statusCode) => new(statusCode);
}

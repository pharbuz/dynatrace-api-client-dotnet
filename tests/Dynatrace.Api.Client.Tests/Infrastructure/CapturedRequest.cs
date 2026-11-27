using System.Text;

namespace Dynatrace.Api.Client.Tests.Infrastructure;

/// <summary>An HTTP request recorded by <see cref="RecordingHandler"/>, with its body buffered.</summary>
public sealed class CapturedRequest
{
    private CapturedRequest(
        HttpMethod method,
        Uri requestUri,
        IReadOnlyDictionary<string, IReadOnlyList<string>> headers,
        byte[]? body)
    {
        Method = method;
        RequestUri = requestUri;
        Headers = headers;
        Body = body;
        Query = QueryString.Parse(requestUri.Query);
    }

    public HttpMethod Method { get; }

    public Uri RequestUri { get; }

    /// <summary>Gets the escaped absolute path, e.g. <c>/api/v2/entities/HOST-1</c>.</summary>
    public string Path => RequestUri.AbsolutePath;

    /// <summary>Gets the decoded query parameters in wire order, repeated keys included.</summary>
    public IReadOnlyList<KeyValuePair<string, string>> Query { get; }

    /// <summary>Gets request and content headers, keyed case-insensitively.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Headers { get; }

    /// <summary>Gets the request body, or <see langword="null"/> when the request had no content.</summary>
    public byte[]? Body { get; }

    public string? BodyText => Body is null ? null : Encoding.UTF8.GetString(Body);

    public string? ContentType => Header("Content-Type");

    public string? Header(string name)
        => Headers.TryGetValue(name, out var values) ? string.Join(", ", values) : null;

    public IReadOnlyList<string> QueryValues(string name)
        => [.. Query.Where(pair => pair.Key == name).Select(pair => pair.Value)];

    internal static async Task<CapturedRequest> CaptureAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var headers = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in request.Headers)
        {
            headers[header.Key] = [.. header.Value];
        }

        byte[]? body = null;
        if (request.Content is not null)
        {
            foreach (var header in request.Content.Headers)
            {
                headers[header.Key] = [.. header.Value];
            }

            body = await request.Content.ReadAsByteArrayAsync(cancellationToken);
        }

        var uri = request.RequestUri ?? throw new InvalidOperationException("The request has no URI.");
        return new CapturedRequest(request.Method, uri, headers, body);
    }
}

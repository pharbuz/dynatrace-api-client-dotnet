using System.Net;

namespace Dynatrace.Api.Client;

/// <summary>
/// A streamed, non-JSON response such as an installer or an extension archive. Dispose it to release the connection.
/// </summary>
/// <remarks>
/// When the request carried <c>If-None-Match</c> and the server answered <c>304 Not Modified</c>,
/// <see cref="StatusCode"/> is <see cref="HttpStatusCode.NotModified"/> and <see cref="Content"/> is empty.
/// </remarks>
public sealed class DynatraceBinaryResponse : IDisposable
{
    private readonly HttpResponseMessage _response;

    private DynatraceBinaryResponse(HttpResponseMessage response, Stream content)
    {
        _response = response;
        Content = content;
        StatusCode = response.StatusCode;
        ContentType = response.Content.Headers.ContentType?.MediaType;
        ContentLength = response.Content.Headers.ContentLength;
        ETag = response.Headers.ETag?.ToString();
        var headers = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in response.Headers.Concat(response.Content.Headers))
        {
            headers[header.Key] = [.. header.Value];
        }

        Headers = headers;
    }

    /// <summary>Gets the HTTP status code (2xx, or 304 for a conditional request).</summary>
    public HttpStatusCode StatusCode { get; }

    /// <summary>Gets the response body stream. It is read from the network as you consume it.</summary>
    public Stream Content { get; }

    /// <summary>Gets the media type of the body, if any.</summary>
    public string? ContentType { get; }

    /// <summary>Gets the body length in bytes, when the server declared it.</summary>
    public long? ContentLength { get; }

    /// <summary>Gets the entity tag, for a later <c>If-None-Match</c> request.</summary>
    public string? ETag { get; }

    /// <summary>Gets the response and content headers, keyed case-insensitively.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Headers { get; }

    /// <summary>Releases the body stream and the underlying response.</summary>
    public void Dispose()
    {
        Content.Dispose();
        _response.Dispose();
    }

    internal static async Task<DynatraceBinaryResponse> CreateAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        return new DynatraceBinaryResponse(response, stream);
    }
}

using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Internal.Http;

/// <summary>
/// Request content factories. Each call to a factory creates fresh content, so a request can be sent again on retry,
/// 401 replay or 429 wait with an identical body.
/// </summary>
internal static class Contents
{
    internal const string OctetStream = "application/octet-stream";
    internal const string Zip = "application/zip";
    internal const string PlainTextUtf8 = "text/plain; charset=utf-8";
    internal const string JsonUtf8 = "application/json; charset=utf-8";

    internal static Func<HttpContent> Json<T>(JsonTypeInfo<T> typeInfo, T value)
    {
        ArgumentNullException.ThrowIfNull(typeInfo);
        ArgumentNullException.ThrowIfNull(value);
        return () => JsonContent.Create(value, typeInfo);
    }

    internal static Func<HttpContent> Json(JsonElement value)
        => Json(CoreJsonContext.Default.JsonElement, value.Clone());

    /// <summary>JSON from a <see cref="JsonElement"/> with an explicit media type, e.g. <c>application/json; charset=utf-8</c>.</summary>
    internal static Func<HttpContent> Json(JsonElement value, string mediaType)
        => Bytes(JsonSerializer.SerializeToUtf8Bytes(value, CoreJsonContext.Default.JsonElement), mediaType);

    internal static Func<HttpContent> Bytes(ReadOnlyMemory<byte> data, string mediaType)
    {
        var contentType = MediaTypeHeaderValue.Parse(mediaType);
        return () =>
        {
            var content = new ReadOnlyMemoryContent(data);
            content.Headers.ContentType = new MediaTypeHeaderValue(contentType.MediaType!) { CharSet = contentType.CharSet };
            return content;
        };
    }

    internal static Func<HttpContent> Text(string text, string mediaType = PlainTextUtf8)
        => Bytes(Encoding.UTF8.GetBytes(text), mediaType);

    /// <summary>
    /// Buffers a stream so the request can be re-sent. Reading starts at the stream's current position;
    /// the stream is not disposed.
    /// </summary>
    internal static async Task<ReadOnlyMemory<byte>> BufferAsync(Stream stream, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(stream);
        if (!stream.CanRead)
        {
            throw new ArgumentException("The stream must be readable.", nameof(stream));
        }

        using var buffer = new MemoryStream();
        await stream.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
        return buffer.ToArray();
    }

    /// <summary>Reads a whole file into memory.</summary>
    internal static async Task<ReadOnlyMemory<byte>> ReadFileAsync(string path, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return await File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false);
    }

    internal static Func<HttpContent> Multipart(IReadOnlyList<MultipartPart> parts)
    {
        ArgumentNullException.ThrowIfNull(parts);

        // One boundary per request, so every attempt sends identical bytes.
        var boundary = $"dynatrace-{Guid.NewGuid():N}";
        return () =>
        {
            var multipart = new MultipartFormDataContent(boundary);
            foreach (var part in parts)
            {
                var content = new ReadOnlyMemoryContent(part.Data);
                if (part.ContentType is not null)
                {
                    content.Headers.ContentType = MediaTypeHeaderValue.Parse(part.ContentType);
                }

                if (part.FileName is null)
                {
                    multipart.Add(content, part.Name);
                }
                else
                {
                    multipart.Add(content, part.Name, part.FileName);
                }
            }

            return multipart;
        };
    }
}

/// <summary>One part of a multipart form: a plain field (no file name, no content type) or a file.</summary>
internal sealed record MultipartPart(string Name, ReadOnlyMemory<byte> Data, string? FileName = null, string? ContentType = null)
{
    internal static MultipartPart Field(string name, string value) => new(name, Encoding.UTF8.GetBytes(value));

    internal static MultipartPart File(string name, string fileName, ReadOnlyMemory<byte> data, string contentType)
        => new(name, data, fileName, contentType);
}

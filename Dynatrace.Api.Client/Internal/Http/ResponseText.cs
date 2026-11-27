using System.Text;

namespace Dynatrace.Api.Client.Internal.Http;

internal static class ResponseText
{
    internal const int MaximumBytes = 64 * 1024;

    /// <summary>Reads at most 64 KiB of the body as UTF-8; returns <see langword="null"/> for an empty or unreadable body.</summary>
    internal static async Task<string?> ReadTruncatedAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            var buffer = new byte[MaximumBytes + 1];
            var length = 0;
            int read;
            while (length < buffer.Length &&
                (read = await stream.ReadAsync(buffer.AsMemory(length), cancellationToken).ConfigureAwait(false)) > 0)
            {
                length += read;
            }

            if (length == 0)
            {
                return null;
            }

            var truncated = length > MaximumBytes;
            var text = Encoding.UTF8.GetString(buffer, 0, Math.Min(length, MaximumBytes));
            return truncated ? text + "…[truncated]" : text;
        }
        catch (Exception exception) when (exception is IOException or HttpRequestException)
        {
            return null;
        }
    }
}

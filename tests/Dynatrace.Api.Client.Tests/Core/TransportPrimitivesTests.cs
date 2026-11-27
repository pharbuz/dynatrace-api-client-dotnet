using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Core;

public sealed class TransportPrimitivesTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(HttpStatusCode.OK, "")]
    [InlineData(HttpStatusCode.NoContent, "")]
    public async Task OptionalJsonIsNullForAnEmptyBody(HttpStatusCode status, string body)
    {
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Json(body, status));
        using var client = ClientFactory.Environment(handler);

        var result = await client.Transport.SendOptionalJsonAsync(TransportTestHelpers.Get(), TestJsonContext.Default.StringPage, Ct);

        Assert.Null(result);
    }

    [Fact]
    public async Task OptionalJsonIsReadWhenPresent()
    {
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Json("""{"values":["a"]}"""));
        using var client = ClientFactory.Environment(handler);

        var result = await client.Transport.SendOptionalJsonAsync(TransportTestHelpers.Get(), TestJsonContext.Default.StringPage, Ct);

        Assert.Equal(["a"], result!.Items);
    }

    [Fact]
    public async Task TextAndBytesAreReturnedVerbatim()
    {
        using var handler = new RecordingHandler()
            .Enqueue(() => new HttpResponseMessage { Content = new StringContent("1621240000000") })
            .Enqueue(() => new HttpResponseMessage { Content = new ByteArrayContent([1, 2, 3]) });
        using var client = ClientFactory.Environment(handler);

        Assert.Equal("1621240000000", await client.Transport.SendTextAsync(TransportTestHelpers.Get("api/v1/time"), Ct));
        Assert.Equal([1, 2, 3], await client.Transport.SendBytesAsync(TransportTestHelpers.Get(), Ct));
    }

    [Fact]
    public async Task BinaryResponseStreamsBodyAndExposesHeaders()
    {
        using var handler = new RecordingHandler().Enqueue(() =>
        {
            var response = new HttpResponseMessage { Content = new ByteArrayContent(Encoding.ASCII.GetBytes("installer")) };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            response.Headers.ETag = new EntityTagHeaderValue("\"v1\"");
            return response;
        });
        using var client = ClientFactory.Environment(handler);

        using var binary = await client.Transport.SendBinaryAsync(TransportTestHelpers.Get(), Ct);
        using var reader = new StreamReader(binary.Content);

        Assert.Equal(HttpStatusCode.OK, binary.StatusCode);
        Assert.Equal("application/octet-stream", binary.ContentType);
        Assert.Equal("\"v1\"", binary.ETag);
        Assert.Equal(9, binary.ContentLength);
        Assert.Equal("installer", await reader.ReadToEndAsync(Ct));
    }

    [Fact]
    public async Task NotModifiedIsSuccessOnlyForConditionalRequests()
    {
        using var handler = new RecordingHandler()
            .Enqueue(() => Fixture.Status(HttpStatusCode.NotModified))
            .Enqueue(() => Fixture.Status(HttpStatusCode.NotModified));
        using var client = ClientFactory.Environment(handler);
        var conditional = new DynatraceRequest(HttpMethod.Get, "api/v1/deployment/installer/agent/unix/default/latest", "Download")
        {
            Headers = [new("If-None-Match", "\"v1\"")],
            AllowNotModified = true,
        };

        using (var binary = await client.Transport.SendBinaryAsync(conditional, Ct))
        {
            Assert.Equal(HttpStatusCode.NotModified, binary.StatusCode);
            Assert.Equal(0, await binary.Content.ReadAsync(new byte[1], Ct));
        }

        Assert.Equal("\"v1\"", handler.Requests[0].Header("If-None-Match"));
        await Assert.ThrowsAsync<DynatraceApiException>(() => client.Transport.SendBinaryAsync(TransportTestHelpers.Get(), Ct));
    }

    [Fact]
    public async Task MultipartCarriesFilesAndPlainFields()
    {
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Status(HttpStatusCode.NoContent));
        using var client = ClientFactory.Environment(handler);
        var request = new DynatraceRequest(HttpMethod.Put, "api/v2/hub/extensions2/x/metadata", "Upload")
        {
            Content = Contents.Multipart(
            [
                MultipartPart.Field("description", "A description"),
                MultipartPart.File("logo", "logo.png", new byte[] { 137, 80 }, "image/png"),
            ]),
        };

        await client.Transport.SendAsync(request, Ct);

        var captured = handler.SingleRequest;
        Assert.StartsWith("multipart/form-data", captured.ContentType, StringComparison.Ordinal);
        var body = captured.BodyText!;
        Assert.Contains("name=description", body, StringComparison.Ordinal);
        Assert.Contains("A description", body, StringComparison.Ordinal);
        Assert.Contains("name=logo; filename=logo.png", body, StringComparison.Ordinal);
        Assert.Contains("Content-Type: image/png", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task StreamsAndFilesAreBufferedForRetries()
    {
        using var stream = new MemoryStream([1, 2, 3, 4]);
        stream.Position = 1;
        var path = Path.GetTempFileName();
        try
        {
            await File.WriteAllBytesAsync(path, [9, 8], Ct);

            Assert.Equal([2, 3, 4], (await Contents.BufferAsync(stream, Ct)).ToArray());
            Assert.Equal([9, 8], (await Contents.ReadFileAsync(path, Ct)).ToArray());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task HeaderPageReadsCursorAndTotalFromHeaders()
    {
        using var handler = new RecordingHandler().Enqueue(() =>
        {
            var response = Fixture.Json("""["a","b"]""");
            response.Headers.Add("next-page-key", "cursor-2");
            response.Headers.Add("total-count", "5");
            return response;
        });
        using var client = ClientFactory.Environment(handler);

        var page = await client.Transport.SendHeaderPageAsync(
            TransportTestHelpers.Get("api/v1/entity/infrastructure/hosts"), CoreJsonContext.Default.IReadOnlyListString, Ct);

        Assert.Equal(["a", "b"], page.Items);
        Assert.Equal("cursor-2", page.NextPageKey);
        Assert.Equal(5, page.TotalCount);
    }
}

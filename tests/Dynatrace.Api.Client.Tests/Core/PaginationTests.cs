using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Dynatrace.Api.Client.Internal.Serialization;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Core;

public sealed class PaginationTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static IAsyncEnumerable<string> ListAsync(DynatraceTransport transport, CancellationToken cancellationToken)
        => Pager.EnumerateAsync<StringPage, string>(
            (nextPageKey, token) => transport.SendJsonAsync(
                new DynatraceRequest(HttpMethod.Get, "api/config/v1/autoTags", "List")
                {
                    Query = Pager.Query(nextPageKey, () => new QueryBuilder().Add("pageSize", 200).Add("filter", "x")),
                    Headers = [new("dt-client-context", "paging")],
                },
                TestJsonContext.Default.StringPage,
                token),
            "List",
            cancellationToken);

    [Fact]
    [Trait("Matrix", "T-INF-14")]
    public async Task FollowUpRequestsCarryOnlyTheCursor()
    {
        using var handler = new RecordingHandler()
            .Enqueue(() => Fixture.Json("""{"values":["a","b"],"nextPageKey":"k2","totalCount":4}"""))
            .Enqueue(() => Fixture.Json("""{"values":["c"],"nextPageKey":"k3"}"""))
            .Enqueue(() => Fixture.Json("""{"values":["d"],"nextPageKey":""}"""));
        using var client = ClientFactory.Environment(handler);

        var items = await ListAsync(client.Transport, Ct).ToListAsync(Ct);

        Assert.Equal(["a", "b", "c", "d"], items);
        Assert.Equal([new("pageSize", "200"), new("filter", "x")], handler.Requests[0].Query);
        Assert.Equal([new KeyValuePair<string, string>("nextPageKey", "k2")], handler.Requests[1].Query);
        Assert.Equal([new KeyValuePair<string, string>("nextPageKey", "k3")], handler.Requests[2].Query);
        Assert.All(handler.Requests, request => Assert.Equal("paging", request.Header("dt-client-context")));
    }

    [Fact]
    public async Task MissingListPropertyIsAnEmptyPage()
    {
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Json("""{"totalCount":0}"""));
        using var client = ClientFactory.Environment(handler);

        Assert.Empty(await ListAsync(client.Transport, Ct).ToListAsync(Ct));
    }

    [Fact]
    public async Task RepeatedCursorIsAProtocolError()
    {
        using var handler = new RecordingHandler()
            .Enqueue(() => Fixture.Json("""{"values":["a"],"nextPageKey":"same"}"""))
            .Enqueue(() => Fixture.Json("""{"values":["b"],"nextPageKey":"same"}"""));
        using var client = ClientFactory.Environment(handler);

        await Assert.ThrowsAsync<DynatraceProtocolException>(async () => await ListAsync(client.Transport, Ct).ToListAsync(Ct));
    }

    [Fact]
    [Trait("Difference", "I-05")]
    public async Task EnumerationStopsBetweenPagesWhenCanceled()
    {
        using var handler = new RecordingHandler()
            .Enqueue(() => Fixture.Json("""{"values":["a"],"nextPageKey":"k2"}"""));
        using var client = ClientFactory.Environment(handler);
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Ct);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
        {
            await foreach (var _ in ListAsync(client.Transport, cancellation.Token))
            {
                await cancellation.CancelAsync();
            }
        });
        Assert.Single(handler.Requests);
    }

    [Fact]
    [Trait("Matrix", "T-INF-15")]
    public async Task HeaderPagesFollowTheHeaderCursor()
    {
        using var handler = new RecordingHandler()
            .Enqueue(() =>
            {
                var response = Fixture.Json("""["h1","h2"]""");
                response.Headers.Add("next-page-key", "page-2");
                return response;
            })
            .Enqueue(() => Fixture.Json("""["h3"]"""));
        using var client = ClientFactory.Environment(handler);

        var hosts = await Pager.EnumerateAsync<HeaderPage<string>, string>(
            (nextPageKey, token) => client.Transport.SendHeaderPageAsync(
                new DynatraceRequest(HttpMethod.Get, "api/v1/entity/infrastructure/hosts", "List")
                {
                    Query = Pager.Query(nextPageKey, () => new QueryBuilder().Add("relativeTime", "3days")),
                },
                CoreJsonContext.Default.IReadOnlyListString,
                token),
            "List",
            Ct).ToListAsync(Ct);

        Assert.Equal(["h1", "h2", "h3"], hosts);
        Assert.Equal([new KeyValuePair<string, string>("nextPageKey", "page-2")], handler.Requests[1].Query);
    }

    [Fact]
    public void QueryUsesFiltersOnlyForTheFirstPage()
    {
        Assert.Equal("a=1", Pager.Query(null, () => new QueryBuilder().Add("a", 1)).ToString());
        Assert.Equal("nextPageKey=k%2B1", Pager.Query("k+1", () => throw new InvalidOperationException()).ToString());
        Assert.Throws<ArgumentException>(() => Pager.Query(string.Empty, () => new QueryBuilder()));
    }
}

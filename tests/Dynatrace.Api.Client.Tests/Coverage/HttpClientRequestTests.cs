using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Environment.V2;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Serialization;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;

namespace Dynatrace.Api.Client.Tests.Coverage;

/// <summary>
/// How query parameters and bodies reach the wire: null values are dropped, merged queries keep order, and
/// POST/PUT operations send a JSON body next to their query.
/// </summary>
[Trait("Matrix", "T-INF-10")]
public sealed class HttpClientRequestTests
{
    private const string SettingsObjectId = "vu9U3hXa3q0AAAABACdidWlsdGluOmFub21hbHktZGV0ZWN0aW9uLm1ldHJpYy1ldmVudHMABnRlbmFudAAGdGVuYW50ACRiYmYzZWNhNy0zMmZmLTM2ZTEtOTFiOS05Y2QxZjE3OTc0YjC-71TeFdrerQ";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public void NullValuesAreDropped()
    {
        var query = new QueryBuilder()
            .Add("entitySelector", "type(\"HOST\")")
            .Add("from", "now-3d")
            .Add("to", (string?)null)
            .Add("sort", (string?)null)
            .Add("pageSize", 2);

        Assert.Equal(
            [new("entitySelector", "type(\"HOST\")"), new("from", "now-3d"), new("pageSize", "2")],
            QueryString.Parse(query.ToString()));
    }

    [Fact]
    public void MergeCombinesAndDropsNulls()
    {
        var merged = new QueryBuilder().Add("a", 1).Add("b", (int?)null).Add("c", 3)
            .Merge(new QueryBuilder().Add("c", 30).Add("d", (int?)null).Add("e", 5));

        Assert.Equal("a=1&c=30&e=5", merged.ToString());
    }

    /// <summary>No parameters means a URI without a query.</summary>
    [Theory]
    [InlineData(null, null, "")]
    [InlineData("a=1", null, "?a=1")]
    [InlineData(null, "a=1", "?a=1")]
    [InlineData("a=", "b=2", "?b=2")]
    public void MergeHandlesMissingValues(string? parameters, string? queryParameters, string expected)
    {
        var merged = Build(parameters);
        if (Build(queryParameters) is { } extra)
        {
            merged = (merged ?? new QueryBuilder()).Merge(extra);
        }

        var uri = RequestUri.Build(ClientFactory.EnvironmentEndpoint, "api/v2/path", merged);

        Assert.Equal(expected, uri.Query);
    }

    [Fact]
    public async Task MergeReplacesValuesInPlaceAndAppendsNewKeys()
    {
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Json("{}"));
        using var client = ClientFactory.Environment(handler);
        var parameters = new QueryBuilder().Add("tag", ["first", "second"]).Add("limit", 10);
        var queryParameters = new QueryBuilder().Add("limit", 20).Add("enabled", false).Add("skipped", (string?)null);

        await client.Transport.SendJsonAsync(
            new DynatraceRequest(HttpMethod.Get, "api/v2/path", "Test") { Query = parameters.Merge(queryParameters) },
            CoreJsonContext.Default.JsonElement,
            Ct);

        Assert.Equal(
            [new("tag", "first"), new("tag", "second"), new("limit", "20"), new("enabled", "false")],
            handler.SingleRequest.Query);
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("DELETE")]
    [InlineData("PATCH")]
    public async Task QueryParametersAreSentForRequestsWithoutBody(string method)
    {
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Json("""{"items": []}"""));
        using var client = ClientFactory.Environment(handler);
        var query = new QueryBuilder().Add("pageSize", 10).Merge(new QueryBuilder().Add("adminAccess", true).Add("skipped", (string?)null));

        await client.Transport.SendJsonAsync(
            new DynatraceRequest(new HttpMethod(method), "api/v2/path", "Test") { Query = query },
            CoreJsonContext.Default.JsonElement,
            Ct);

        var request = handler.SingleRequest;
        Assert.Equal(method, request.Method.Method);
        Assert.Equal([new("pageSize", "10"), new KeyValuePair<string, string>("adminAccess", "true")], request.Query);
        Assert.Null(request.ContentType);
        Assert.True(string.IsNullOrEmpty(request.BodyText));
    }

    [Theory]
    [InlineData("POST")]
    [InlineData("PUT")]
    public async Task PostAndPutSendParametersAsBody(string method)
    {
        using var handler = new RecordingHandler().Enqueue(() => Fixture.Json("""{"items": []}"""));
        using var client = ClientFactory.Environment(handler);

        await client.Transport.SendJsonAsync(
            OperationRequest.WithNode(new HttpMethod(method), "api/v2/path", "Test", new JsonObject { ["value"] = 1 }, new QueryBuilder().Add("validateOnly", true)),
            CoreJsonContext.Default.JsonElement,
            Ct);

        var request = handler.SingleRequest;
        Assert.Equal([new KeyValuePair<string, string>("validateOnly", "true")], request.Query);
        JsonAssert.Equivalent("""{"value": 1}""", request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-E2-83")]
    public async Task HubItemsSendFiltersAsQueryParameters()
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"items": []}""");

        await harness.V2.Hub.ListItemsAsync(new HubItemsQuery { ItemType = "TECHNOLOGY", Query = "Azul", PageSize = 20 }, Ct);

        Assert.Equal("/api/v2/hub/items", harness.Request.Path);
        Assert.Equal(
            [new("pageSize", "20"), new("itemType", "TECHNOLOGY"), new KeyValuePair<string, string>("query", "Azul")],
            harness.Request.Query);
    }

    [Fact]
    [Trait("Matrix", "T-E2-130, T-E2-132")]
    public async Task SettingsGetAndDeleteSendQueryParameters()
    {
        using var harness = new EnvironmentTestHarness()
            .RespondFixture($"GET_api_v2_settings_objects_{SettingsObjectId}.json")
            .Respond(System.Net.HttpStatusCode.NoContent);

        await harness.V2.Settings.GetObjectAsync("object-id", adminAccess: true, Ct);
        await harness.V2.Settings.DeleteObjectAsync("object-id", updateToken: "token", adminAccess: false, Ct);

        var requests = harness.Api.Requests;
        Assert.Equal(HttpMethod.Get, requests[0].Method);
        Assert.Equal([new KeyValuePair<string, string>("adminAccess", "true")], requests[0].Query);
        Assert.Equal(HttpMethod.Delete, requests[1].Method);
        Assert.Equal([new("updateToken", "token"), new KeyValuePair<string, string>("adminAccess", "false")], requests[1].Query);
    }

    [Fact]
    [Trait("Matrix", "T-E2-83")]
    public async Task HubItemsWithCursorSendOnlyTheCursor()
    {
        using var harness = new EnvironmentTestHarness().Respond("""{"items": []}""");

        await harness.V2.Hub.ListItemsAsync(new HubItemsQuery { ItemType = "TECHNOLOGY", PageSize = 100, NextPageKey = "page-2" }, Ct);

        Assert.Equal([new KeyValuePair<string, string>("nextPageKey", "page-2")], harness.Request.Query);
    }

    /// <summary>Parses <c>"a=1"</c> into a builder; an empty value means no value.</summary>
    private static QueryBuilder? Build(string? pairs)
    {
        if (pairs is null)
        {
            return null;
        }

        var builder = new QueryBuilder();
        foreach (var pair in pairs.Split('&'))
        {
            var (name, value) = (pair[..pair.IndexOf('=', StringComparison.Ordinal)], pair[(pair.IndexOf('=', StringComparison.Ordinal) + 1)..]);
            builder.Add(name, value.Length == 0 ? null : value);
        }

        return builder;
    }
}

using Dynatrace.Api.Client.Account.Subscriptions.V1;
using Dynatrace.Api.Client.Account.Subscriptions.V2;
using Dynatrace.Api.Client.Account.Subscriptions.V3;
using Xunit;
using static Dynatrace.Api.Client.Tests.Account.AccountTestHarness;

namespace Dynatrace.Api.Client.Tests.Account;

/// <summary>Subscription APIs v1, v2 and v3.</summary>
public sealed class AccountSubscriptionsTests
{
    [Fact]
    [Trait("Matrix", "T-AC-26")]
    public async Task CostAllocationGetReturnsResponse()
    {
        using var harness = new AccountTestHarness()
            .Respond("""{"environmentId": "environment-1", "field": "PRODUCT", "records": [{"value": 10}], "nextPageKey": null}""")
            .Respond("""{"records": []}""");
        var costAllocation = harness.Client.Subscriptions.V1.CostAllocation;

        var first = await costAllocation.GetAsync(
            "subscription-789",
            new CostAllocationQuery
            {
                Field = CostAllocationFieldValues.Product,
                EnvironmentId = "environment-1",
                FromDate = "2026-01-01",
                ToDate = "2026-02-01",
                PageSize = 5,
            },
            Ct);
        await costAllocation.GetAsync("subscription-789", new CostAllocationQuery { Field = "PRODUCT", PageKey = "next" }, Ct);

        var requests = harness.Api.Requests;
        Assert.Equal("/v1/subscriptions/subscription-789/cost-allocation", requests[0].Path);
        Assert.Equal(
            [new("field", "PRODUCT"), new("environment-id", "environment-1"), new("from", "2026-01-01"), new("to", "2026-02-01"), new("page-size", "5")],
            requests[0].Query);
        Assert.Equal([new KeyValuePair<string, string>("page-key", "next")], requests[1].Query);
        Assert.Equal("PRODUCT", first.Field);
        Assert.Equal(10, first.Records[0].GetProperty("value").GetInt32());
        Assert.Null(first.NextPageKey);
    }

    [Fact]
    [Trait("Matrix", "T-AC-27")]
    public async Task RateCardsListReturnsModels()
    {
        using var harness = new AccountTestHarness().Respond("""
            [{"quoteNumber": "quote-1", "startTime": "2026-01-01T00:00:00Z", "endTime": "2026-12-31T23:59:59Z", "currencyCode": "USD",
              "capabilities": [{"key": "metric", "name": "Metrics", "quotedPrice": "1.0", "quotedUnitOfMeasure": "1", "price": "1.0"}]}]
            """);

        var rateCards = await harness.Client.Subscriptions.V1.RateCards.ListAsync(Ct);

        Assert.Equal($"/sub/v1/accounts/{AccountId}/rate-cards", harness.Request.Path);
        Assert.Equal("Metrics", Assert.Single(rateCards).Capabilities[0].Name);
    }

    [Fact]
    [Trait("Matrix", "T-AC-28")]
    public async Task SubscriptionsReturnExpectedModels()
    {
        using var harness = new AccountTestHarness()
            .Respond("""{"data": [{"uuid": "subscription-789", "type": "STANDARD", "name": "Sub 1", "status": "ACTIVE", "startTime": "2026-01-01", "endTime": "2026-12-31"}]}""")
            .Respond("""
                {"uuid": "subscription-789", "type": "STANDARD", "name": "Sub 1", "status": "ACTIVE", "startTime": "2026-01-01", "endTime": "2026-12-31",
                 "account": {"uuid": "account-123"}, "budget": {"total": 100.0, "used": 25.0, "currencyCode": "USD"},
                 "currentPeriod": {"startTime": "2026-04-01", "endTime": "2026-04-30", "daysRemaining": 29},
                 "periods": [{"startTime": "2026-01-01", "endTime": "2026-03-31"}], "capabilities": [{"key": "metric", "name": "Metrics"}]}
                """)
            .Respond("""
                {"forecastMedian": 42.0, "forecastLower": 40.0, "forecastUpper": 45.0, "budget": 100.0, "forecastBudgetPct": 42.0,
                 "forecastBudgetDate": "2026-05-01", "forecastCreatedAt": "2026-04-02T00:00:00Z"}
                """);
        var v2 = harness.Client.Subscriptions.V2;
        var path = $"/sub/v2/accounts/{AccountId}/subscriptions";

        var subscriptions = await v2.ListAsync(Ct);
        var subscription = await v2.GetAsync("subscription-789", Ct);
        var forecast = await v2.GetForecastAsync(Ct);

        Assert.Equal([path, $"{path}/subscription-789", $"{path}/forecast"], harness.Api.Requests.Select(request => request.Path));
        Assert.Equal("subscription-789", Assert.Single(subscriptions).Uuid);
        Assert.Equal("subscription-789", subscription.Uuid);
        Assert.Equal("account-123", subscription.Account!.Uuid);
        Assert.Equal(25.0, subscription.Budget!.Used);
        Assert.Equal(29, subscription.CurrentPeriod!.DaysRemaining);
        Assert.Equal("Metrics", subscription.Capabilities[0].Name);
        Assert.Equal(100.0, forecast.Budget);
    }

    [Fact]
    [Trait("Matrix", "T-AC-28")]
    public async Task SubscriptionWithoutUuidIsAProtocolError()
    {
        using var harness = new AccountTestHarness().Respond("""{"name": "no uuid"}""");

        await Assert.ThrowsAsync<DynatraceProtocolException>(() => harness.Client.Subscriptions.V2.GetAsync("s", Ct));
    }

    [Fact]
    [Trait("Matrix", "T-AC-29")]
    [Trait("Matrix", "T-AC-31")]
    public async Task UsageCostAndEventsSendTheFilters()
    {
        using var harness = new AccountTestHarness()
            .Respond("""{"data": [{"capabilityKey": "metric", "value": 1.5, "unitMeasure": "GiB"}], "lastModifiedTime": "t"}""")
            .Respond("""{"data": [{"value": 3.0, "currencyCode": "USD", "lastBookingDate": "d"}]}""")
            .Respond("""[{"environmentUuid": "e", "eventType": "cost", "message": "m"}]""");
        var v2 = harness.Client.Subscriptions.V2;
        var path = $"/sub/v2/accounts/{AccountId}/subscriptions";

        var usage = await v2.GetUsageAsync("sub-1", ["e1", "e2"], ["metric"], ["c1"], Ct);
        var cost = await v2.GetCostAsync("sub-1", cancellationToken: Ct);
        var events = await v2.ListEventsAsync("2026-04-01", new DateTimeOffset(2026, 4, 2, 0, 0, 0, TimeSpan.Zero), SubscriptionEventTypeValues.Cost, Ct);

        var requests = harness.Api.Requests;
        Assert.Equal([$"{path}/sub-1/usage", $"{path}/sub-1/cost", $"{path}/events"], requests.Select(request => request.Path));
        Assert.Equal([new("environmentIds", "e1,e2"), new("capabilityKeys", "metric"), new("clusterIds", "c1")], requests[0].Query);
        Assert.Empty(requests[1].Query);
        Assert.Equal([new("startTime", "2026-04-01"), new("endTime", "2026-04-02T00:00:00.000"), new("eventType", "cost")], requests[2].Query);
        Assert.Equal(1.5, usage.Data[0].Value);
        Assert.Equal("d", cost.Data[0].LastBookingDate);
        Assert.Equal("cost", Assert.Single(events).EventType);
    }

    [Fact]
    [Trait("Matrix", "T-AC-30")]
    public async Task EnvironmentUsageAndCostV2()
    {
        using var harness = new AccountTestHarness()
            .Respond("""
                {"data": [{"environmentId": "environment-1", "usage": [{"capabilityKey": "metric", "capabilityName": "Metrics", "startTime": "2026-04-01",
                  "endTime": "2026-04-02", "value": 1.5, "unitMeasure": "GiB"}]}], "lastModifiedTime": "2026-04-02T00:00:00Z"}
                """)
            .Respond("""
                {"data": [{"environmentId": "environment-1", "cost": [{"capabilityKey": "metric", "capabilityName": "Metrics", "startTime": "2026-04-01",
                  "endTime": "2026-04-02", "value": 3.14, "currencyCode": "USD"}]}], "lastModifiedTime": "2026-04-02T00:00:00Z"}
                """);
        var v2 = harness.Client.Subscriptions.V2;

        var usage = await v2.GetEnvironmentUsageAsync("subscription-789", "2026-04-01", "2026-04-02", ["environment-1", "environment-2"], ["metric", "log"], Ct);
        var cost = await v2.GetEnvironmentCostAsync("subscription-789", "2026-04-01", "2026-04-02", ["environment-1", "environment-2"], ["metric", "log"], Ct);

        var path = $"/sub/v2/accounts/{AccountId}/subscriptions/subscription-789/environments";
        List<KeyValuePair<string, string>> expected =
            [new("startTime", "2026-04-01"), new("endTime", "2026-04-02"), new("environmentIds", "environment-1,environment-2"), new("capabilityKeys", "metric,log")];
        Assert.Equal($"{path}/usage", harness.Api.Requests[0].Path);
        Assert.Equal($"{path}/cost", harness.Api.Requests[1].Path);
        Assert.All(harness.Api.Requests, request => Assert.Equal(expected, request.Query));
        Assert.Equal("environment-1", usage.Data[0].EnvironmentId);
        Assert.Equal("metric", usage.Data[0].Usage[0].CapabilityKey);
        Assert.Equal(1.5, usage.Data[0].Usage[0].Value);
        Assert.Equal("2026-04-02T00:00:00Z", usage.LastModifiedTime);
        Assert.Equal("USD", cost.Data[0].Cost[0].CurrencyCode);
        Assert.Equal("Metrics", cost.Data[0].Cost[0].CapabilityName);
    }

    [Fact]
    [Trait("Matrix", "T-AC-32")]
    public async Task EnvironmentCostAndUsageV3()
    {
        using var harness = new AccountTestHarness()
            .Respond("""
                {"data": [{"clusterId": "cluster-1", "environmentId": "environment-1", "cost": [{"startTime": "2026-04-01", "endTime": "2026-04-02",
                  "value": 3.14, "currencyCode": "USD", "capabilityKey": "metric", "capabilityName": "Metrics", "bookingDate": "2026-04-02"}]}],
                 "lastModifiedTime": "2026-04-02T00:00:00Z", "nextPageKey": null}
                """)
            .Respond("""
                {"data": [{"clusterId": "cluster-1", "environmentId": "environment-1", "usage": [{"startTime": "2026-04-01", "endTime": "2026-04-02",
                  "value": 1.0, "unitMeasure": "h", "capabilityKey": "metric", "capabilityName": "Metrics"}]}],
                 "lastModifiedTime": "2026-04-02T00:00:00Z", "nextPageKey": "k"}
                """);
        var v3 = harness.Client.Subscriptions.V3;

        var cost = await v3.GetEnvironmentCostAsync("subscription-789", new EnvironmentSubscriptionQuery { StartTime = "2026-04-01", EndTime = "2026-04-02" }, Ct);
        var usage = await v3.GetEnvironmentUsageAsync(
            "subscription-789",
            new EnvironmentSubscriptionQuery
            {
                StartTime = "2026-04-01",
                EndTime = "2026-04-02",
                EnvironmentIds = ["e1", "e2"],
                CapabilityKeys = ["metric"],
                ClusterIds = ["c1"],
                PageKey = "p",
                PageSize = 50,
            },
            Ct);

        var requests = harness.Api.Requests;
        var path = $"/sub/v3/accounts/{AccountId}/subscriptions/subscription-789/environments";
        Assert.Equal($"{path}/cost", requests[0].Path);
        Assert.Equal([new("startTime", "2026-04-01"), new("endTime", "2026-04-02")], requests[0].Query);
        Assert.Equal($"{path}/usage", requests[1].Path);
        Assert.Equal(
            [
                new("startTime", "2026-04-01"), new("endTime", "2026-04-02"), new("environmentIds", "e1"), new("environmentIds", "e2"),
                new("capabilityKeys", "metric"), new("clusterIds", "c1"), new("page-key", "p"), new("page-size", "50"),
            ],
            requests[1].Query);
        Assert.Equal("environment-1", cost.Data[0].EnvironmentId);
        Assert.Equal("2026-04-02", cost.Data[0].Cost[0].BookingDate);
        Assert.Equal("environment-1", usage.Data[0].EnvironmentId);
        Assert.Equal("k", usage.NextPageKey);
    }
}

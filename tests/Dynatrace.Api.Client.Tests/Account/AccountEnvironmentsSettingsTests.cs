using Dynatrace.Api.Client.Account.Settings;
using Xunit;
using static Dynatrace.Api.Client.Tests.Account.AccountTestHarness;

namespace Dynatrace.Api.Client.Tests.Account;

/// <summary>Account environments (v1 and v2) and account settings.</summary>
public sealed class AccountEnvironmentsSettingsTests
{
    [Fact]
    [Trait("Matrix", "T-AC-05")]
    [Trait("Matrix", "T-AC-06")]
    public async Task EnvironmentsV1ReturnExpectedModels()
    {
        using var harness = new AccountTestHarness()
            .Respond("""{"tenantResources": [{"name": "tenant-1", "id": "tenant-id-1"}], "managementZoneResources": [{"parent": "root", "name": "mz-1", "id": "mz-id-1"}]}""")
            .Respond("""{"enabled": true, "allowWebhookOverride": false, "allowlist": [{"name": "office", "ipRange": "10.0.0.0/24"}], "etag": "x"}""")
            .Respond("""{"ok": true}""");
        var v1 = harness.Client.Environments.V1;

        var environments = await v1.ListAsync(Ct);
        var allowlist = await v1.GetIpAllowlistAsync("environment-456", Ct);
        await v1.SetIpAllowlistAsync("environment-456", allowlist, Ct);

        var requests = harness.Api.Requests;
        Assert.Equal($"/env/v1/accounts/{AccountId}/environments", requests[0].Path);
        Assert.Equal($"/env/v1/accounts/{AccountId}/environments/environment-456/ip-allowlist", requests[1].Path);
        Assert.Equal(HttpMethod.Put, requests[2].Method);
        Assert.Equal(requests[1].Path, requests[2].Path);
        Assert.Equal(
            """{"enabled":true,"allowWebhookOverride":false,"allowlist":[{"name":"office","ipRange":"10.0.0.0/24"}]}""",
            requests[2].BodyText);
        Assert.Equal("tenant-1", environments.TenantResources[0].Name);
        Assert.Equal("mz-1", environments.ManagementZoneResources[0].Name);
        Assert.Equal("10.0.0.0/24", allowlist.Allowlist[0].IpRange);
    }

    [Fact]
    [Trait("Matrix", "T-AC-07")]
    public async Task EnvironmentsV2ReturnExpectedModels()
    {
        using var harness = new AccountTestHarness()
            .Respond("""{"data": [{"id": "env-1", "name": "Environment 1", "active": true, "url": "https://example"}]}""")
            .Respond("""{"data": [{"clusterId": "cluster-1"}]}""");

        var environments = await harness.Client.Environments.V2.ListEnvironmentsAsync(Ct);
        var clusters = await harness.Client.Environments.V2.ListClustersAsync(Ct);

        Assert.Equal(
            [$"/env/v2/accounts/{AccountId}/environments", $"/env/v2/accounts/{AccountId}/clusters"],
            harness.Api.Requests.Select(request => request.Path));
        Assert.Equal("env-1", environments.Data[0].Id);
        Assert.True(environments.Data[0].Active);
        Assert.Equal("cluster-1", clusters.Data[0].ClusterId);
    }

    [Fact]
    [Trait("Matrix", "T-AC-08")]
    [Trait("Matrix", "T-AC-09")]
    [Trait("Matrix", "T-AC-10")]
    public async Task CostCentersAndProducts()
    {
        using var harness = new AccountTestHarness()
            .Respond("""{"records": [{"key": "costcenter-1"}, {"key": "costcenter-2"}], "hasNextPage": false}""")
            .Respond(System.Net.HttpStatusCode.OK)
            .Respond(System.Net.HttpStatusCode.OK)
            .Respond(System.Net.HttpStatusCode.OK)
            .Respond("""{"records": [{"key": "product-1"}], "hasNextPage": true}""")
            .Respond(System.Net.HttpStatusCode.OK)
            .Respond(System.Net.HttpStatusCode.OK)
            .Respond(System.Net.HttpStatusCode.OK);
        var settings = harness.Client.Settings;

        var costCenters = await settings.ListCostCentersAsync(page: 2, pageSize: 50, cancellationToken: Ct);
        await settings.AddCostCentersAsync(["costcenter-3"], Ct);
        await settings.ReplaceCostCentersAsync(new FieldValuesRequest(["costcenter-4"]), Ct);
        await settings.DeleteCostCenterAsync("costcenter-1", Ct);
        var products = await settings.ListProductsAsync(cancellationToken: Ct);
        await settings.AddProductsAsync(new FieldValuesRequest(["product-2"]), Ct);
        await settings.ReplaceProductsAsync(["product-3"], Ct);
        await settings.DeleteProductAsync("product-1", Ct);

        var requests = harness.Api.Requests;
        var basePath = $"/v1/accounts/{AccountId}/settings";
        Assert.Equal(
            [
                ("GET", $"{basePath}/costcenters"), ("POST", $"{basePath}/costcenters"), ("PUT", $"{basePath}/costcenters"),
                ("DELETE", $"{basePath}/costcenters/costcenter-1"), ("GET", $"{basePath}/products"), ("POST", $"{basePath}/products"),
                ("PUT", $"{basePath}/products"), ("DELETE", $"{basePath}/products/product-1"),
            ],
            requests.Select(request => (request.Method.Method, request.Path)));
        Assert.Equal([new("page", "2"), new("page-size", "50")], requests[0].Query);
        Assert.Equal("""{"values":[{"key":"costcenter-3"}]}""", requests[1].BodyText);
        Assert.Equal("""{"values":[{"key":"costcenter-4"}]}""", requests[2].BodyText);
        Assert.Empty(requests[4].Query);
        Assert.Equal("""{"values":[{"key":"product-2"}]}""", requests[5].BodyText);
        Assert.Equal("""{"values":[{"key":"product-3"}]}""", requests[6].BodyText);
        Assert.Equal(["costcenter-1", "costcenter-2"], costCenters.Records.Select(record => record.Key));
        Assert.False(costCenters.HasNextPage);
        Assert.Equal("product-1", products.Records[0].Key);
        Assert.True(products.HasNextPage);
    }
}

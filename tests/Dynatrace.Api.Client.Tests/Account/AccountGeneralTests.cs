using Dynatrace.Api.Client.Account.Audits;
using Dynatrace.Api.Client.Account.Notifications;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Account.AccountTestHarness;

namespace Dynatrace.Api.Client.Tests.Account;

/// <summary>Account audits, notifications, limits and reference data.</summary>
public sealed class AccountGeneralTests
{
    [Fact]
    public void ServicesAreExposed()
    {
        using var harness = new AccountTestHarness();
        var client = harness.Client;

        Assert.NotNull(client.Audits);
        Assert.NotNull(client.Notifications);
        Assert.NotNull(client.ReferenceData);
        Assert.NotNull(client.Environments.V1);
        Assert.NotNull(client.Environments.V2);
        Assert.NotNull(client.Settings);
        Assert.NotNull(client.Iam.Users);
        Assert.NotNull(client.Iam.Groups);
        Assert.NotNull(client.Iam.Policies);
        Assert.NotNull(client.Iam.ServiceUsers);
        Assert.NotNull(client.Iam.PlatformTokens);
        Assert.NotNull(client.Iam.Limits);
        Assert.NotNull(client.Subscriptions.V1.CostAllocation);
        Assert.NotNull(client.Subscriptions.V1.RateCards);
        Assert.NotNull(client.Subscriptions.V2);
        Assert.NotNull(client.Subscriptions.V3);
    }

    [Fact]
    [Trait("Matrix", "T-AC-01")]
    public async Task AuditsListReturnsModels()
    {
        using var harness = new AccountTestHarness().Respond("""
            {
              "audits": [{
                "eventId": "af1f98c9-c611-4056-841b-d039b1af3f98", "timestamp": "2026-01-01T10:00:00Z", "user": "user@example.com",
                "resource": "POLICY", "resourceName": "Standard User", "eventProvider": "Identity & Account Management",
                "eventType": "CREATE", "accountUuid": "account-123", "authenticationClientId": "client-1",
                "authenticationGrantType": "AUTHORIZATION_CODE", "authenticationToken": "token-1", "authenticationType": "OAUTH2",
                "details": {"json_before": "{\"enabled\": false}", "json_after": "{\"enabled\": true}"},
                "eventOutcome": "SUCCESS", "eventReason": "Created from UI", "eventVersion": "1.0.0", "originAddress": "0.0.0.0",
                "originSession": "session-1", "originType": "REST", "originXForwardedFor": "192.168.1.1", "resourceId": "resource-1",
                "environmentUuid": "environment-1", "userOrganization": "CUSTOMER", "newField": 1
              }],
              "warnings": [{"message": "Your result has been limited to 1."}]
            }
            """);

        var audits = await harness.Client.Audits.ListAsync(
            new AccountAuditQuery
            {
                StartTime = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                EndTime = new DateTimeOffset(2026, 1, 31, 23, 59, 0, TimeSpan.Zero),
                AddFields = ["details", "eventOutcome"],
                Filter = "eventType = 'CREATE'",
                Limit = 25,
                ScanLimitGigabyte = 10,
                ResultSizeLimitMegabyte = 5,
            },
            Ct);

        var request = harness.Request;
        Assert.Equal(HttpMethod.Get, request.Method);
        Assert.Equal($"/audit/v1/accounts/{AccountId}", request.Path);
        Assert.Equal(
            [
                new("startTime", "2026-01-01T00:00:00.000"), new("endTime", "2026-01-31T23:59:00.000"),
                new("filter", "eventType = 'CREATE'"), new("limit", "25"), new("scanLimitGigabyte", "10"),
                new("resultSizeLimitMegabyte", "5"), new("addFields", "details,eventOutcome"),
            ],
            request.Query);
        Assert.Equal("Bearer account-token", request.Header("Authorization"));
        var audit = Assert.Single(audits.Audits);
        Assert.Equal("Standard User", audit.ResourceName);
        Assert.Equal("{\"enabled\": true}", audit.Details!["json_after"].GetString());
        Assert.Equal("CUSTOMER", audit.UserOrganization);
        Assert.True(audit.AdditionalProperties!.ContainsKey("newField"));
        Assert.Equal("Your result has been limited to 1.", Assert.Single(audits.Warnings).Message);
    }

    [Fact]
    [Trait("Matrix", "T-AC-01")]
    public async Task AuditsWithoutFiltersSendNoQuery()
    {
        using var harness = new AccountTestHarness().Respond("""{}""");

        var audits = await harness.Client.Audits.ListAsync(cancellationToken: Ct);

        Assert.Empty(harness.Request.Query);
        Assert.Empty(audits.Audits);
        Assert.Empty(audits.Warnings);
    }

    [Fact]
    [Trait("Matrix", "T-AC-02")]
    public async Task NotificationsListReturnsModels()
    {
        using var harness = new AccountTestHarness().Respond("""
            {
              "records": [
                {"key": "budget-key-example", "accountUuid": "account-123", "message": "Message for budget 0 0", "severity": "WARN",
                 "type": "budget", "details": {"environments": ["env-uuid"], "capabilities": ["cap1"], "allEnvironments": false, "allCapabilities": true},
                 "date": "2025-12-14T10:02:09.297Z"},
                {"key": "byok-key-example", "accountUuid": "account-123", "message": "BYOK event message", "severity": "WARN",
                 "type": "byok-revoked", "details": {"environmentUuid": "env-uuid", "keyName": "key-name"}, "date": "2025-12-14T10:02:09.297Z"}
              ],
              "totalRecordCount": 2,
              "hasNextPage": false
            }
            """);

        var notifications = await harness.Client.Notifications.ListAsync(
            new NotificationQuery
            {
                StartDateTime = new DateTimeOffset(2025, 12, 1, 10, 0, 0, TimeSpan.Zero),
                EndDateTime = new DateTimeOffset(2025, 12, 31, 23, 59, 0, TimeSpan.Zero),
                Types = [NotificationTypeValues.Budget, NotificationTypeValues.ByokRevoked],
                Severities = [NotificationSeverityValues.Warn, NotificationSeverityValues.Info],
                Capabilities = ["LOG_MANAGEMENT_ANALYZE"],
                Environments = ["abc12345"],
                Page = 1,
                PageSize = 20,
                Sorts = [NotificationSortFieldValues.DateDescending],
            },
            Ct);

        var request = harness.Request;
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal($"/v1/accounts/{AccountId}/notifications", request.Path);
        JsonAssert.Equivalent(
            """
            {"startDateTime": "2025-12-01T10:00:00.000", "endDateTime": "2025-12-31T23:59:00.000", "types": ["BUDGET", "BYOK_REVOKED"],
             "severities": ["WARN", "INFO"], "capabilities": ["LOG_MANAGEMENT_ANALYZE"], "environments": ["abc12345"],
             "page": 1, "pageSize": 20, "sorts": ["-date"]}
            """,
            request.BodyText);
        Assert.Equal(2, notifications.Records.Count);
        Assert.Equal(["cap1"], notifications.Records[0].Details!.Capabilities);
        Assert.Equal("key-name", notifications.Records[1].Details!.KeyName);
        Assert.Equal(2, notifications.TotalRecordCount);
        Assert.False(notifications.HasNextPage);
    }

    [Fact]
    [Trait("Matrix", "T-AC-02")]
    public async Task NotificationsLeaveOutEmptyLists()
    {
        using var harness = new AccountTestHarness().Respond("""{"records": []}""");

        await harness.Client.Notifications.ListAsync(new NotificationQuery { Types = [], Sorts = [] }, Ct);

        Assert.Equal("{}", harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-AC-03")]
    public async Task LimitsListReturnsModels()
    {
        using var harness = new AccountTestHarness().Respond("""
            {"pageSize": 2, "pageNumber": 1, "total": 2, "results": [
              {"currentValue": 12, "limitType": "GROUPS_PER_ACCOUNT", "limitValue": 100},
              {"currentValue": 4, "limitType": "SERVICE_USERS_PER_ACCOUNT", "limitValue": 50}]}
            """);

        var limits = await harness.Client.Iam.Limits.ListAsync(Ct);

        Assert.Equal($"/iam/v1/accounts/{AccountId}/limits", harness.Request.Path);
        Assert.Equal(2, limits.PageSize);
        Assert.Equal(1, limits.PageNumber);
        Assert.Equal(2, limits.Total);
        Assert.Equal(12, limits.Results[0].CurrentValue);
        Assert.Equal("GROUPS_PER_ACCOUNT", limits.Results[0].LimitType);
        Assert.Equal(100, limits.Results[0].LimitValue);
    }

    [Fact]
    [Trait("Matrix", "T-AC-04")]
    public async Task ReferenceDataListsExpectedModels()
    {
        using var harness = new AccountTestHarness()
            .Respond("""[{"displayName": "(UTC+01:00) Amsterdam, Berlin, Bern", "name": "Europe/Berlin"}]""")
            .Respond("""[{"name": "US East"}]""")
            .Respond("""[{"id": "account-viewer", "description": "View account information"}]""");

        var timeZones = await harness.Client.ReferenceData.ListTimeZonesAsync(Ct);
        var regions = await harness.Client.ReferenceData.ListRegionsAsync(Ct);
        var permissions = await harness.Client.ReferenceData.ListAccountPermissionsAsync(Ct);

        Assert.Equal(["/ref/v1/time-zones", "/ref/v1/regions", "/ref/v1/account/permissions"], harness.Api.Requests.Select(r => r.Path));
        Assert.Equal("(UTC+01:00) Amsterdam, Berlin, Bern", Assert.Single(timeZones).DisplayName);
        Assert.Equal("Europe/Berlin", timeZones[0].Name);
        Assert.Equal("US East", Assert.Single(regions).Name);
        Assert.Equal("account-viewer", Assert.Single(permissions).Id);
        Assert.Equal("View account information", permissions[0].Description);
    }
}

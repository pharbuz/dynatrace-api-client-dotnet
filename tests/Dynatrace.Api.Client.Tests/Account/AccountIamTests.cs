using System.Net;
using Dynatrace.Api.Client.Account.Iam;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Account.AccountTestHarness;

namespace Dynatrace.Api.Client.Tests.Account;

/// <summary>IAM operations, with request-shape checks for every operation.</summary>
public sealed class AccountIamTests
{
    private static string Users => $"/iam/v1/accounts/{AccountId}/users";

    [Fact]
    [Trait("Matrix", "T-AC-12")]
    public async Task UsersListReturnsUserList()
    {
        using var harness = new AccountTestHarness().Respond("""
            {"count": 2, "items": [
              {"uid": "user-1", "email": "user1@example.com", "name": "John", "surname": "Doe", "userStatus": "ACTIVE", "emergencyContact": false,
               "userLoginMetadata": {"successfulLoginCounter": 3, "lastSuccessfulLogin": "2021-05-01T15:11:00Z"}},
              {"uid": "user-2", "email": "user2@example.com", "name": "Jane", "surname": "Smith", "userStatus": "ACTIVE", "emergencyContact": true}]}
            """);

        var users = await harness.Client.Iam.Users.ListAsync(cancellationToken: Ct);

        Assert.Equal(Users, harness.Request.Path);
        Assert.Equal([new KeyValuePair<string, string>("service-users", "false")], harness.Request.Query);
        Assert.Equal(2, users.Count);
        Assert.Equal("user1@example.com", users.Items[0].Email);
        Assert.Equal(3, users.Items[0].UserLoginMetadata!.SuccessfulLoginCounter);
        Assert.True(users.Items[1].EmergencyContact);
    }

    [Fact]
    [Trait("Matrix", "T-AC-13")]
    public async Task UsersCreate()
    {
        using var harness = new AccountTestHarness().Respond("""{"userUuid": "new-user-uuid"}""", HttpStatusCode.Created);

        var created = await harness.Client.Iam.Users.CreateAsync("newuser@example.com", Ct);

        Assert.Equal(HttpMethod.Post, harness.Request.Method);
        Assert.Equal(Users, harness.Request.Path);
        Assert.Equal("""{"email":"newuser@example.com"}""", harness.Request.BodyText);
        Assert.Equal("new-user-uuid", created.UserUuid);
    }

    [Fact]
    [Trait("Matrix", "T-AC-14")]
    public async Task UsersGetGroups()
    {
        using var harness = new AccountTestHarness().Respond("""
            {"uid": "user-1", "email": "user@example.com", "name": "John", "surname": "Doe", "userStatus": "ACTIVE", "emergencyContact": false,
             "groups": [{"groupName": "Group1", "uuid": "group-1", "owner": "LOCAL", "accountUUID": "account-123", "accountName": "Test Account",
                         "description": "Test Group", "createdAt": "2021-05-01T15:11:00Z", "updatedAt": "2021-05-01T15:11:00Z"}]}
            """);

        var userGroups = await harness.Client.Iam.Users.GetGroupsAsync("user@example.com", Ct);

        Assert.Equal($"{Users}/user@example.com", harness.Request.Path);
        Assert.Equal("user@example.com", userGroups.Email);
        var group = Assert.Single(userGroups.Groups);
        Assert.Equal("Group1", group.GroupName);
        Assert.Equal("account-123", group.AccountUuid);
    }

    [Fact]
    [Trait("Matrix", "T-AC-15")]
    [Trait("Matrix", "T-AC-16")]
    public async Task UsersGroupMembershipAndDelete()
    {
        using var harness = new AccountTestHarness()
            .Respond(HttpStatusCode.Created).Respond(HttpStatusCode.OK).Respond(HttpStatusCode.OK).Respond(HttpStatusCode.OK);
        var users = harness.Client.Iam.Users;

        await users.AddToGroupsAsync("user@example.com", ["group-1", "group-2"], Ct);
        await users.SetGroupsAsync("user@example.com", ["group-1"], Ct);
        await users.RemoveFromGroupsAsync("user@example.com", ["group-1", "group-2"], Ct);
        await users.DeleteAsync("user@example.com", Ct);

        var requests = harness.Api.Requests;
        Assert.Equal(
            [
                ("POST", $"{Users}/user@example.com"), ("PUT", $"{Users}/user@example.com/groups"),
                ("DELETE", $"{Users}/user@example.com/groups"), ("DELETE", $"{Users}/user@example.com"),
            ],
            requests.Select(request => (request.Method.Method, request.Path)));
        Assert.Equal("""["group-1","group-2"]""", requests[0].BodyText);
        Assert.Equal("""["group-1"]""", requests[1].BodyText);
        Assert.Equal(["group-1", "group-2"], requests[2].QueryValues("group-uuid"));
        Assert.Null(requests[2].Body);
    }

    [Fact]
    [Trait("Matrix", "T-AC-17")]
    public async Task Groups()
    {
        using var harness = new AccountTestHarness()
            .Respond("""
                {"count": 1, "items": [{"uuid": "group-1", "name": "Admins", "description": "Admin group", "federatedAttributeValues": [],
                 "owner": "LOCAL", "createdAt": "2021-05-01T15:11:00Z", "updatedAt": "2021-05-01T15:11:00Z"}]}
                """)
            .Respond(
                """[{"uuid": "new-group-1", "name": "TestGroup", "description": "Test Group", "federatedAttributeValues": [], "owner": "LOCAL"}]""",
                HttpStatusCode.Created)
            .Respond("""{"count": 1, "items": [{"uid": "user-1", "email": "user@example.com", "name": "John", "surname": "Doe", "userStatus": "ACTIVE", "emergencyContact": false}]}""")
            .Respond("{}")
            .Respond("{}");
        var groups = harness.Client.Iam.Groups;
        var path = $"/iam/v1/accounts/{AccountId}/groups";

        var list = await groups.ListAsync(Ct);
        var created = await groups.CreateAsync([new GroupCreateRequest { Name = "TestGroup", Description = "Test Group" }], Ct);
        var members = await groups.GetMembersAsync("group-1", Ct);
        await groups.UpdateAsync("group-1", new GroupUpdateRequest { Name = "Updated Group", Description = "Updated description" }, Ct);
        await groups.DeleteAsync("group-1", Ct);

        var requests = harness.Api.Requests;
        Assert.Equal(
            [("GET", path), ("POST", path), ("GET", $"{path}/group-1/users"), ("PUT", $"{path}/group-1"), ("DELETE", $"{path}/group-1")],
            requests.Select(request => (request.Method.Method, request.Path)));
        JsonAssert.Equivalent("""[{"name": "TestGroup", "description": "Test Group"}]""", requests[1].BodyText);
        JsonAssert.Equivalent(
            """{"name": "Updated Group", "description": "Updated description", "federatedAttributeValues": []}""", requests[3].BodyText);
        Assert.Equal(1, list.Count);
        Assert.Equal("Admins", list.Items[0].Name);
        Assert.Equal("TestGroup", Assert.Single(created).Name);
        Assert.Equal("user@example.com", Assert.Single(members.Items).Email);
    }

    [Fact]
    [Trait("Matrix", "T-AC-17")]
    public async Task GroupCreateSendsAdditionalProperties()
    {
        using var harness = new AccountTestHarness().Respond("[]", HttpStatusCode.Created);
        var extra = System.Text.Json.JsonDocument.Parse("\"custom\"").RootElement;

        await harness.Client.Iam.Groups.CreateAsync(
            [new GroupCreateRequest { Name = "G", AdditionalProperties = new Dictionary<string, System.Text.Json.JsonElement> { ["owner"] = extra } }], Ct);

        JsonAssert.Equivalent("""[{"name": "G", "owner": "custom"}]""", harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-AC-18")]
    [Trait("Matrix", "T-AC-19")]
    public async Task PoliciesCrud()
    {
        const string policy = """{"uuid": "policy-1", "name": "NewPolicy", "description": "New Policy", "tags": [], "statementQuery": "ALLOW action", "statements": [{"effect": "ALLOW", "permissions": ["a"], "conditions": [{"name": "x"}]}]}""";
        using var harness = new AccountTestHarness()
            .Respond("""{"policies": [{"uuid": "policy-1", "name": "TestPolicy", "description": "Test Policy"}]}""")
            .Respond(policy, HttpStatusCode.Created)
            .Respond(policy)
            .Respond(HttpStatusCode.NoContent)
            .Respond(HttpStatusCode.NoContent);
        var policies = harness.Client.Iam.Policies;
        var request = new PolicyCreateRequest { Name = "NewPolicy", Description = "New Policy", StatementQuery = "ALLOW action" };

        var list = await policies.ListAsync("account", "account-123", ["c1", "c2"], "Test", Ct);
        var created = await policies.CreateAsync("account", "account-123", request, Ct);
        var fetched = await policies.GetAsync("account", "account-123", "policy-1", Ct);
        await policies.UpdateAsync("account", "account-123", "policy-1", request, Ct);
        await policies.DeleteAsync("account", "account-123", "policy-1", cancellationToken: Ct);

        var requests = harness.Api.Requests;
        const string repo = "/iam/v1/repo/account/account-123/policies";
        Assert.Equal(
            [("GET", repo), ("POST", repo), ("GET", $"{repo}/policy-1"), ("PUT", $"{repo}/policy-1"), ("DELETE", $"{repo}/policy-1")],
            requests.Select(captured => (captured.Method.Method, captured.Path)));
        Assert.Equal([new("categories", "c1"), new("categories", "c2"), new("name", "Test")], requests[0].Query);
        JsonAssert.Equivalent(
            """{"name": "NewPolicy", "description": "New Policy", "statementQuery": "ALLOW action", "tags": []}""", requests[1].BodyText);
        Assert.Equal([new KeyValuePair<string, string>("force", "false")], requests[4].Query);
        Assert.Single(list.Policies);
        Assert.Equal("NewPolicy", created.Name);
        Assert.Equal("policy-1", fetched.Uuid);
        Assert.Equal("ALLOW", fetched.Statements[0].Effect);
    }

    [Fact]
    [Trait("Matrix", "T-AC-18")]
    public async Task PolicyListOmitsEmptyFilters()
    {
        using var harness = new AccountTestHarness().Respond("""{"policies": []}""");

        await harness.Client.Iam.Policies.ListAsync("account", "account-123", [], "", Ct);

        Assert.Empty(harness.Request.Query);
    }

    [Fact]
    [Trait("Matrix", "T-AC-20")]
    [Trait("Matrix", "T-AC-21")]
    [Trait("Matrix", "T-AC-22")]
    public async Task PolicyAggregatesAndBindings()
    {
        const string bindings = """{"levelType": "account", "levelId": "account-123", "policyBindings": [{"policyUuid": "policy-1", "groups": ["group-1"], "parameters": {"p": "v"}, "metadata": {}, "boundaries": []}]}""";
        using var harness = new AccountTestHarness()
            .Respond("""{"policyOverviewList": [{"uuid": "policy-1", "name": "TestPolicy", "description": "Test Policy", "levelId": "account-123", "levelType": "account"}]}""")
            .Respond(bindings)
            .Respond(bindings)
            .Respond(HttpStatusCode.NoContent)
            .Respond("""{"policyUuids": ["policy-1"]}""")
            .Respond(HttpStatusCode.NoContent);
        var policies = harness.Client.Iam.Policies;

        var aggregate = await policies.ListAggregateAsync("account", "account-123", Ct);
        var all = await policies.ListBindingsAsync("account", "account-123", Ct);
        var forPolicy = await policies.GetPolicyBindingsAsync("account", "account-123", "policy-1", Ct);
        await policies.AddPolicyBindingsAsync("account", "account-123", "policy-1", new PolicyBindingsCreateRequest { Groups = ["group-1"] }, Ct);
        var groupPolicies = await policies.GetGroupPoliciesAsync("account", "account-123", "group-1", Ct);
        await policies.SetGroupPoliciesAsync("account", "account-123", "group-1", ["policy-1", "policy-2"], Ct);

        var requests = harness.Api.Requests;
        const string repo = "/iam/v1/repo/account/account-123";
        Assert.Equal(
            [
                ("GET", $"{repo}/policies/aggregate"), ("GET", $"{repo}/bindings"), ("GET", $"{repo}/bindings/policy-1"),
                ("POST", $"{repo}/bindings/policy-1"), ("GET", $"{repo}/bindings/groups/group-1"), ("PUT", $"{repo}/bindings/groups/group-1"),
            ],
            requests.Select(captured => (captured.Method.Method, captured.Path)));
        JsonAssert.Equivalent("""{"groups": ["group-1"], "boundaries": []}""", requests[3].BodyText);
        JsonAssert.Equivalent("""{"policyUuids": ["policy-1", "policy-2"]}""", requests[5].BodyText);
        Assert.Single(aggregate.Overviews);
        Assert.Single(all.Bindings);
        Assert.Equal("v", forPolicy.Bindings[0].Parameters["p"].GetString());
        Assert.Equal(["policy-1"], groupPolicies.Uuids);
    }

    [Fact]
    [Trait("Matrix", "T-AC-23")]
    public async Task EffectivePermissions()
    {
        using var harness = new AccountTestHarness()
            .Respond("""{"effectivePermissions": []}""")
            .Respond("""{"effectivePermissions": [{"permission": "settings:objects:read", "effects": [{"effect": "ALLOW"}]}]}""");
        var policies = harness.Client.Iam.Policies;

        var none = await policies.GetEffectivePermissionsAsync("account", "account-123", "user-1", "user", cancellationToken: Ct);
        var some = await policies.GetEffectivePermissionsAsync("account", "account-123", "user-1", "user", ["settings"], 2, 10, Ct);

        var requests = harness.Api.Requests;
        Assert.Equal("/iam/v1/resolution/account/account-123/effectivepermissions", requests[0].Path);
        Assert.Equal([new("entityId", "user-1"), new("entityType", "user"), new("page", "1"), new("size", "100")], requests[0].Query);
        Assert.Equal(
            [new("entityId", "user-1"), new("entityType", "user"), new("page", "2"), new("size", "10"), new("services", "settings")],
            requests[1].Query);
        Assert.Empty(none.Permissions);
        Assert.Equal("settings:objects:read", some.Permissions[0].Permission);
    }

    [Fact]
    [Trait("Matrix", "T-AC-24")]
    public async Task ServiceUsers()
    {
        const string user = """{"userUuid": "service-user-123", "name": "test-service-user", "description": "Test Service User", "createdAt": "2021-05-01T15:11:00Z", "createdBy": "user@example.com", "groupUuids": []}""";
        using var harness = new AccountTestHarness()
            .Respond(user, HttpStatusCode.Created)
            .Respond("""{"items": [{"userUuid": "service-user-1", "name": "Test Service User"}], "pageSize": 1, "nextPageKey": "k"}""")
            .Respond(user)
            .Respond("{}")
            .Respond("{}");
        var serviceUsers = harness.Client.Iam.ServiceUsers;
        var path = $"/iam/v1/accounts/{AccountId}/service-users";

        var created = await serviceUsers.CreateAsync("test-service-user", "Test Service User", Ct);
        var page = await serviceUsers.GetPageAsync(page: 1, pageSize: 5, pageKey: "k0", cancellationToken: Ct);
        var fetched = await serviceUsers.GetAsync("service-user-123", Ct);
        await serviceUsers.UpdateAsync("service-user-123", name: "Updated Service User", cancellationToken: Ct);
        await serviceUsers.DeleteAsync("service-user-123", Ct);

        var requests = harness.Api.Requests;
        Assert.Equal(
            [("POST", path), ("GET", path), ("GET", $"{path}/service-user-123"), ("PUT", $"{path}/service-user-123"), ("DELETE", $"{path}/service-user-123")],
            requests.Select(captured => (captured.Method.Method, captured.Path)));
        Assert.Equal("""{"name":"test-service-user","description":"Test Service User"}""", requests[0].BodyText);
        Assert.Equal([new("page", "1"), new("page-size", "5"), new("page-key", "k0")], requests[1].Query);
        Assert.Equal("""{"name":"Updated Service User"}""", requests[3].BodyText);
        Assert.Equal("service-user-123", created.UserUuid);
        Assert.Equal("Test Service User", page.Items[0].Name);
        Assert.Equal("k", page.NextPageKey);
        Assert.Equal("service-user-123", fetched.UserUuid);
    }

    [Fact]
    [Trait("Matrix", "T-AC-24")]
    [Trait("Difference", "I-13")]
    public async Task ServiceUserCreateOmitsEmptyDescription()
    {
        using var harness = new AccountTestHarness().Respond("{}", HttpStatusCode.Created);

        await harness.Client.Iam.ServiceUsers.CreateAsync("only-name", "", Ct);

        Assert.Equal("""{"name":"only-name"}""", harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-AC-25")]
    public async Task PlatformTokens()
    {
        using var harness = new AccountTestHarness()
            .Respond("""
                {"items": [{"tokenId": "token-123", "name": "Test Token", "status": "ACTIVE", "createdBy": "user@example.com",
                  "createdAt": "2021-05-01T15:11:00Z", "lastUsedAt": "2021-05-02T10:00:00Z", "expirationDate": "2025-05-01T15:11:00Z",
                  "scopes": ["platform-token:tokens:manage"]}], "pageSize": 1, "totalItems": 1}
                """)
            .Respond("""{"tokenId": "token-456", "secret": "secret_token_value", "name": "New Token", "scopes": ["platform-token:tokens:manage"]}""", HttpStatusCode.Created)
            .Respond("{}")
            .Respond("{}")
            .Respond(HttpStatusCode.NoContent);
        var tokens = harness.Client.Iam.PlatformTokens;
        var path = $"/iam/v1/accounts/{AccountId}/platform-tokens";

        var page = await tokens.GetPageAsync(searchTerm: "Test", status: "ACTIVE", page: 1, size: 10, cancellationToken: Ct);
        var created = await tokens.CreateAsync("New Token", ["platform-token:tokens:manage"], cancellationToken: Ct);
        await tokens.DeleteAsync("token-123", Ct);
        await tokens.SetExpirationDateAsync("token-123", "2026-05-01T00:00:00Z", Ct);
        await tokens.SetStatusAsync("token-123", "INACTIVE", Ct);

        var requests = harness.Api.Requests;
        Assert.Equal(
            [
                ("GET", path), ("POST", path), ("DELETE", $"{path}/token-123"),
                ("PUT", $"{path}/token-123/expiration-date"), ("PUT", $"{path}/token-123/status"),
            ],
            requests.Select(captured => (captured.Method.Method, captured.Path)));
        Assert.Equal([new("searchTerm", "Test"), new("status", "ACTIVE"), new("page", "1"), new("size", "10")], requests[0].Query);
        Assert.Equal("""{"name":"New Token","scopes":["platform-token:tokens:manage"]}""", requests[1].BodyText);
        Assert.Equal("""{"expirationDate":"2026-05-01T00:00:00Z"}""", requests[3].BodyText);
        Assert.Equal("""{"status":"INACTIVE"}""", requests[4].BodyText);
        Assert.Equal("Test Token", page.Items[0].Name);
        Assert.Equal("ACTIVE", page.Items[0].Status);
        Assert.Equal("token-456", created.TokenId);
        Assert.Equal("secret_token_value", created.Secret);
        Assert.DoesNotContain("secret_token_value", created.ToString(), StringComparison.Ordinal);
    }
}

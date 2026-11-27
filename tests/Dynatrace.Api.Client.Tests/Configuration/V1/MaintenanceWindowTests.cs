using System.Net;
using Dynatrace.Api.Client.Configuration.V1;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Infrastructure.EnvironmentTestHarness;

namespace Dynatrace.Api.Client.Tests.Configuration.V1;

/// <summary>Maintenance window operations and schedule golden tests (CFG-08).</summary>
public sealed class MaintenanceWindowTests
{
    private const string Id = "b6376a12-0b82-4069-9a41-0e55ef9a1f44";
    private const string Name = "Example Window";

    private const string ScopeJson = """
        {"entities": ["HOST-0000000000123456"],
         "matches": [{"type": "HOST", "mzId": "-5283929364044076484", "tags": [{"context": "AWS", "key": "testkey", "value": "testvalue"}], "tagCombination": "AND"}]}
        """;

    [Fact]
    [Trait("Matrix", "T-C1-48")]
    public async Task List()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, "/api/config/v1/maintenanceWindows", "GET_api_config_v1_maintenanceWindows.json");

        var windows = await harness.Config.MaintenanceWindows.ListAsync(Ct).ToListAsync(Ct);

        Assert.Equal(3, windows.Count);
        Assert.Equal(Id, windows[0].Id);
        Assert.Equal(Name, windows[0].Name);
    }

    [Fact]
    [Trait("Matrix", "T-C1-49")]
    public async Task Get()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Get, $"/api/config/v1/maintenanceWindows/{Id}", $"GET_api_config_v1_maintenanceWindows_{Id}.json");

        var window = await harness.Config.MaintenanceWindows.GetAsync(Id, Ct);

        Assert.Equal(Id, window.Id);
        Assert.Equal(Name, window.Name);
        Assert.Equal("An example Maintenance window", window.Description);
        Assert.Equal("UNPLANNED", window.Type);
        Assert.Equal("DETECT_PROBLEMS_AND_ALERT", window.Suppression);
        Assert.True(window.SuppressSyntheticMonitorsExecution);
        Assert.Equal("HOST-0000000000123456", window.Scope!.Entities[0]);
        var match = window.Scope.Matches[0];
        Assert.Equal("HOST", match.Type);
        Assert.Equal("-5283929364044076484", match.MzId);
        Assert.Equal(TagContextValues.Aws, match.Tags[0].Context);
        Assert.Equal("testkey", match.Tags[0].Key);
        Assert.Equal("testvalue", match.Tags[0].Value);
        Assert.Equal(TagCombinationValues.And, match.TagCombination);
        Assert.Equal("ONCE", window.Schedule!.RecurrenceType);
        Assert.Null(window.Schedule.Recurrence);
        Assert.Equal("2018-08-02 00:00", window.Schedule.StartTime);
        Assert.Equal("2021-02-27 00:00", window.Schedule.EndTime);
        Assert.Equal("Europe/Vienna", window.Schedule.ZoneId);
    }

    [Fact]
    [Trait("Matrix", "T-C1-50")]
    public async Task CreateFromModel()
    {
        using var harness = new EnvironmentTestHarness()
            .Route(HttpMethod.Post, "/api/config/v1/maintenanceWindows", "POST_api_config_v1_maintenanceWindows_b701f87f95f4e57.json");
        var window = Parse<MaintenanceWindow>($$"""
            {
              "id": "{{Id}}", "name": "{{Name}}", "description": "test_desc", "type": "PLANNED", "suppression": null,
              "suppressSyntheticMonitorsExecution": false, "metadata": {"clusterVersion": "1"},
              "schedule": {"end": "2031-02-27 00:00", "start": "2028-08-02 00:00", "zoneId": "Europe/Vienna",
                           "recurrence": {"dayOfWeek": null, "dayOfMonth": null, "startTime": null, "durationMinutes": null},
                           "recurrenceType": "ONCE"},
              "scope": {{ScopeJson}}
            }
            """);

        var created = await harness.Config.MaintenanceWindows.CreateAsync(window, Ct);

        Assert.Equal(Id, created.Id);
        Assert.Equal(Name, created.Name);
        JsonAssert.Equivalent(
            $$"""
            {
              "id": "{{Id}}", "name": "{{Name}}", "description": "test_desc", "type": "PLANNED",
              "suppressSyntheticMonitorsExecution": false,
              "schedule": {"recurrenceType": "ONCE", "start": "2028-08-02 00:00", "end": "2031-02-27 00:00", "zoneId": "Europe/Vienna"},
              "scope": {{ScopeJson}}
            }
            """,
            harness.Request.BodyText);
    }

    [Fact]
    [Trait("Difference", "I-13")]
    public async Task TagCombinationNoneIsLeftOut()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);
        var window = new MaintenanceWindow
        {
            Id = Id,
            Scope = new Scope { Matches = [new MonitoredEntityFilter { Type = "HOST" }] },
        };

        await harness.Config.MaintenanceWindows.ValidateAsync(window, Ct);

        JsonAssert.Equivalent($$$"""{"id": "{{{Id}}}", "scope": {"entities": [], "matches": [{"type": "HOST", "tags": []}]}}""", harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-C1-54")]
    public async Task CreateFromParts()
    {
        using var harness = new EnvironmentTestHarness().Respond($$"""{"id": "{{Id}}", "name": "{{Name}}", "description": "test_desc"}""");
        var schedule = Schedule.Create("WEEKLY", "2028-08-02 00:00", "2031-02-27 00:00", "Europe/Vienna");
        var recurrence = Recurrence.Create("16:28", 60, dayOfWeek: "thursday");

        var created = await harness.Config.MaintenanceWindows.CreateAsync(
            Name,
            "test_desc",
            "PLANNED",
            "DETECT_PROBLEMS_AND_ALERT",
            schedule,
            suppressSyntheticMonitorsExecution: false,
            scope: Parse<Scope>(ScopeJson),
            recurrence: recurrence,
            cancellationToken: Ct);

        Assert.Equal(Id, created.Id);
        Assert.Equal(HttpMethod.Post, harness.Request.Method);
        Assert.Equal("/api/config/v1/maintenanceWindows", harness.Request.Path);
        JsonAssert.Equivalent(
            $$"""
            {
              "id": null, "name": "{{Name}}", "description": "test_desc", "type": "PLANNED", "suppression": "DETECT_PROBLEMS_AND_ALERT",
              "suppressSyntheticMonitorsExecution": false,
              "schedule": {"recurrenceType": "WEEKLY", "recurrence": {"startTime": "16:28", "durationMinutes": 60, "dayOfWeek": "THURSDAY"},
                           "start": "2028-08-02 00:00", "end": "2031-02-27 00:00", "zoneId": "Europe/Vienna"},
              "scope": {{ScopeJson}}
            }
            """,
            harness.Request.BodyText);
    }

    [Fact]
    [Trait("Matrix", "T-C1-51..52")]
    public async Task UpdateAndValidatePaths()
    {
        using var harness = new EnvironmentTestHarness()
            .Respond(HttpStatusCode.NoContent)
            .Respond(HttpStatusCode.NoContent)
            .Respond(HttpStatusCode.NoContent);
        var window = Parse<MaintenanceWindow>($$$"""
            {"id": "{{{Id}}}", "name": "{{{Name}}}", "description": "test_desc", "type": "PLANNED", "suppression": "DETECT_PROBLEMS_AND_ALERT",
             "schedule": {"end": "2031-02-27 00:00", "start": "2028-08-02 00:00", "zoneId": "Europe/Vienna", "recurrenceType": "ONCE"}}
            """);

        Assert.Null(await harness.Config.MaintenanceWindows.UpdateAsync(window, Ct));
        await harness.Config.MaintenanceWindows.ValidateAsync(window, Ct);
        await harness.Config.MaintenanceWindows.ValidateAsync(new MaintenanceWindow { Name = Name }, Ct);

        Assert.Equal(
            [
                (HttpMethod.Put, $"/api/config/v1/maintenanceWindows/{Id}"),
                (HttpMethod.Post, $"/api/config/v1/maintenanceWindows/{Id}/validator"),
                (HttpMethod.Post, "/api/config/v1/maintenanceWindows/validator"),
            ],
            harness.Api.Requests.Select(r => (r.Method, r.Path)));
    }

    [Fact]
    [Trait("Matrix", "T-C1-55")]
    public async Task Delete()
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);

        await harness.Config.MaintenanceWindows.DeleteAsync(Id, Ct);

        Assert.Equal(HttpMethod.Delete, harness.Request.Method);
        Assert.Equal($"/api/config/v1/maintenanceWindows/{Id}", harness.Request.Path);
    }

    [Theory]
    [Trait("Matrix", "T-C1-53")]
    [InlineData("ONCE", null, null, """{"recurrenceType": "ONCE", "start": "s", "end": "e", "zoneId": "UTC"}""")]
    [InlineData("DAILY", null, null, """{"recurrenceType": "DAILY", "recurrence": {"startTime": "10:00", "durationMinutes": 30}, "start": "s", "end": "e", "zoneId": "UTC"}""")]
    [InlineData("WEEKLY", "monday", null, """{"recurrenceType": "WEEKLY", "recurrence": {"startTime": "10:00", "durationMinutes": 30, "dayOfWeek": "MONDAY"}, "start": "s", "end": "e", "zoneId": "UTC"}""")]
    [InlineData("MONTHLY", null, 15L, """{"recurrenceType": "MONTHLY", "recurrence": {"startTime": "10:00", "durationMinutes": 30, "dayOfMonth": 15}, "start": "s", "end": "e", "zoneId": "UTC"}""")]
    public async Task ScheduleShapes(string recurrenceType, string? dayOfWeek, long? dayOfMonth, string expected)
    {
        using var harness = new EnvironmentTestHarness().Respond(HttpStatusCode.NoContent);
        var schedule = Schedule.Create(recurrenceType, "s", "e", "UTC", "10:00", 30, dayOfWeek, dayOfMonth);

        await harness.Config.MaintenanceWindows.ValidateAsync(new MaintenanceWindow { Schedule = schedule }, Ct);

        JsonAssert.Equivalent($$"""{"schedule": {{expected}}}""", harness.Request.BodyText);
    }

    [Fact]
    public void ScheduleWithoutRecurrenceStartOrDurationHasNoRecurrence()
    {
        Assert.Null(Schedule.Create("DAILY", "s", "e", "UTC", recurrenceStartTime: "10:00").Recurrence);
        Assert.Null(Schedule.Create("DAILY", "s", "e", "UTC", recurrenceDurationMinutes: 30).Recurrence);
        Assert.Null(Schedule.Create("ONCE", "s", "e", "UTC", "10:00", 30).Recurrence);
    }
}

namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>
/// The result of one third-party synthetic test run at one location.
/// </summary>
public sealed class ThirdPartySyntheticTestReport
{
    /// <summary>Gets the synthetic engine name (<c>syntheticEngineName</c>).</summary>
    public required string EngineName { get; init; }

    /// <summary>Gets the time of the run (<c>messageTimestamp</c>, result <c>startTimestamp</c>).</summary>
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>Gets the location identifier.</summary>
    public required string LocationId { get; init; }

    /// <summary>Gets the location name.</summary>
    public required string LocationName { get; init; }

    /// <summary>Gets the test identifier.</summary>
    public required string TestId { get; init; }

    /// <summary>Gets the test title.</summary>
    public required string TestTitle { get; init; }

    /// <summary>Gets the schedule interval in seconds (<c>scheduleIntervalInSeconds</c>).</summary>
    public required int ScheduleIntervalSeconds { get; init; }

    /// <summary>Gets a value indicating whether the run succeeded.</summary>
    public required bool Success { get; init; }

    /// <summary>Gets the response time in milliseconds, used for the default step result.</summary>
    public required long ResponseTimeMillis { get; init; }

    /// <summary>Gets the engine icon URL (<c>syntheticEngineIconUrl</c>).</summary>
    public string? IconUrl { get; init; }

    /// <summary>Gets the edit link of the test (<c>editLink</c>).</summary>
    public string? EditLink { get; init; }

    /// <summary>Gets the title of the default single step.</summary>
    public string? StepTitle { get; init; }

    /// <summary>Gets the steps; when <see langword="null"/>, one step <c>{id: 1, title: StepTitle}</c>.</summary>
    public IReadOnlyList<SyntheticTestStep>? DetailedSteps { get; init; }

    /// <summary>
    /// Gets the step results; when <see langword="null"/>, one result for step 1 at <see cref="Timestamp"/> with
    /// <see cref="ResponseTimeMillis"/>.
    /// </summary>
    public IReadOnlyList<SyntheticMonitorStepResult>? DetailedStepResults { get; init; }
}

/// <summary>A step of a third-party synthetic test.</summary>
/// <param name="Id">The step identifier.</param>
/// <param name="Title">The step title.</param>
public sealed record SyntheticTestStep(int Id, string? Title);

/// <summary>
/// The result of one step.
/// </summary>
/// <param name="Id">The step identifier.</param>
/// <param name="StartTimestamp">When the step started; sent as epoch milliseconds.</param>
/// <param name="ResponseTimeMillis">The response time in milliseconds.</param>
/// <param name="Error">The error, if the step failed.</param>
public sealed record SyntheticMonitorStepResult(int Id, DateTimeOffset StartTimestamp, long? ResponseTimeMillis = null, SyntheticMonitorError? Error = null);

/// <summary>An error of a step.</summary>
/// <param name="Code">The error code.</param>
/// <param name="Message">The error message.</param>
public sealed record SyntheticMonitorError(int Code, string Message);

/// <summary>Event types of third-party synthetic events.</summary>
public static class ThirdPartySyntheticEventTypeValues
{
    /// <summary><c>testOutage</c>.</summary>
    public const string Outage = "testOutage";

    /// <summary><c>testSlowdown</c>.</summary>
    public const string Slowdown = "testSlowdown";
}

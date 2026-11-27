using System.Text.Json;

namespace Dynatrace.Api.Client.Platform.Davis;

/// <summary>The response of an analyzer execution.</summary>
public sealed class AnalyzerExecuteResult : DynatraceModel
{
    /// <summary>Gets <c>requestToken</c>.</summary>
    public string? RequestToken { get; init; }

    /// <summary>Gets <c>ttlInSeconds</c>.</summary>
    public long? TtlInSeconds { get; init; }

    /// <summary>Gets <c>result</c>.</summary>
    public AnalyzerResult? Result { get; init; }
}

/// <summary>The response of an analyzer poll.</summary>
public sealed class AnalyzerPollResult : DynatraceModel
{
    /// <summary>Gets <c>requestToken</c>.</summary>
    public string? RequestToken { get; init; }

    /// <summary>Gets <c>ttlInSeconds</c>.</summary>
    public long? TtlInSeconds { get; init; }

    /// <summary>Gets <c>result</c>.</summary>
    public AnalyzerResult? Result { get; init; }
}

/// <summary>An analyzer result.</summary>
public sealed class AnalyzerResult : DynatraceModel
{
    /// <summary>Gets <c>resultId</c>.</summary>
    public string? ResultId { get; init; }

    /// <summary>Gets <c>resultStatus</c>.</summary>
    public string? ResultStatus { get; init; }

    /// <summary>Gets <c>executionStatus</c>.</summary>
    public string? ExecutionStatus { get; init; }

    /// <summary>Gets <c>input</c>.</summary>
    public AnalyzerInput? Input { get; init; }

    /// <summary>Gets <c>logs</c>.</summary>
    public IReadOnlyList<AnalyzerExecutionLog> Logs { get; set; } = [];

    /// <summary>Gets <c>output</c>.</summary>
    public IReadOnlyList<AnalyzerOutput> Output { get; set; } = [];

    /// <summary>Gets <c>data</c>.</summary>
    public IReadOnlyList<AnalyzerDimensionalData> Data { get; set; } = [];
}

/// <summary>The input an analyzer ran with; the analyzer-specific parameters are in <see cref="DynatraceModel.AdditionalProperties"/>.</summary>
public sealed class AnalyzerInput : DynatraceModel
{
    /// <summary>Gets <c>generalParameters</c>.</summary>
    public AnalyzerGeneralParameters? GeneralParameters { get; init; }
}

/// <summary>General analyzer parameters.</summary>
public sealed class AnalyzerGeneralParameters : DynatraceModel
{
    /// <summary>Gets <c>timeframe</c>.</summary>
    public AnalyzerTimeframe? Timeframe { get; init; }

    /// <summary>Gets <c>resolveDimensionalQueryData</c>.</summary>
    public bool? ResolveDimensionalQueryData { get; init; }

    /// <summary>Gets <c>logVerbosity</c>.</summary>
    public string? LogVerbosity { get; init; }
}

/// <summary>An analyzer timeframe.</summary>
public sealed class AnalyzerTimeframe : DynatraceModel
{
    /// <summary>Gets <c>startTime</c>.</summary>
    public string? StartTime { get; init; }

    /// <summary>Gets <c>endTime</c>.</summary>
    public string? EndTime { get; init; }
}

/// <summary>An analyzer log entry.</summary>
public sealed class AnalyzerExecutionLog : DynatraceModel
{
    /// <summary>Gets <c>level</c>.</summary>
    public string? Level { get; init; }

    /// <summary>Gets <c>message</c>.</summary>
    public string? Message { get; init; }

    /// <summary>Gets <c>path</c>.</summary>
    public string? Path { get; init; }
}

/// <summary>One analyzer output.</summary>
public sealed class AnalyzerOutput : DynatraceModel
{
    /// <summary>Gets <c>system</c>.</summary>
    public AnalyzerOutputSystemParameters? System { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    public JsonElement? Value { get; init; }
}

/// <summary>System parameters of an output.</summary>
public sealed class AnalyzerOutputSystemParameters : DynatraceModel
{
    /// <summary>Gets <c>logs</c>.</summary>
    public IReadOnlyList<AnalyzerOutputLog> Logs { get; set; } = [];
}

/// <summary>An output log entry.</summary>
public sealed class AnalyzerOutputLog : DynatraceModel
{
    /// <summary>Gets <c>level</c>.</summary>
    public string? Level { get; init; }

    /// <summary>Gets <c>message</c>.</summary>
    public string? Message { get; init; }
}

/// <summary>Dimensional data of a result.</summary>
public sealed class AnalyzerDimensionalData : DynatraceModel
{
    /// <summary>Gets <c>query</c>.</summary>
    public AnalyzerDimensionalQuery? Query { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    public JsonElement? Value { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>The query behind dimensional data.</summary>
public sealed class AnalyzerDimensionalQuery : DynatraceModel
{
    /// <summary>Gets <c>expression</c>.</summary>
    public string? Expression { get; init; }

    /// <summary>Gets <c>timeframe</c>.</summary>
    public AnalyzerTimeframe? Timeframe { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>refId</c>.</summary>
    public string? RefId { get; init; }
}

namespace Dynatrace.Api.Client.Internal.Http;

/// <summary>Everything the transport needs to send one Dynatrace operation.</summary>
internal sealed class DynatraceRequest
{
    internal const string JsonAccept = "application/json";

    internal DynatraceRequest(HttpMethod method, string path, string operation)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentException.ThrowIfNullOrWhiteSpace(operation);
        Method = method;
        Path = path;
        Operation = operation;
    }

    internal HttpMethod Method { get; }

    /// <summary>Gets the relative, already escaped path, e.g. <c>api/v2/entities/HOST-1</c>.</summary>
    internal string Path { get; }

    internal string Operation { get; }

    internal QueryBuilder? Query { get; init; }

    /// <summary>Gets the content factory, called once per attempt.</summary>
    internal Func<HttpContent>? Content { get; init; }

    /// <summary>Gets the <c>Accept</c> header; <c>application/json</c> unless the operation needs another.</summary>
    internal string Accept { get; init; } = JsonAccept;

    /// <summary>Gets operation headers; they replace default headers of the same name.</summary>
    internal IReadOnlyList<KeyValuePair<string, string>> Headers { get; init; } = [];

    /// <summary>Gets a value indicating whether <c>304 Not Modified</c> counts as success (conditional downloads).</summary>
    internal bool AllowNotModified { get; init; }
}

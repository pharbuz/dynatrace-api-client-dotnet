using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Internal.Http;

/// <summary>Shorthands for building <see cref="DynatraceRequest"/> instances in sub-clients.</summary>
internal static class OperationRequest
{
    internal static DynatraceRequest Get(string path, string operation, QueryBuilder? query = null)
        => new(HttpMethod.Get, path, operation) { Query = query };

    internal static DynatraceRequest Delete(string path, string operation, QueryBuilder? query = null)
        => new(HttpMethod.Delete, path, operation) { Query = query };

    internal static DynatraceRequest WithJson<TBody>(
        HttpMethod method, string path, string operation, JsonTypeInfo<TBody> bodyType, TBody body, QueryBuilder? query = null)
        => new(method, path, operation) { Content = Contents.Json(bodyType, body), Query = query };

    /// <summary>A request whose body is a JSON object or array assembled as a JSON node.</summary>
    internal static DynatraceRequest WithNode(HttpMethod method, string path, string operation, JsonNode body, QueryBuilder? query = null)
        => new(method, path, operation) { Content = ModelBody.Content(body), Query = query };

    /// <summary>A request without a body.</summary>
    internal static DynatraceRequest Send(HttpMethod method, string path, string operation, QueryBuilder? query = null)
        => new(method, path, operation) { Query = query };
}

using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Dynatrace.Api.Client.Internal.Http;

namespace Dynatrace.Api.Client.Internal.Paging;

/// <summary>A page body as returned by the server; derived classes name the list property.</summary>
internal abstract class PageBody<T> : DynatraceModel, IDynatracePage<T>
{
    public string? NextPageKey { get; set; }

    public long? TotalCount { get; set; }

    public long? PageSize { get; set; }

    IReadOnlyList<T>? IDynatracePage<T>.Items => PageItems;

    internal abstract IReadOnlyList<T>? PageItems { get; }
}

/// <summary>A page whose items are in <c>values</c>.</summary>
internal sealed class ValuesPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Values { get; set; }

    internal override IReadOnlyList<T>? PageItems => Values;
}

/// <summary>A page whose items are in <c>states</c>.</summary>
internal sealed class StatesPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? States { get; set; }

    internal override IReadOnlyList<T>? PageItems => States;
}

/// <summary>A page whose items are in <c>extensions</c>.</summary>
internal sealed class ExtensionsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Extensions { get; set; }

    internal override IReadOnlyList<T>? PageItems => Extensions;
}

/// <summary>A page whose items are in <c>configurationsList</c>.</summary>
internal sealed class ConfigurationsListPage<T> : PageBody<T>
{
    [JsonPropertyName("configurationsList")]
    public IReadOnlyList<T>? ConfigurationsList { get; set; }

    internal override IReadOnlyList<T>? PageItems => ConfigurationsList;
}

/// <summary>A page whose items are in <c>dashboards</c>.</summary>
internal sealed class DashboardsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Dashboards { get; set; }

    internal override IReadOnlyList<T>? PageItems => Dashboards;
}

/// <summary>List operations over a JSON page body: one page, or every item of every page.</summary>
internal sealed class PagedList<TBody, T>(
    DynatraceTransport transport, string path, string operation, JsonTypeInfo<TBody> typeInfo)
    where TBody : PageBody<T>
{
    internal async Task<DynatracePage<T>> GetPageAsync(
        string? nextPageKey, Func<QueryBuilder> firstPageQuery, CancellationToken cancellationToken)
    {
        var body = await transport.GetPageAsync(path, operation, typeInfo, nextPageKey, firstPageQuery, cancellationToken)
            .ConfigureAwait(false);
        return new DynatracePage<T>(body.PageItems ?? [], body.NextPageKey, body.TotalCount, body.PageSize)
        {
            AdditionalProperties = body.AdditionalProperties,
        };
    }

    internal IAsyncEnumerable<T> ListAsync(Func<QueryBuilder> firstPageQuery, CancellationToken cancellationToken)
        => transport.ListAsync<TBody, T>(path, operation, typeInfo, firstPageQuery, cancellationToken);

    internal static QueryBuilder NoQuery() => new();
}

/// <summary>A page whose items are in <c>hosts</c>.</summary>
internal sealed class HostsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Hosts { get; set; }

    internal override IReadOnlyList<T>? PageItems => Hosts;
}

/// <summary>A page whose items are in <c>monitors</c>.</summary>
internal sealed class MonitorsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Monitors { get; set; }

    internal override IReadOnlyList<T>? PageItems => Monitors;
}

/// <summary>A page whose items are in <c>activeGates</c>.</summary>
internal sealed class ActiveGatesPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? ActiveGates { get; set; }

    internal override IReadOnlyList<T>? PageItems => ActiveGates;
}
/// <summary>A page whose items are in <c>allUpdateJobs</c>.</summary>
internal sealed class AllUpdateJobsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? AllUpdateJobs { get; set; }

    internal override IReadOnlyList<T>? PageItems => AllUpdateJobs;
}
/// <summary>A page whose items are in <c>jobs</c>.</summary>
internal sealed class JobsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Jobs { get; set; }

    internal override IReadOnlyList<T>? PageItems => Jobs;
}
/// <summary>A page whose items are in <c>previews</c>.</summary>
internal sealed class PreviewsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Previews { get; set; }

    internal override IReadOnlyList<T>? PageItems => Previews;
}
/// <summary>A page whose items are in <c>auditLogs</c>.</summary>
internal sealed class AuditLogsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? AuditLogs { get; set; }

    internal override IReadOnlyList<T>? PageItems => AuditLogs;
}
/// <summary>A page whose items are in <c>credentials</c>.</summary>
internal sealed class CredentialsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Credentials { get; set; }

    internal override IReadOnlyList<T>? PageItems => Credentials;
}
/// <summary>A page whose items are in <c>tags</c>.</summary>
internal sealed class TagsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Tags { get; set; }

    internal override IReadOnlyList<T>? PageItems => Tags;
}
/// <summary>A page whose items are in <c>events</c>.</summary>
internal sealed class EventsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Events { get; set; }

    internal override IReadOnlyList<T>? PageItems => Events;
}
/// <summary>A page whose items are in <c>eventProperties</c>.</summary>
internal sealed class EventPropertiesPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? EventProperties { get; set; }

    internal override IReadOnlyList<T>? PageItems => EventProperties;
}
/// <summary>A page whose items are in <c>eventTypeInfos</c>.</summary>
internal sealed class EventTypeInfosPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? EventTypeInfos { get; set; }

    internal override IReadOnlyList<T>? PageItems => EventTypeInfos;
}
/// <summary>A page whose items are in <c>extensionEvents</c>.</summary>
internal sealed class ExtensionEventsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? ExtensionEvents { get; set; }

    internal override IReadOnlyList<T>? PageItems => ExtensionEvents;
}
/// <summary>A page whose items are in <c>items</c>.</summary>
internal sealed class ItemsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Items { get; set; }

    internal override IReadOnlyList<T>? PageItems => Items;
}
/// <summary>A page whose items are in <c>results</c>.</summary>
internal sealed class ResultsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Results { get; set; }

    internal override IReadOnlyList<T>? PageItems => Results;
}
/// <summary>A page whose items are in <c>result</c>.</summary>
internal sealed class ResultPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Result { get; set; }

    internal override IReadOnlyList<T>? PageItems => Result;
}
/// <summary>A page whose items are in <c>metrics</c>.</summary>
internal sealed class MetricsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Metrics { get; set; }

    internal override IReadOnlyList<T>? PageItems => Metrics;
}
/// <summary>A page whose items are in <c>entities</c>.</summary>
internal sealed class EntitiesPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Entities { get; set; }

    internal override IReadOnlyList<T>? PageItems => Entities;
}
/// <summary>A page whose items are in <c>types</c>.</summary>
internal sealed class TypesPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Types { get; set; }

    internal override IReadOnlyList<T>? PageItems => Types;
}
/// <summary>A page whose items are in <c>monitoringStates</c>.</summary>
internal sealed class MonitoringStatesPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? MonitoringStates { get; set; }

    internal override IReadOnlyList<T>? PageItems => MonitoringStates;
}
/// <summary>A page whose items are in <c>networkZones</c>.</summary>
internal sealed class NetworkZonesPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? NetworkZones { get; set; }

    internal override IReadOnlyList<T>? PageItems => NetworkZones;
}
/// <summary>A page whose items are in <c>problems</c>.</summary>
internal sealed class ProblemsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Problems { get; set; }

    internal override IReadOnlyList<T>? PageItems => Problems;
}
/// <summary>A page whose items are in <c>comments</c>.</summary>
internal sealed class CommentsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Comments { get; set; }

    internal override IReadOnlyList<T>? PageItems => Comments;
}
/// <summary>A page whose items are in <c>securityProblems</c>.</summary>
internal sealed class SecurityProblemsPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? SecurityProblems { get; set; }

    internal override IReadOnlyList<T>? PageItems => SecurityProblems;
}
/// <summary>A page whose items are in <c>slo</c>.</summary>
internal sealed class SloPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? Slo { get; set; }

    internal override IReadOnlyList<T>? PageItems => Slo;
}
/// <summary>A page whose items are in <c>apiTokens</c>.</summary>
internal sealed class ApiTokensPage<T> : PageBody<T>
{
    public IReadOnlyList<T>? ApiTokens { get; set; }

    internal override IReadOnlyList<T>? PageItems => ApiTokens;
}

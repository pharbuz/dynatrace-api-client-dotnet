using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Represents a dashboard filter.</summary>
public sealed class DashboardFilter : DynatraceModel
{
    /// <summary>Gets <c>timeframe</c>.</summary>
    public string? Timeframe { get; init; }

    /// <summary>Gets <c>managementZone</c>.</summary>
    public EntityShortRepresentation? ManagementZone { get; init; }
}

/// <summary>Represents a dashboard generic tag filter.</summary>
public sealed class DashboardGenericTagFilter : DynatraceModel
{
    /// <summary>Gets <c>displayName</c>.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>entityTypes</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<string> EntityTypes { get; set; } = [];

    /// <summary>Gets <c>suggestionsFromEntityType</c>.</summary>
    public string? SuggestionsFromEntityType { get; init; }

    /// <summary>Gets <c>tagKey</c>.</summary>
    public string? TagKey { get; init; }
}

/// <summary>Represents dynamic filters.</summary>
public sealed class DynamicFilters : DynatraceModel
{
    /// <summary>Gets <c>filters</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<string> Filters { get; set; } = [];

    /// <summary>Gets <c>genericTagFilters</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<DashboardGenericTagFilter> GenericTagFilters { get; set; } = [];
}

/// <summary>Represents a dashboard metadata.</summary>
public sealed class DashboardMetadata : DynatraceModel
{
    /// <summary>Gets <c>name</c>.</summary>
    [JsonRequired]
    public string? Name { get; init; }

    /// <summary>Gets <c>shared</c>.</summary>
    public bool? Shared { get; init; }

    /// <summary>Gets <c>owner</c>.</summary>
    [JsonRequired]
    public string? Owner { get; init; }

    /// <summary>Gets <c>dashboardFilter</c>.</summary>
    public DashboardFilter? DashboardFilter { get; init; }

    /// <summary>Gets <c>dynamicFilters</c>.</summary>
    public DynamicFilters? DynamicFilters { get; init; }

    /// <summary>Gets <c>hasConsistentColors</c>.</summary>
    public bool? HasConsistentColors { get; init; }

    /// <summary>Gets <c>tags</c>.</summary>
    public IReadOnlyList<string>? Tags { get; init; }

    /// <summary>Gets <c>preset</c>.</summary>
    public bool? Preset { get; init; }

    /// <summary>Gets <c>tilesNameSize</c>.</summary>
    public string? TilesNameSize { get; init; }
}

/// <summary>Represents a dashboard.</summary>
public sealed class Dashboard : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>dashboardMetadata</c>.</summary>
    [JsonRequired]
    public DashboardMetadata? DashboardMetadata { get; init; }

    /// <summary>Gets <c>metadata</c>.</summary>
    public ConfigurationMetadata? Metadata { get; init; }

    /// <summary>Gets <c>tiles</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<Tile> Tiles { get; set; } = [];
}

/// <summary>Represents a dashboard anonymous access.</summary>
public sealed class DashboardAnonymousAccess : DynatraceModel
{
    /// <summary>Gets <c>managementZoneIds</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<string> ManagementZoneIds { get; set; } = [];

    /// <summary>Gets <c>urls</c>.</summary>
    public IReadOnlyDictionary<string, string>? Urls { get; init; }
}

/// <summary>Represents dashboard share permissions.</summary>
public sealed class DashboardSharePermissions : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>permission</c>.</summary>
    [JsonRequired]
    public string? Permission { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    [JsonRequired]
    public string? Type { get; init; }
}

/// <summary>Represents a dashboard sharing.</summary>
public sealed class DashboardSharing : DynatraceModel
{
    /// <summary>Gets <c>enabled</c>.</summary>
    public bool? Enabled { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    [JsonRequired]
    public string? Id { get; init; }

    /// <summary>Gets <c>permissions</c>.</summary>
    [JsonRequired]
    public IReadOnlyList<DashboardSharePermissions> Permissions { get; set; } = [];

    /// <summary>Gets <c>preset</c>.</summary>
    public bool? Preset { get; init; }

    /// <summary>Gets <c>publicAccess</c>.</summary>
    [JsonRequired]
    public DashboardAnonymousAccess? PublicAccess { get; init; }
}

/// <summary>Represents a dashboard stub.</summary>
public sealed class DashboardStub : DynatraceModel
{
    /// <summary>Gets <c>created</c>.</summary>
    public long? Created { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    [JsonRequired]
    public string? Id { get; init; }

    /// <summary>Gets <c>lastModified</c>.</summary>
    public long? LastModified { get; init; }

    /// <summary>Gets <c>lastViewed</c>.</summary>
    public long? LastViewed { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>owner</c>.</summary>
    public string? Owner { get; init; }

    /// <summary>Gets <c>popularity</c>.</summary>
    public long? Popularity { get; init; }
}

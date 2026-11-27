using System.Text.Json;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents a category.</summary>
public sealed class Category : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }
}

/// <summary>Represents a category list.</summary>
public sealed class CategoryList : DynatraceModel
{
    /// <summary>Gets <c>items</c>.</summary>
    public IReadOnlyList<Category> Items { get; set; } = [];
}

/// <summary>Represents an image.</summary>
public sealed class Image : DynatraceModel
{
    /// <summary>Gets <c>alt</c>.</summary>
    public string? Alt { get; init; }

    /// <summary>Gets <c>src</c>.</summary>
    public string? Src { get; init; }

    /// <summary>Gets <c>title</c>.</summary>
    public string? Title { get; init; }
}

/// <summary>Represents a description block.</summary>
public sealed class DescriptionBlock : DynatraceModel
{
    /// <summary>Gets <c>images</c>.</summary>
    public IReadOnlyList<Image>? Images { get; init; }

    /// <summary>Gets <c>source</c>.</summary>
    public string? Source { get; init; }

    /// <summary>Gets <c>sourceId</c>.</summary>
    public string? SourceId { get; init; }

    /// <summary>Gets <c>title</c>.</summary>
    public string? Title { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Represents an extension1 release.</summary>
public sealed class Extension1Release : DynatraceModel
{
    /// <summary>Gets <c>artifactSha256</c>.</summary>
    public string? ArtifactSha256 { get; init; }

    /// <summary>Gets <c>artifactTitle</c>.</summary>
    public string? ArtifactTitle { get; init; }

    /// <summary>Gets <c>releaseNotes</c>.</summary>
    public string? ReleaseNotes { get; init; }

    /// <summary>Gets <c>version</c>.</summary>
    public string? Version { get; init; }
}

/// <summary>Represents extension1 details.</summary>
public sealed class Extension1Details : DynatraceModel
{
    /// <summary>Gets <c>releases</c>.</summary>
    public IReadOnlyList<Extension1Release> Releases { get; set; } = [];
}

/// <summary>Represents an extension release.</summary>
public sealed class ExtensionRelease : DynatraceModel
{
    /// <summary>Gets <c>active</c>.</summary>
    public bool? Active { get; init; }

    /// <summary>Gets <c>artifactSha256</c>.</summary>
    public string? ArtifactSha256 { get; init; }

    /// <summary>Gets <c>assetsInfo</c>.</summary>
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>> AssetsInfo { get; set; } = [];

    /// <summary>Gets <c>configuredFeatureSets</c>.</summary>
    public IReadOnlyList<string>? ConfiguredFeatureSets { get; init; }

    /// <summary>Gets <c>dataSources</c>.</summary>
    public IReadOnlyList<string> DataSources { get; set; } = [];

    /// <summary>Gets <c>distributed</c>.</summary>
    public bool? Distributed { get; init; }

    /// <summary>Gets <c>featureSets</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? FeatureSets { get; init; }

    /// <summary>Gets <c>minClusterVersion</c>.</summary>
    public long? MinClusterVersion { get; init; }

    /// <summary>Gets <c>registered</c>.</summary>
    public bool? Registered { get; init; }

    /// <summary>Gets <c>releaseNotes</c>.</summary>
    public string? ReleaseNotes { get; init; }

    /// <summary>Gets <c>unpublished</c>.</summary>
    public bool? Unpublished { get; init; }

    /// <summary>Gets <c>unpublishedDescription</c>.</summary>
    public string? UnpublishedDescription { get; init; }

    /// <summary>Gets <c>unpublishedSeverity</c>.</summary>
    public long? UnpublishedSeverity { get; init; }

    /// <summary>Gets <c>version</c>.</summary>
    public string? Version { get; init; }
}

/// <summary>Represents extension2 details.</summary>
public sealed class Extension2Details : DynatraceModel
{
    /// <summary>Gets <c>distributed</c>.</summary>
    public bool? Distributed { get; init; }

    /// <summary>Gets <c>extensionName</c>.</summary>
    public string? ExtensionName { get; init; }

    /// <summary>Gets <c>recommendedCatalogVersion</c>.</summary>
    public string? RecommendedCatalogVersion { get; init; }

    /// <summary>Gets <c>releases</c>.</summary>
    public IReadOnlyList<ExtensionRelease> Releases { get; set; } = [];
}

/// <summary>Represents technology details.</summary>
public sealed class TechnologyDetails : DynatraceModel
{
    /// <summary>Gets <c>activationLink</c>.</summary>
    public string? ActivationLink { get; init; }
}

/// <summary>Represents a related item.</summary>
public sealed class RelatedItem : DynatraceModel
{
    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }

    /// <summary>Gets <c>externalLink</c>.</summary>
    public string? ExternalLink { get; init; }

    /// <summary>Gets <c>hasClusterLink</c>.</summary>
    public bool? HasClusterLink { get; init; }

    /// <summary>Gets <c>iconUrl</c>.</summary>
    public string? IconUrl { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Represents an item overview.</summary>
public class ItemOverview : DynatraceModel
{
    /// <summary>Gets <c>activationLink</c>.</summary>
    public string? ActivationLink { get; init; }

    /// <summary>Gets <c>artifactId</c>.</summary>
    public string? ArtifactId { get; init; }

    /// <summary>Gets <c>authorLogo</c>.</summary>
    public string? AuthorLogo { get; init; }

    /// <summary>Gets <c>authorName</c>.</summary>
    public string? AuthorName { get; init; }

    /// <summary>Gets <c>clusterCompatible</c>.</summary>
    public bool? ClusterCompatible { get; init; }

    /// <summary>Gets <c>comingSoon</c>.</summary>
    public bool? ComingSoon { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }

    /// <summary>Gets <c>documentationLink</c>.</summary>
    public string? DocumentationLink { get; init; }

    /// <summary>Gets <c>hasDescriptionBlocks</c>.</summary>
    public bool? HasDescriptionBlocks { get; init; }

    /// <summary>Gets <c>itemId</c>.</summary>
    public string? ItemId { get; init; }

    /// <summary>Gets <c>logo</c>.</summary>
    public string? Logo { get; init; }

    /// <summary>Gets <c>marketingLink</c>.</summary>
    public string? MarketingLink { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>notCompatibleReason</c>.</summary>
    public string? NotCompatibleReason { get; init; }

    /// <summary>Gets <c>tags</c>.</summary>
    public IReadOnlyList<string> Tags { get; set; } = [];

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Represents item details.</summary>
public sealed class ItemDetails : ItemOverview
{
    /// <summary>Gets <c>clusterMaxVersion</c>.</summary>
    public long? ClusterMaxVersion { get; init; }

    /// <summary>Gets <c>clusterMinVersion</c>.</summary>
    public long? ClusterMinVersion { get; init; }

    /// <summary>Gets <c>descriptionBlocks</c>.</summary>
    public IReadOnlyList<DescriptionBlock> DescriptionBlocks { get; set; } = [];

    /// <summary>Gets <c>relatedItems</c>.</summary>
    public IReadOnlyList<RelatedItem> RelatedItems { get; set; } = [];

    /// <summary>Gets <c>extension1Details</c>.</summary>
    public Extension1Details? Extension1Details { get; init; }

    /// <summary>Gets <c>extension2Details</c>.</summary>
    public Extension2Details? Extension2Details { get; init; }

    /// <summary>Gets <c>technologyDetails</c>.</summary>
    public TechnologyDetails? TechnologyDetails { get; init; }
}

/// <summary>Represents an item list.</summary>
public sealed class ItemList : DynatraceModel
{
    /// <summary>Gets <c>items</c>.</summary>
    public IReadOnlyList<ItemOverview> Items { get; set; } = [];

    /// <summary>Gets <c>nextPageKey</c>.</summary>
    public string? NextPageKey { get; init; }

    /// <summary>Gets <c>pageSize</c>.</summary>
    public long? PageSize { get; init; }

    /// <summary>Gets <c>totalCount</c>.</summary>
    public long? TotalCount { get; init; }
}


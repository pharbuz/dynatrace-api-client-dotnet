namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Represents added entity tags.</summary>
public sealed class AddedEntityTags : DynatraceModel
{
    /// <summary>Gets <c>matchedEntitiesCount</c>.</summary>
    public long? MatchedEntitiesCount { get; init; }

    /// <summary>Gets <c>appliedTags</c>.</summary>
    public IReadOnlyList<MeTag> AppliedTags { get; set; } = [];
}

/// <summary>Represents deleted entity tags.</summary>
public sealed class DeletedEntityTags : DynatraceModel
{
    /// <summary>Gets <c>matchedEntitiesCount</c>.</summary>
    public long? MatchedEntitiesCount { get; init; }
}

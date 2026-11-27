namespace Dynatrace.Api.Client.Platform.DavisCopilot;

/// <summary>The skills available to the token.</summary>
public sealed class AvailableSkillsResponse : DynatraceModel
{
    /// <summary>Gets <c>skills</c>; see <see cref="SkillTypeValues"/>.</summary>
    public IReadOnlyList<string> Skills { get; set; } = [];
}

/// <summary>A CoPilot notification.</summary>
public sealed class CopilotNotification : DynatraceModel
{
    /// <summary>Gets <c>severity</c>.</summary>
    public string? Severity { get; init; }

    /// <summary>Gets <c>notificationType</c>.</summary>
    public string? NotificationType { get; init; }

    /// <summary>Gets <c>message</c>.</summary>
    public string? Message { get; init; }
}

/// <summary>A source document.</summary>
public sealed class SourceDocument : DynatraceModel
{
    /// <summary>Gets <c>title</c>.</summary>
    public string? Title { get; init; }

    /// <summary>Gets <c>url</c>.</summary>
    public string? Url { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Response metadata.</summary>
public class CopilotMetadata : DynatraceModel
{
    /// <summary>Gets <c>notifications</c>.</summary>
    public IReadOnlyList<CopilotNotification> Notifications { get; set; } = [];
}

/// <summary>Response metadata with sources.</summary>
public sealed class MetadataWithSource : CopilotMetadata
{
    /// <summary>Gets <c>sources</c>.</summary>
    public IReadOnlyList<SourceDocument> Sources { get; set; } = [];
}

/// <summary>A conversation history item.</summary>
public sealed class ConversationHistoryItem : DynatraceModel
{
    /// <summary>Gets <c>role</c>.</summary>
    public string? Role { get; init; }

    /// <summary>Gets <c>text</c>.</summary>
    public string? Text { get; init; }

    /// <summary>Gets <c>supplementary</c>.</summary>
    public string? Supplementary { get; init; }
}

/// <summary>The conversation state.</summary>
public sealed class ConversationState : DynatraceModel
{
    /// <summary>Gets <c>version</c>.</summary>
    public string? Version { get; init; }

    /// <summary>Gets <c>conversationId</c>.</summary>
    public string? ConversationId { get; init; }

    /// <summary>Gets <c>skillName</c>.</summary>
    public string? SkillName { get; init; }

    /// <summary>Gets <c>history</c>.</summary>
    public IReadOnlyList<ConversationHistoryItem> History { get; set; } = [];
}

/// <summary>A conversation response.</summary>
public sealed class RecommenderResponse : DynatraceModel
{
    /// <summary>Gets <c>text</c>.</summary>
    public string? Text { get; init; }

    /// <summary>Gets <c>messageToken</c>.</summary>
    public string? MessageToken { get; init; }

    /// <summary>Gets <c>status</c>; see <see cref="CopilotStatusValues"/>.</summary>
    public string? Status { get; init; }

    /// <summary>Gets <c>metadata</c>.</summary>
    public MetadataWithSource? Metadata { get; init; }

    /// <summary>Gets <c>state</c>.</summary>
    public ConversationState? State { get; init; }
}

/// <summary>Document metadata.</summary>
public sealed class DocumentMetadata : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>externalId</c>.</summary>
    public string? ExternalId { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }

    /// <summary>Gets <c>version</c>.</summary>
    public string? Version { get; init; }
}

/// <summary>A search hit.</summary>
public sealed class ScoredDocument : DynatraceModel
{
    /// <summary>Gets <c>documentId</c>.</summary>
    public string? DocumentId { get; init; }

    /// <summary>Gets <c>relevanceScore</c>.</summary>
    public double? RelevanceScore { get; init; }

    /// <summary>Gets <c>documentMetadata</c>.</summary>
    public DocumentMetadata? DocumentMetadata { get; init; }
}

/// <summary>Document search results.</summary>
public sealed class DocumentSearchResponse : DynatraceModel
{
    /// <summary>Gets <c>messageToken</c>.</summary>
    public string? MessageToken { get; init; }

    /// <summary>Gets <c>status</c>.</summary>
    public string? Status { get; init; }

    /// <summary>Gets <c>results</c>.</summary>
    public IReadOnlyList<ScoredDocument> Results { get; set; } = [];
}

/// <summary>A generated DQL query.</summary>
public sealed class Nl2DqlResponse : DynatraceModel
{
    /// <summary>Gets <c>dql</c>.</summary>
    public string? Dql { get; init; }

    /// <summary>Gets <c>messageToken</c>.</summary>
    public string? MessageToken { get; init; }

    /// <summary>Gets <c>status</c>.</summary>
    public string? Status { get; init; }

    /// <summary>Gets <c>metadata</c>.</summary>
    public CopilotMetadata? Metadata { get; init; }
}

/// <summary>A DQL explanation.</summary>
public sealed class Dql2NlResponse : DynatraceModel
{
    /// <summary>Gets <c>summary</c>.</summary>
    public string? Summary { get; init; }

    /// <summary>Gets <c>explanation</c>.</summary>
    public string? Explanation { get; init; }

    /// <summary>Gets <c>messageToken</c>.</summary>
    public string? MessageToken { get; init; }

    /// <summary>Gets <c>status</c>.</summary>
    public string? Status { get; init; }

    /// <summary>Gets <c>metadata</c>.</summary>
    public CopilotMetadata? Metadata { get; init; }
}

/// <summary>CoPilot skills.</summary>
public static class SkillTypeValues
{
    /// <summary><c>conversation</c>.</summary>
    public const string Conversation = "conversation";

    /// <summary><c>nl2dql</c>.</summary>
    public const string Nl2Dql = "nl2dql";

    /// <summary><c>dql2nl</c>.</summary>
    public const string Dql2Nl = "dql2nl";

    /// <summary><c>documentSearch</c>.</summary>
    public const string DocumentSearch = "documentSearch";
}

/// <summary>CoPilot response states.</summary>
public static class CopilotStatusValues
{
    /// <summary><c>SUCCESSFUL</c>.</summary>
    public const string Successful = "SUCCESSFUL";

    /// <summary><c>SUCCESSFUL_WITH_WARNINGS</c>.</summary>
    public const string SuccessfulWithWarnings = "SUCCESSFUL_WITH_WARNINGS";

    /// <summary><c>FAILED</c>.</summary>
    public const string Failed = "FAILED";
}

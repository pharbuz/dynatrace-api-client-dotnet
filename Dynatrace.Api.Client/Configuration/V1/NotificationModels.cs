using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>A problem notification configuration; derived classes add type-specific settings.</summary>
public abstract class NotificationConfig : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>alertingProfile</c>.</summary>
    public string? AlertingProfile { get; init; }

    /// <summary>Gets <c>active</c>.</summary>
    public bool? Active { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Represents an Ansible tower notification config.</summary>
public sealed class AnsibleTowerNotificationConfig : NotificationConfig
{
    /// <summary>Gets <c>jobTemplateURL</c>.</summary>
    [JsonPropertyName("jobTemplateURL")]
    public string? JobTemplateUrl { get; init; }

    /// <summary>Gets <c>acceptAnyCertificate</c>.</summary>
    public bool? AcceptAnyCertificate { get; init; }

    /// <summary>Gets <c>username</c>.</summary>
    public string? Username { get; init; }

    /// <summary>Gets <c>password</c>.</summary>
    public string? Password { get; init; }

    /// <summary>Gets <c>jobTemplateID</c>.</summary>
    [JsonPropertyName("jobTemplateID")]
    public string? JobTemplateId { get; init; }

    /// <summary>Gets <c>customMessage</c>.</summary>
    public string? CustomMessage { get; init; }
}

/// <summary>Represents an email notification config.</summary>
public sealed class EmailNotificationConfig : NotificationConfig
{
    /// <summary>Gets <c>subject</c>.</summary>
    public string? Subject { get; init; }

    /// <summary>Gets <c>body</c>.</summary>
    public string? Body { get; init; }

    /// <summary>Gets <c>receivers</c>.</summary>
    public IReadOnlyList<string>? Receivers { get; init; }

    /// <summary>Gets <c>ccReceivers</c>.</summary>
    public IReadOnlyList<string>? CcReceivers { get; init; }

    /// <summary>Gets <c>bccReceivers</c>.</summary>
    public IReadOnlyList<string>? BccReceivers { get; init; }
}

/// <summary>Represents a HipChat notification config.</summary>
public sealed class HipChatNotificationConfig : NotificationConfig
{
    /// <summary>Gets <c>url</c>.</summary>
    public string? Url { get; init; }

    /// <summary>Gets <c>message</c>.</summary>
    public string? Message { get; init; }
}

/// <summary>Represents a Jira notification config.</summary>
public sealed class JiraNotificationConfig : NotificationConfig
{
    /// <summary>Gets <c>username</c>.</summary>
    public string? Username { get; init; }

    /// <summary>Gets <c>password</c>.</summary>
    public string? Password { get; init; }

    /// <summary>Gets <c>url</c>.</summary>
    public string? Url { get; init; }

    /// <summary>Gets <c>projectKey</c>.</summary>
    public string? ProjectKey { get; init; }

    /// <summary>Gets <c>issueType</c>.</summary>
    public string? IssueType { get; init; }

    /// <summary>Gets <c>summary</c>.</summary>
    public string? Summary { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }
}

/// <summary>Represents an OpsGenie notification config.</summary>
public sealed class OpsGenieNotificationConfig : NotificationConfig
{
    /// <summary>Gets <c>apiKey</c>.</summary>
    public string? ApiKey { get; init; }

    /// <summary>Gets <c>domain</c>.</summary>
    public string? Domain { get; init; }

    /// <summary>Gets <c>message</c>.</summary>
    public string? Message { get; init; }
}

/// <summary>Represents a PagerDuty notification config.</summary>
public sealed class PagerDutyNotificationConfig : NotificationConfig
{
    /// <summary>Gets <c>account</c>.</summary>
    public string? Account { get; init; }

    /// <summary>Gets <c>serviceApiKey</c>.</summary>
    public string? ServiceApiKey { get; init; }

    /// <summary>Gets <c>serviceName</c>.</summary>
    public string? ServiceName { get; init; }
}

/// <summary>Represents a ServiceNow notification config.</summary>
public sealed class ServiceNowNotificationConfig : NotificationConfig
{
    /// <summary>Gets <c>instanceName</c>.</summary>
    public string? InstanceName { get; init; }

    /// <summary>Gets <c>url</c>.</summary>
    public string? Url { get; init; }

    /// <summary>Gets <c>username</c>.</summary>
    public string? Username { get; init; }

    /// <summary>Gets <c>password</c>.</summary>
    public string? Password { get; init; }

    /// <summary>Gets <c>message</c>.</summary>
    public string? Message { get; init; }

    /// <summary>Gets <c>sendIncidents</c>.</summary>
    public bool? SendIncidents { get; init; }

    /// <summary>Gets <c>sendEvents</c>.</summary>
    public bool? SendEvents { get; init; }
}

/// <summary>Represents a Slack notification config.</summary>
public sealed class SlackNotificationConfig : NotificationConfig
{
    /// <summary>Gets <c>url</c>.</summary>
    public string? Url { get; init; }

    /// <summary>Gets <c>channel</c>.</summary>
    public string? Channel { get; init; }

    /// <summary>Gets <c>title</c>.</summary>
    public string? Title { get; init; }
}

/// <summary>Represents a Trello notification config.</summary>
public sealed class TrelloNotificationConfig : NotificationConfig
{
    /// <summary>Gets <c>applicationKey</c>.</summary>
    public string? ApplicationKey { get; init; }

    /// <summary>Gets <c>authorizationToken</c>.</summary>
    public string? AuthorizationToken { get; init; }

    /// <summary>Gets <c>boardId</c>.</summary>
    public string? BoardId { get; init; }

    /// <summary>Gets <c>listId</c>.</summary>
    public string? ListId { get; init; }

    /// <summary>Gets <c>resolvedListId</c>.</summary>
    public string? ResolvedListId { get; init; }

    /// <summary>Gets <c>text</c>.</summary>
    public string? Text { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }
}

/// <summary>Represents a VictorOps notification config.</summary>
public sealed class VictorOpsNotificationConfig : NotificationConfig
{
    /// <summary>Gets <c>apiKey</c>.</summary>
    public string? ApiKey { get; init; }

    /// <summary>Gets <c>routingKey</c>.</summary>
    public string? RoutingKey { get; init; }

    /// <summary>Gets <c>message</c>.</summary>
    public string? Message { get; init; }
}

/// <summary>Represents an HTTP header.</summary>
public sealed class HttpHeader : DynatraceModel
{
    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    public string? Value { get; init; }
}

/// <summary>Represents a webhook notification config.</summary>
public sealed class WebHookNotificationConfig : NotificationConfig
{
    /// <summary>Gets <c>url</c>.</summary>
    public string? Url { get; init; }

    /// <summary>Gets <c>acceptAnyCertificate</c>.</summary>
    public bool? AcceptAnyCertificate { get; init; }

    /// <summary>Gets <c>payload</c>.</summary>
    public string? Payload { get; init; }

    /// <summary>Gets <c>headers</c>.</summary>
    public IReadOnlyList<HttpHeader>? Headers { get; init; }

    /// <summary>Gets <c>notifyEventMergesEnabled</c>.</summary>
    public bool? NotifyEventMergesEnabled { get; init; }
}

/// <summary>Represents an xMatters notification config.</summary>
public sealed class XMattersNotificationConfig : NotificationConfig
{
    /// <summary>Gets <c>url</c>.</summary>
    public string? Url { get; init; }

    /// <summary>Gets <c>acceptAnyCertificate</c>.</summary>
    public bool? AcceptAnyCertificate { get; init; }

    /// <summary>Gets <c>headers</c>.</summary>
    public IReadOnlyList<HttpHeader>? Headers { get; init; }

    /// <summary>Gets <c>payload</c>.</summary>
    public string? Payload { get; init; }
}

/// <summary>A notification configuration in a list.</summary>
public sealed class NotificationConfigStub : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }

    /// <summary>Gets <c>type</c>; see <see cref="NotificationConfigTypeValues"/>.</summary>
    public string? Type { get; init; }
}

/// <summary>A notification configuration whose type has no dedicated class.</summary>
public sealed class GenericNotificationConfig : NotificationConfig
{
}

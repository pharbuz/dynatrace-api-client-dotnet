using System.Text.Json;
using Dynatrace.Api.Client.Platform.AppEngine;
using Dynatrace.Api.Client.Platform.Davis;
using Dynatrace.Api.Client.Platform.DavisCopilot;
using Dynatrace.Api.Client.Platform.Grail;

namespace Dynatrace.Api.Client.Internal.Serialization;

/// <summary>Source-generated JSON metadata for the Platform APIs (options per decision D-06).</summary>
[System.Text.Json.Serialization.JsonSourceGenerationOptions(
    PropertyNamingPolicy = System.Text.Json.Serialization.JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
    AllowOutOfOrderMetadataProperties = true,
    GenerationMode = System.Text.Json.Serialization.JsonSourceGenerationMode.Metadata,
    Converters = [typeof(DqlNodeJsonConverter)])]
[System.Text.Json.Serialization.JsonSerializable(typeof(JsonElement))]
[System.Text.Json.Serialization.JsonSerializable(typeof(AppInfoList))]
[System.Text.Json.Serialization.JsonSerializable(typeof(AppStub))]
[System.Text.Json.Serialization.JsonSerializable(typeof(SearchAppActionList))]
[System.Text.Json.Serialization.JsonSerializable(typeof(AppInfo))]
[System.Text.Json.Serialization.JsonSerializable(typeof(AppDefaultCsp))]
[System.Text.Json.Serialization.JsonSerializable(typeof(AnalyzerExecuteResult))]
[System.Text.Json.Serialization.JsonSerializable(typeof(AnalyzerPollResult))]
[System.Text.Json.Serialization.JsonSerializable(typeof(AvailableSkillsResponse))]
[System.Text.Json.Serialization.JsonSerializable(typeof(RecommenderResponse))]
[System.Text.Json.Serialization.JsonSerializable(typeof(DocumentSearchResponse))]
[System.Text.Json.Serialization.JsonSerializable(typeof(Dql2NlResponse))]
[System.Text.Json.Serialization.JsonSerializable(typeof(Nl2DqlResponse))]
[System.Text.Json.Serialization.JsonSerializable(typeof(AutocompleteResponse))]
[System.Text.Json.Serialization.JsonSerializable(typeof(VerifyResponse))]
[System.Text.Json.Serialization.JsonSerializable(typeof(DQLNode))]
[System.Text.Json.Serialization.JsonSerializable(typeof(DQLTerminalNode))]
[System.Text.Json.Serialization.JsonSerializable(typeof(DQLContainerNode))]
[System.Text.Json.Serialization.JsonSerializable(typeof(DQLAlternativeNode))]
[System.Text.Json.Serialization.JsonSerializable(typeof(GenericDqlNode))]
[System.Text.Json.Serialization.JsonSerializable(typeof(QueryStartResponse))]
[System.Text.Json.Serialization.JsonSerializable(typeof(QueryPollResponse))]
internal sealed partial class PlatformJsonContext : System.Text.Json.Serialization.JsonSerializerContext;

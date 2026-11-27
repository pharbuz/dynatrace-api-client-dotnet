using System.Text.Json.Serialization;
using Dynatrace.Api.Client.Internal.Paging;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Tests.Core;

public sealed class TimestampModel
{
    [JsonConverter(typeof(UnixMillisecondsConverter))]
    public DateTimeOffset Required { get; init; }

    [JsonConverter(typeof(NullableUnixMillisecondsConverter))]
    public DateTimeOffset? Optional { get; init; }

    [JsonConverter(typeof(IsoTimestampConverter))]
    public DateTimeOffset Iso { get; init; }
}

internal sealed class StringPage : IDynatracePage<string>
{
    [JsonPropertyName("values")]
    public IReadOnlyList<string>? Items { get; init; }

    public string? NextPageKey { get; init; }

    public long? TotalCount { get; init; }
}

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(TimestampModel))]
[JsonSerializable(typeof(StringPage))]
[JsonSerializable(typeof(DynatraceTime))]
[JsonSerializable(typeof(IReadOnlyList<string>))]
internal sealed partial class TestJsonContext : JsonSerializerContext;

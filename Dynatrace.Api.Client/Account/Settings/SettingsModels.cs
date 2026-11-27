namespace Dynatrace.Api.Client.Account.Settings;

/// <summary>A page of cost centers or products.</summary>
public sealed class FieldValuesPage : DynatraceModel
{
    /// <summary>Gets the values.</summary>
    public IReadOnlyList<FieldValue> Records { get; set; } = [];

    /// <summary>Gets a value indicating whether another page exists.</summary>
    public bool? HasNextPage { get; init; }
}

/// <summary>A cost center or product.</summary>
public sealed class FieldValue : DynatraceModel
{
    /// <summary>Gets the key.</summary>
    public string? Key { get; init; }
}

/// <summary>Cost centers or products to add or set.</summary>
public sealed class FieldValuesRequest
{
    /// <summary>Initializes a request from keys.</summary>
    /// <param name="keys">The keys.</param>
    public FieldValuesRequest(IEnumerable<string> keys)
    {
        ArgumentNullException.ThrowIfNull(keys);
        Keys = [.. keys];
    }

    /// <summary>Gets the keys; each is sent as <c>{"key": …}</c>.</summary>
    public IReadOnlyList<string> Keys { get; }
}

internal sealed class FieldValuesBody
{
    public IReadOnlyList<FieldValueBody> Values { get; set; } = [];
}

internal sealed class FieldValueBody
{
    public string? Key { get; init; }
}

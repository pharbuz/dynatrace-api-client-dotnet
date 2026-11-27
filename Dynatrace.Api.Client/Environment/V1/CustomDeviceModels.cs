namespace Dynatrace.Api.Client.Environment.V1;

/// <summary>
/// A custom device and its metric data to push. Build it, add data with
/// <see cref="AddAbsolute"/>, then send it with <see cref="CustomDevicesClient.PushAsync"/>.
/// </summary>
public sealed class CustomDevicePushMessage
{
    /// <summary>Initializes a message for <paramref name="deviceId"/>.</summary>
    /// <param name="deviceId">The custom device identifier, used in the request path.</param>
    public CustomDevicePushMessage(string deviceId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(deviceId);
        DeviceId = deviceId;
    }

    /// <summary>Gets the custom device identifier.</summary>
    public string DeviceId { get; }

    /// <summary>Gets or sets <c>displayName</c>.</summary>
    public string? DisplayName { get; set; }

    /// <summary>Gets or sets <c>group</c>.</summary>
    public string? Group { get; set; }

    /// <summary>Gets or sets <c>ipAddresses</c>.</summary>
    public IReadOnlyList<string>? IpAddresses { get; set; }

    /// <summary>Gets or sets <c>listenPorts</c>.</summary>
    public IReadOnlyList<int>? ListenPorts { get; set; }

    /// <summary>Gets or sets the technology, sent as <c>type</c>.</summary>
    public string? Technology { get; set; }

    /// <summary>Gets or sets <c>favicon</c>.</summary>
    public string? Favicon { get; set; }

    /// <summary>Gets or sets <c>configUrl</c>.</summary>
    public string? ConfigUrl { get; set; }

    /// <summary>Gets or sets <c>properties</c>.</summary>
    public IReadOnlyDictionary<string, string>? Properties { get; set; }

    /// <summary>Gets or sets <c>tags</c>.</summary>
    public IReadOnlyList<string>? Tags { get; set; }

    /// <summary>Gets or sets <c>hostNames</c>.</summary>
    public IReadOnlyList<string>? HostNames { get; set; }

    /// <summary>Gets the metric series; <c>series</c> is sent only when it has entries.</summary>
    public CustomDeviceSeries Series { get; } = [];

    /// <summary>Adds an absolute data point.</summary>
    /// <param name="key">The timeseries identifier.</param>
    /// <param name="value">The value.</param>
    /// <param name="timestamp">The time of the value; now when <see langword="null"/>.</param>
    /// <param name="dimensions">The dimensions of the series.</param>
    public void AddAbsolute(string key, double value, DateTimeOffset? timestamp = null, IReadOnlyDictionary<string, string>? dimensions = null)
        => Series.Add(new EntityTimeseriesData(key, [new DataPoint(value, timestamp ?? DateTimeOffset.UtcNow)], dimensions));
}

/// <summary>One series of a custom device push.</summary>
public sealed class EntityTimeseriesData
{
    /// <summary>Initializes a series.</summary>
    /// <param name="timeseriesId">The timeseries identifier (<c>timeseriesId</c>).</param>
    /// <param name="dataPoints">The data points, sent as <c>[[epochMilliseconds, value], …]</c>.</param>
    /// <param name="dimensions">The dimensions (<c>dimensions</c>).</param>
    public EntityTimeseriesData(string timeseriesId, IEnumerable<DataPoint> dataPoints, IReadOnlyDictionary<string, string>? dimensions = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(timeseriesId);
        ArgumentNullException.ThrowIfNull(dataPoints);
        TimeseriesId = timeseriesId;
        DataPoints = [.. dataPoints];
        Dimensions = dimensions;
    }

    /// <summary>Gets the timeseries identifier.</summary>
    public string TimeseriesId { get; }

    /// <summary>Gets the data points.</summary>
    public IList<DataPoint> DataPoints { get; }

    /// <summary>Gets the dimensions.</summary>
    public IReadOnlyDictionary<string, string>? Dimensions { get; }
}

/// <summary>A value at a time.</summary>
/// <param name="Value">The value.</param>
/// <param name="Timestamp">The time; sent as whole epoch milliseconds.</param>
public readonly record struct DataPoint(double Value, DateTimeOffset Timestamp);

/// <summary>
/// The series of a custom device push: <c>Add</c> appends the data points of a series
/// whose identifier and dimensions equal an existing one to that series instead of adding a new one.
/// </summary>
public sealed class CustomDeviceSeries : System.Collections.ObjectModel.Collection<EntityTimeseriesData>
{
    /// <summary>Merges <paramref name="item"/> into an equal series or adds it.</summary>
    /// <param name="index">The position for a new series.</param>
    /// <param name="item">The series.</param>
    protected override void InsertItem(int index, EntityTimeseriesData item)
    {
        ArgumentNullException.ThrowIfNull(item);
        foreach (var existing in this)
        {
            if (existing.TimeseriesId == item.TimeseriesId && DimensionsEqual(existing.Dimensions, item.Dimensions))
            {
                foreach (var point in item.DataPoints)
                {
                    existing.DataPoints.Add(point);
                }

                return;
            }
        }

        base.InsertItem(index, item);
    }

    private static bool DimensionsEqual(IReadOnlyDictionary<string, string>? left, IReadOnlyDictionary<string, string>? right)
    {
        if (left is null || right is null)
        {
            return left is null && right is null;
        }

        return left.Count == right.Count
            && left.All(pair => right.TryGetValue(pair.Key, out var value) && string.Equals(value, pair.Value, StringComparison.Ordinal));
    }
}

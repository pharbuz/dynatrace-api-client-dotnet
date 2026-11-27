using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Represents tile bounds.</summary>
public sealed class TileBounds : DynatraceModel
{
    /// <summary>Gets <c>height</c>.</summary>
    public long? Height { get; init; }

    /// <summary>Gets <c>left</c>.</summary>
    public long? Left { get; init; }

    /// <summary>Gets <c>top</c>.</summary>
    public long? Top { get; init; }

    /// <summary>Gets <c>width</c>.</summary>
    public long? Width { get; init; }
}

/// <summary>Represents a tile filter.</summary>
public sealed class TileFilter : DynatraceModel
{
    /// <summary>Gets <c>managementZone</c>.</summary>
    public EntityShortRepresentation? ManagementZone { get; init; }

    /// <summary>Gets <c>timeframe</c>.</summary>
    public string? Timeframe { get; init; }
}

/// <summary>Represents a tile.</summary>
public abstract class Tile : DynatraceModel
{
    /// <summary>Gets <c>tileType</c>; see <see cref="TileTypeValues"/>. Decides the concrete tile class.</summary>
    public string? TileType { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>configured</c>.</summary>
    public bool? Configured { get; init; }

    /// <summary>Gets <c>isAutoRefreshDisabled</c>.</summary>
    public bool? IsAutoRefreshDisabled { get; init; }

    /// <summary>Gets <c>nameSize</c>.</summary>
    public string? NameSize { get; init; }

    /// <summary>Gets <c>bounds</c>.</summary>
    public TileBounds? Bounds { get; init; }

    /// <summary>Gets <c>tileFilter</c>.</summary>
    public TileFilter? TileFilter { get; init; }
}

/// <summary>Represents a custom charting item metadata config.</summary>
public sealed class CustomChartingItemMetadataConfig : DynatraceModel
{
    /// <summary>Gets <c>customColor</c>.</summary>
    public string? CustomColor { get; init; }

    /// <summary>Gets <c>lastModified</c>.</summary>
    public long? LastModified { get; init; }
}

/// <summary>Represents a custom filter chart series dimension config.</summary>
public sealed class CustomFilterChartSeriesDimensionConfig : DynatraceModel
{
    /// <summary>Gets <c>entityDimension</c>.</summary>
    public bool? EntityDimension { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets <c>values</c>.</summary>
    public IReadOnlyList<string>? Values { get; init; }
}

/// <summary>Represents a custom filter chart series config.</summary>
public sealed class CustomFilterChartSeriesConfig : DynatraceModel
{
    /// <summary>Gets <c>aggregation</c>.</summary>
    public string? Aggregation { get; init; }

    /// <summary>Gets <c>aggregationRate</c>.</summary>
    public string? AggregationRate { get; init; }

    /// <summary>Gets <c>dimensions</c>.</summary>
    public IReadOnlyList<CustomFilterChartSeriesDimensionConfig>? Dimensions { get; init; }

    /// <summary>Gets <c>entityType</c>.</summary>
    public string? EntityType { get; init; }

    /// <summary>Gets <c>metric</c>.</summary>
    public string? Metric { get; init; }

    /// <summary>Gets <c>percentile</c>.</summary>
    public long? Percentile { get; init; }

    /// <summary>Gets <c>sortAscending</c>.</summary>
    public bool? SortAscending { get; init; }

    /// <summary>Gets <c>sortColumn</c>.</summary>
    public bool? SortColumn { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Represents a custom filter chart config.</summary>
public sealed class CustomFilterChartConfig : DynatraceModel
{
    /// <summary>Gets <c>axisLimits</c>.</summary>
    public IReadOnlyDictionary<string, double>? AxisLimits { get; init; }

    /// <summary>Gets <c>leftAxisCustomUnit</c>.</summary>
    public string? LeftAxisCustomUnit { get; init; }

    /// <summary>Gets <c>legendShown</c>.</summary>
    public bool? LegendShown { get; init; }

    /// <summary>Gets <c>resultMetadata</c>.</summary>
    public IReadOnlyDictionary<string, CustomChartingItemMetadataConfig>? ResultMetadata { get; init; }

    /// <summary>Gets <c>rightAxisCustomUnit</c>.</summary>
    public string? RightAxisCustomUnit { get; init; }

    /// <summary>Gets <c>series</c>.</summary>
    public IReadOnlyList<CustomFilterChartSeriesConfig>? Series { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Represents a custom filter config.</summary>
public sealed class CustomFilterConfig : DynatraceModel
{
    /// <summary>Gets <c>chartConfig</c>.</summary>
    public CustomFilterChartConfig? ChartConfig { get; init; }

    /// <summary>Gets <c>customName</c>.</summary>
    public string? CustomName { get; init; }

    /// <summary>Gets <c>defaultName</c>.</summary>
    public string? DefaultName { get; init; }

    /// <summary>Gets <c>filtersPerEntityType</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? FiltersPerEntityType { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Represents a dexp filter criterion.</summary>
public sealed class DexpFilterCriterion : DynatraceModel
{
    /// <summary>Gets <c>evaluator</c>.</summary>
    public string? Evaluator { get; init; }

    /// <summary>Gets <c>matchExactly</c>.</summary>
    public bool? MatchExactly { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    public string? Value { get; init; }
}

/// <summary>Represents a dexp filter relationship.</summary>
public sealed class DexpFilterRelationship : DynatraceModel
{
    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>targetEntity</c>.</summary>
    public string? TargetEntity { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Represents a data explorer filter.</summary>
public sealed class DataExplorerFilter : DynatraceModel
{
    /// <summary>Gets <c>criteria</c>.</summary>
    public IReadOnlyList<DexpFilterCriterion>? Criteria { get; init; }

    /// <summary>Gets <c>entityAttribute</c>.</summary>
    public string? EntityAttribute { get; init; }

    /// <summary>Gets <c>filter</c>.</summary>
    public string? Filter { get; init; }

    /// <summary>Gets <c>filterOperator</c>.</summary>
    public string? FilterOperator { get; init; }

    /// <summary>Gets <c>filterType</c>.</summary>
    public string? FilterType { get; init; }

    /// <summary>Gets <c>globalEntity</c>.</summary>
    public string? GlobalEntity { get; init; }

    /// <summary>Gets <c>nestedFilters</c>.</summary>
    public IReadOnlyList<DataExplorerFilter>? NestedFilters { get; init; }

    /// <summary>Gets <c>relationship</c>.</summary>
    public DexpFilterRelationship? Relationship { get; init; }
}

/// <summary>Represents a data explorer time shift.</summary>
public sealed class DataExplorerTimeShift : DynatraceModel
{
    /// <summary>Gets <c>factor</c>.</summary>
    public long? Factor { get; init; }

    /// <summary>Gets <c>unit</c>.</summary>
    public string? Unit { get; init; }
}

/// <summary>Represents a data explorer query.</summary>
public sealed class DataExplorerQuery : DynatraceModel
{
    /// <summary>Gets <c>defaultValue</c>.</summary>
    public double? DefaultValue { get; init; }

    /// <summary>Gets <c>enabled</c>.</summary>
    public bool? Enabled { get; init; }

    /// <summary>Gets <c>filterBy</c>.</summary>
    public DataExplorerFilter? FilterBy { get; init; }

    /// <summary>Gets <c>foldTransformation</c>.</summary>
    public string? FoldTransformation { get; init; }

    /// <summary>Gets <c>generatedMetricSelector</c>.</summary>
    public string? GeneratedMetricSelector { get; init; }

    /// <summary>Gets <c>histogram</c>.</summary>
    public bool? Histogram { get; init; }

    /// <summary>Gets <c>id</c>.</summary>
    public string? Id { get; init; }

    /// <summary>Gets <c>limit</c>.</summary>
    public long? Limit { get; init; }

    /// <summary>Gets <c>metric</c>.</summary>
    public string? Metric { get; init; }

    /// <summary>Gets <c>metricSelector</c>.</summary>
    public string? MetricSelector { get; init; }

    /// <summary>Gets <c>rate</c>.</summary>
    public string? Rate { get; init; }

    /// <summary>Gets <c>sortBy</c>.</summary>
    public string? SortBy { get; init; }

    /// <summary>Gets <c>sortByDimension</c>.</summary>
    public string? SortByDimension { get; init; }

    /// <summary>Gets <c>spaceAggregation</c>.</summary>
    public string? SpaceAggregation { get; init; }

    /// <summary>Gets <c>splitBy</c>.</summary>
    public IReadOnlyList<string>? SplitBy { get; init; }

    /// <summary>Gets <c>timeAggregation</c>.</summary>
    public string? TimeAggregation { get; init; }

    /// <summary>Gets <c>timeShift</c>.</summary>
    public DataExplorerTimeShift? TimeShift { get; init; }
}

/// <summary>Represents data explorer query settings.</summary>
public sealed class DataExplorerQuerySettings : DynatraceModel
{
    /// <summary>Gets <c>foldAggregation</c>.</summary>
    public string? FoldAggregation { get; init; }

    /// <summary>Gets <c>foldTransformation</c>.</summary>
    public string? FoldTransformation { get; init; }

    /// <summary>Gets <c>globalLimitQueryId</c>.</summary>
    public string? GlobalLimitQueryId { get; init; }

    /// <summary>Gets <c>resolution</c>.</summary>
    public string? Resolution { get; init; }
}

/// <summary>Represents an axis.</summary>
public class Axis : DynatraceModel
{
    /// <summary>Gets <c>displayName</c>.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets <c>visible</c>.</summary>
    public bool? Visible { get; init; }
}

/// <summary>Represents a y axis.</summary>
public sealed class YAxis : Axis
{
    /// <summary>Gets <c>defaultAxis</c>.</summary>
    public bool? DefaultAxis { get; init; }

    /// <summary>Gets <c>max</c>.</summary>
    public string? Max { get; init; }

    /// <summary>Gets <c>min</c>.</summary>
    public string? Min { get; init; }

    /// <summary>Gets <c>position</c>.</summary>
    public string? Position { get; init; }

    /// <summary>Gets <c>queryIds</c>.</summary>
    public IReadOnlyList<string>? QueryIds { get; init; }
}

/// <summary>Represents axes.</summary>
public sealed class Axes : DynatraceModel
{
    /// <summary>Gets <c>xAxis</c>.</summary>
    public Axis? XAxis { get; init; }

    /// <summary>Gets <c>yAxes</c>.</summary>
    public IReadOnlyList<YAxis>? YAxes { get; init; }
}

/// <summary>Represents a visualization threshold rule.</summary>
public sealed class VisualizationThresholdRule : DynatraceModel
{
    /// <summary>Gets <c>color</c>.</summary>
    public string? Color { get; init; }

    /// <summary>Gets <c>value</c>.</summary>
    public double? Value { get; init; }
}

/// <summary>Represents a visualization threshold.</summary>
public sealed class VisualizationThreshold : DynatraceModel
{
    /// <summary>Gets <c>axisTarget</c>.</summary>
    public string? AxisTarget { get; init; }

    /// <summary>Gets <c>columnId</c>.</summary>
    public string? ColumnId { get; init; }

    /// <summary>Gets <c>queryId</c>.</summary>
    public string? QueryId { get; init; }

    /// <summary>Gets <c>rules</c>.</summary>
    public IReadOnlyList<VisualizationThresholdRule>? Rules { get; init; }

    /// <summary>Gets <c>visible</c>.</summary>
    public bool? Visible { get; init; }
}

/// <summary>Represents visualization global properties.</summary>
public sealed class VisualizationGlobalProperties : DynatraceModel
{
    /// <summary>Gets <c>hasTrendline</c>.</summary>
    public bool? HasTrendline { get; init; }

    /// <summary>Gets <c>hideLegend</c>.</summary>
    public bool? HideLegend { get; init; }

    /// <summary>Gets <c>seriesType</c>.</summary>
    public string? SeriesType { get; init; }

    /// <summary>Gets <c>theme</c>.</summary>
    public string? Theme { get; init; }

    /// <summary>Gets <c>threshold</c>.</summary>
    public VisualizationThreshold? Threshold { get; init; }
}

/// <summary>Represents graph chart settings.</summary>
public sealed class GraphChartSettings : DynatraceModel
{
    /// <summary>Gets <c>connectNulls</c>.</summary>
    public bool? ConnectNulls { get; init; }
}

/// <summary>Represents heatmap settings.</summary>
public sealed class HeatmapSettings : DynatraceModel
{
    /// <summary>Gets <c>showLabels</c>.</summary>
    public bool? ShowLabels { get; init; }

    /// <summary>Gets <c>xAxisBuckets</c>.</summary>
    public long? XAxisBuckets { get; init; }

    /// <summary>Gets <c>yAxis</c>.</summary>
    public string? YAxis { get; init; }

    /// <summary>Gets <c>yAxisBuckets</c>.</summary>
    public long? YAxisBuckets { get; init; }
}

/// <summary>Represents honeycomb settings.</summary>
public sealed class HoneycombSettings : DynatraceModel
{
    /// <summary>Gets <c>showHive</c>.</summary>
    public bool? ShowHive { get; init; }

    /// <summary>Gets <c>showLabels</c>.</summary>
    public bool? ShowLabels { get; init; }

    /// <summary>Gets <c>showLegend</c>.</summary>
    public bool? ShowLegend { get; init; }
}

/// <summary>Represents visualization properties.</summary>
public sealed class VisualizationProperties : DynatraceModel
{
    /// <summary>Gets <c>alias</c>.</summary>
    public string? Alias { get; init; }

    /// <summary>Gets <c>color</c>.</summary>
    public string? Color { get; init; }

    /// <summary>Gets <c>seriesType</c>.</summary>
    public string? SeriesType { get; init; }
}

/// <summary>Represents a visualization serie override.</summary>
public sealed class VisualizationSerieOverride : DynatraceModel
{
    /// <summary>Gets <c>color</c>.</summary>
    public string? Color { get; init; }

    /// <summary>Gets <c>name</c>.</summary>
    public string? Name { get; init; }
}

/// <summary>Represents a visualization rule.</summary>
public sealed class VisualizationRule : DynatraceModel
{
    /// <summary>Gets <c>matcher</c>.</summary>
    public string? Matcher { get; init; }

    /// <summary>Gets <c>properties</c>.</summary>
    public VisualizationProperties? Properties { get; init; }

    /// <summary>Gets <c>seriesOverrides</c>.</summary>
    public IReadOnlyList<VisualizationSerieOverride>? SeriesOverrides { get; init; }

    /// <summary>Gets <c>unitTransform</c>.</summary>
    public string? UnitTransform { get; init; }

    /// <summary>Gets <c>valueFormat</c>.</summary>
    public string? ValueFormat { get; init; }
}

/// <summary>Represents single value settings.</summary>
public sealed class SingleValueSettings : DynatraceModel
{
    /// <summary>Gets <c>linkTileColorToThreshold</c>.</summary>
    public bool? LinkTileColorToThreshold { get; init; }

    /// <summary>Gets <c>showSparkLine</c>.</summary>
    public bool? ShowSparkLine { get; init; }

    /// <summary>Gets <c>showTrend</c>.</summary>
    public bool? ShowTrend { get; init; }
}

/// <summary>Represents table settings.</summary>
public sealed class TableSettings : DynatraceModel
{
    /// <summary>Gets <c>hiddenColumns</c>.</summary>
    public IReadOnlyList<string>? HiddenColumns { get; init; }

    /// <summary>Gets <c>isThresholdBackgroundAppliedToCell</c>.</summary>
    public bool? IsThresholdBackgroundAppliedToCell { get; init; }
}

/// <summary>Represents a visualization configuration.</summary>
public sealed class VisualizationConfiguration : DynatraceModel
{
    /// <summary>Gets <c>axes</c>.</summary>
    public Axes? Axes { get; init; }

    /// <summary>Gets <c>global</c>.</summary>
    [JsonPropertyName("global")]
    public VisualizationGlobalProperties? GlobalProperties { get; init; }

    /// <summary>Gets <c>graphChartSettings</c>.</summary>
    public GraphChartSettings? GraphChartSettings { get; init; }

    /// <summary>Gets <c>heatmapSettings</c>.</summary>
    public HeatmapSettings? HeatmapSettings { get; init; }

    /// <summary>Gets <c>honeycombSettings</c>.</summary>
    public HoneycombSettings? HoneycombSettings { get; init; }

    /// <summary>Gets <c>rules</c>.</summary>
    public IReadOnlyList<VisualizationRule>? Rules { get; init; }

    /// <summary>Gets <c>singleValueSettings</c>.</summary>
    public SingleValueSettings? SingleValueSettings { get; init; }

    /// <summary>Gets <c>tableSettings</c>.</summary>
    public TableSettings? TableSettings { get; init; }

    /// <summary>Gets <c>thresholds</c>.</summary>
    public IReadOnlyList<VisualizationThreshold>? Thresholds { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }
}

/// <summary>Represents a user session query tile configuration.</summary>
public sealed class UserSessionQueryTileConfiguration : DynatraceModel
{
    /// <summary>Gets <c>hasAxisBucketing</c>.</summary>
    public bool? HasAxisBucketing { get; init; }
}

/// <summary>Represents an assigned entities tile.</summary>
public class AssignedEntitiesTile : Tile
{
    /// <summary>Gets <c>assignedEntities</c>.</summary>
    public IReadOnlyList<string>? AssignedEntities { get; init; }
}

/// <summary>Represents an assigned entities with metric tile.</summary>
public sealed class AssignedEntitiesWithMetricTile : AssignedEntitiesTile
{
    /// <summary>Gets <c>metric</c>.</summary>
    public string? Metric { get; init; }
}

/// <summary>Represents a custom charting tile.</summary>
public sealed class CustomChartingTile : Tile
{
    /// <summary>Gets <c>filterConfig</c>.</summary>
    public CustomFilterConfig? FilterConfig { get; init; }
}

/// <summary>Represents a data explorer tile.</summary>
public sealed class DataExplorerTile : Tile
{
    /// <summary>Gets <c>customName</c>.</summary>
    public string? CustomName { get; init; }

    /// <summary>Gets <c>metricExpressions</c>.</summary>
    public IReadOnlyList<string>? MetricExpressions { get; init; }

    /// <summary>Gets <c>queries</c>.</summary>
    public IReadOnlyList<DataExplorerQuery>? Queries { get; init; }

    /// <summary>Gets <c>queriesSettings</c>.</summary>
    public DataExplorerQuerySettings? QueriesSettings { get; init; }

    /// <summary>Gets <c>visualConfig</c>.</summary>
    public VisualizationConfiguration? VisualConfig { get; init; }
}

/// <summary>Represents a filterable entity tile.</summary>
public sealed class FilterableEntityTile : Tile
{
    /// <summary>Gets <c>chartVisible</c>.</summary>
    public bool? ChartVisible { get; init; }

    /// <summary>Gets <c>filterConfig</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? FilterConfig { get; init; }
}

/// <summary>Represents an image tile.</summary>
public sealed class ImageTile : Tile
{
    /// <summary>Gets <c>image</c>.</summary>
    public string? Image { get; init; }
}

/// <summary>Represents a markdown tile.</summary>
public sealed class MarkdownTile : Tile
{
    /// <summary>Gets <c>markdown</c>.</summary>
    public string? Markdown { get; init; }
}

/// <summary>Represents a problem tile.</summary>
public sealed class ProblemTile : Tile
{
    /// <summary>Gets <c>entitySelector</c>.</summary>
    public string? EntitySelector { get; init; }

    /// <summary>Gets <c>problemSelector</c>.</summary>
    public string? ProblemSelector { get; init; }

    /// <summary>Gets <c>useBackgroundColor</c>.</summary>
    public bool? UseBackgroundColor { get; init; }
}

/// <summary>Represents a scalable list tile.</summary>
public sealed class ScalableListTile : Tile
{
    /// <summary>Gets <c>chartVisible</c>.</summary>
    public bool? ChartVisible { get; init; }

    /// <summary>Gets <c>customFilterId</c>.</summary>
    public string? CustomFilterId { get; init; }

    /// <summary>Gets <c>entitySpecificTileType</c>.</summary>
    public string? EntitySpecificTileType { get; init; }
}

/// <summary>Represents a synthetic single webcheck tile.</summary>
public sealed class SyntheticSingleWebcheckTile : AssignedEntitiesTile
{
    /// <summary>Gets <c>excludeMaintenanceWindows</c>.</summary>
    public bool? ExcludeMaintenanceWindows { get; init; }
}

/// <summary>Represents a user session query tile.</summary>
public sealed class UserSessionQueryTile : Tile
{
    /// <summary>Gets <c>customName</c>.</summary>
    public string? CustomName { get; init; }

    /// <summary>Gets <c>limit</c>.</summary>
    public long? Limit { get; init; }

    /// <summary>Gets <c>query</c>.</summary>
    public string? Query { get; init; }

    /// <summary>Gets <c>timeFrameShift</c>.</summary>
    public string? TimeFrameShift { get; init; }

    /// <summary>Gets <c>type</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets <c>visualizationConfig</c>.</summary>
    public UserSessionQueryTileConfiguration? VisualizationConfig { get; init; }
}

/// <summary>A tile whose type has no dedicated class.</summary>
public sealed class GenericTile : Tile
{
}

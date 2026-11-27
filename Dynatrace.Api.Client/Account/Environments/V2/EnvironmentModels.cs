namespace Dynatrace.Api.Client.Account.Environments.V2;

/// <summary>The account's environments.</summary>
public sealed class AccountEnvironmentsV2Response : DynatraceModel
{
    /// <summary>Gets the environments.</summary>
    public IReadOnlyList<AccountEnvironmentItem> Data { get; set; } = [];
}

/// <summary>An environment.</summary>
public sealed class AccountEnvironmentItem : DynatraceModel
{
    /// <summary>Gets the environment identifier.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the environment name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets a value indicating whether the environment is active.</summary>
    public bool? Active { get; init; }

    /// <summary>Gets the environment URL.</summary>
    public string? Url { get; init; }
}

/// <summary>The account's clusters.</summary>
public sealed class AccountClustersResponse : DynatraceModel
{
    /// <summary>Gets the clusters.</summary>
    public IReadOnlyList<AccountClusterItem> Data { get; set; } = [];
}

/// <summary>A cluster.</summary>
public sealed class AccountClusterItem : DynatraceModel
{
    /// <summary>Gets the cluster identifier.</summary>
    public string? ClusterId { get; init; }
}

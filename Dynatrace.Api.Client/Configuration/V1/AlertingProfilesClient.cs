using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Http;
using Dynatrace.Api.Client.Internal.Paging;
using Dynatrace.Api.Client.Internal.Serialization;
using Ctx = Dynatrace.Api.Client.Internal.Serialization.ConfigurationV1JsonContext;

namespace Dynatrace.Api.Client.Configuration.V1;

/// <summary>Alerting profile operations.</summary>
public sealed class AlertingProfilesClient
{
    private const string Path = "api/config/v1/alertingProfiles";
    private readonly DynatraceTransport _transport;
    private readonly PagedList<ValuesPage<EntityShortRepresentation>, EntityShortRepresentation> _list;

    internal AlertingProfilesClient(DynatraceTransport transport)
    {
        _transport = transport;
        _list = new(transport, Path, "ConfigurationV1.AlertingProfiles.List", Ctx.Default.ValuesPageEntityShortRepresentation);
    }

    /// <summary>Lists every alerting profile, following all pages.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The profiles' identifiers and names.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public IAsyncEnumerable<EntityShortRepresentation> ListAsync(CancellationToken cancellationToken = default)
        => _list.ListAsync(PagedList<ValuesPage<EntityShortRepresentation>, EntityShortRepresentation>.NoQuery, cancellationToken);

    /// <summary>Gets one page of alerting profiles.</summary>
    /// <param name="nextPageKey">The cursor from the previous page, or <see langword="null"/> for the first page.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The page.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<DynatracePage<EntityShortRepresentation>> GetPageAsync(string? nextPageKey = null, CancellationToken cancellationToken = default)
        => _list.GetPageAsync(nextPageKey, PagedList<ValuesPage<EntityShortRepresentation>, EntityShortRepresentation>.NoQuery, cancellationToken);

    /// <summary>Gets an alerting profile.</summary>
    /// <param name="profileId">The profile identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The profile.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<AlertingProfile> GetAsync(string profileId, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            OperationRequest.Get(ItemPath(profileId, nameof(profileId)), "ConfigurationV1.AlertingProfiles.Get"),
            Ctx.Default.AlertingProfile,
            cancellationToken);

    /// <summary>Creates an alerting profile (POST); the identifier and metadata of <paramref name="profile"/> are not sent.</summary>
    /// <param name="profile">The profile.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The new profile's identifier and name.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EntityShortRepresentation> CreateAsync(AlertingProfile profile, CancellationToken cancellationToken = default)
        => _transport.SendJsonAsync(
            new DynatraceRequest(HttpMethod.Post, Path, "ConfigurationV1.AlertingProfiles.Create") { Content = Body(profile) },
            Ctx.Default.EntityShortRepresentation,
            cancellationToken);

    /// <summary>
    /// Updates the alerting profile with the identifier of <paramref name="profile"/> (PUT); Dynatrace creates it when
    /// the identifier is unknown.
    /// </summary>
    /// <param name="profile">The profile; <see cref="AlertingProfile.Id"/> is required.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The identifier and name when the profile was created, otherwise <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException">The profile has no identifier.</exception>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task<EntityShortRepresentation?> UpdateAsync(AlertingProfile profile, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return _transport.SendOptionalJsonAsync(
            new DynatraceRequest(HttpMethod.Put, ItemPath(profile.Id!, nameof(profile)), "ConfigurationV1.AlertingProfiles.Update")
            {
                Content = Body(profile),
            },
            Ctx.Default.EntityShortRepresentation,
            cancellationToken);
    }

    /// <summary>Deletes an alerting profile.</summary>
    /// <param name="profileId">The profile identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that completes when the profile has been deleted.</returns>
    /// <exception cref="DynatraceApiException">Dynatrace returned an error status.</exception>
    public Task DeleteAsync(string profileId, CancellationToken cancellationToken = default)
        => _transport.SendAsync(
            OperationRequest.Delete(ItemPath(profileId, nameof(profileId)), "ConfigurationV1.AlertingProfiles.Delete"), cancellationToken);

    /// <summary>Empty lists and an empty management zone are left out.</summary>
    internal static Func<HttpContent> Body(AlertingProfile profile)
        => ModelBody.From(profile, Ctx.Default.AlertingProfile, node =>
        {
            ModelBody.KeepOnly(node, "displayName", "rules", "mzId", "eventTypeFilters");
            ModelBody.RemoveIfEmptyArray(node, "rules");
            ModelBody.RemoveIfEmptyArray(node, "eventTypeFilters");
            if (node["mzId"] is JsonValue mzId && mzId.GetValue<string>().Length == 0)
            {
                node.Remove("mzId");
            }

            foreach (var rule in (node["rules"] as JsonArray ?? []).OfType<JsonObject>())
            {
                if (rule["tagFilter"] is JsonObject tagFilter)
                {
                    ModelBody.RemoveIfEmptyArray(tagFilter, "tagFilters");
                }
            }
        });

    private static string ItemPath(string id, string parameterName) => $"{Path}/{RequestUri.Segment(id, parameterName)}";
}

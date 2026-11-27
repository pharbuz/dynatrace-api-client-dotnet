using System.Text.Json.Serialization;
using Dynatrace.Api.Client.Account.Audits;
using Dynatrace.Api.Client.Account.Environments.V1;
using Dynatrace.Api.Client.Account.Environments.V2;
using Dynatrace.Api.Client.Account.Iam;
using Dynatrace.Api.Client.Account.Notifications;
using Dynatrace.Api.Client.Account.ReferenceData;
using Dynatrace.Api.Client.Account.Settings;
using Dynatrace.Api.Client.Account.Subscriptions.V1;
using Dynatrace.Api.Client.Account.Subscriptions.V2;
using Dynatrace.Api.Client.Account.Subscriptions.V3;

namespace Dynatrace.Api.Client.Internal.Serialization;

/// <summary>Source-generated JSON metadata for the Account Management API (options per decision D-06).</summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    AllowOutOfOrderMetadataProperties = true,
    GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(AuditsByAccount))]
[JsonSerializable(typeof(NotificationList))]
[JsonSerializable(typeof(NotificationQueryBody))]
[JsonSerializable(typeof(IReadOnlyList<AccountTimeZone>))]
[JsonSerializable(typeof(IReadOnlyList<AccountRegion>))]
[JsonSerializable(typeof(IReadOnlyList<AccountPermission>))]
[JsonSerializable(typeof(AccountLimitsPage))]
[JsonSerializable(typeof(AccountEnvironmentsWithZones))]
[JsonSerializable(typeof(IpAllowlistConfig))]
[JsonSerializable(typeof(IpAllowlistConfigBody))]
[JsonSerializable(typeof(AccountEnvironmentsV2Response))]
[JsonSerializable(typeof(AccountClustersResponse))]
[JsonSerializable(typeof(FieldValuesPage))]
[JsonSerializable(typeof(FieldValuesBody))]
[JsonSerializable(typeof(UserList))]
[JsonSerializable(typeof(UserCreateBody))]
[JsonSerializable(typeof(UserCreationResponse))]
[JsonSerializable(typeof(UserGroups))]
[JsonSerializable(typeof(GroupList))]
[JsonSerializable(typeof(IReadOnlyList<GroupCreateRequest>))]
[JsonSerializable(typeof(IReadOnlyList<Group>))]
[JsonSerializable(typeof(GroupMembers))]
[JsonSerializable(typeof(GroupUpdateRequest))]
[JsonSerializable(typeof(PolicyList))]
[JsonSerializable(typeof(Policy))]
[JsonSerializable(typeof(PolicyCreateRequest))]
[JsonSerializable(typeof(PolicyOverviewList))]
[JsonSerializable(typeof(PolicyBindings))]
[JsonSerializable(typeof(PolicyBindingsCreateRequest))]
[JsonSerializable(typeof(PolicyUuids))]
[JsonSerializable(typeof(PolicyUuidsBody))]
[JsonSerializable(typeof(EffectivePermissions))]
[JsonSerializable(typeof(ServiceUser))]
[JsonSerializable(typeof(ServiceUserBody))]
[JsonSerializable(typeof(ServiceUsersPage))]
[JsonSerializable(typeof(PlatformTokenPage))]
[JsonSerializable(typeof(PlatformTokenCreateBody))]
[JsonSerializable(typeof(PlatformTokenSecret))]
[JsonSerializable(typeof(PlatformTokenExpirationBody))]
[JsonSerializable(typeof(PlatformTokenStatusBody))]
[JsonSerializable(typeof(CostAllocationResponse))]
[JsonSerializable(typeof(IReadOnlyList<RateCard>))]
[JsonSerializable(typeof(SubscriptionListBody))]
[JsonSerializable(typeof(SubscriptionDetail))]
[JsonSerializable(typeof(SubscriptionUsageResponse))]
[JsonSerializable(typeof(SubscriptionCostResponse))]
[JsonSerializable(typeof(SubscriptionEnvironmentUsageResponse))]
[JsonSerializable(typeof(SubscriptionEnvironmentCostResponse))]
[JsonSerializable(typeof(IReadOnlyList<SubscriptionEvent>))]
[JsonSerializable(typeof(SubscriptionForecast))]
[JsonSerializable(typeof(EnvironmentCostResponse))]
[JsonSerializable(typeof(EnvironmentUsageResponse))]
internal sealed partial class AccountJsonContext : JsonSerializerContext;

using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>Reads evidence as the class for its <c>evidenceType</c>.</summary>
internal sealed class EvidenceJsonConverter : DiscriminatorJsonConverter<Evidence>
{
    protected override string DiscriminatorProperty => "evidenceType";

    protected override Type FallbackType => typeof(GenericEvidence);

    protected override Type? Resolve(string discriminator) => discriminator switch
    {
        "EVENT" => typeof(EventEvidence),
        "METRIC" => typeof(MetricEvidence),
        "TRANSACTIONAL" => typeof(TransactionalEvidence),
        "MAINTENANCE_WINDOW" => typeof(MaintenanceWindowEvidence),
        "AVAILABILITY_EVIDENCE" => typeof(AvailabilityEvidence),
        _ => null,
    };
}

/// <summary>Reads impacts as the class for their <c>impactType</c>.</summary>
internal sealed class ImpactJsonConverter : DiscriminatorJsonConverter<Impact>
{
    protected override string DiscriminatorProperty => "impactType";

    protected override Type FallbackType => typeof(GenericImpact);

    protected override Type? Resolve(string discriminator) => discriminator switch
    {
        "SERVICE" => typeof(ServiceImpact),
        "APPLICATION" => typeof(ApplicationImpact),
        "MOBILE" => typeof(MobileImpact),
        "CUSTOM_APPLICATION" => typeof(CustomApplicationImpact),
        _ => null,
    };
}

/// <summary>Reads synthetic monitors as browser monitors for <c>BROWSER</c>, otherwise as multi-protocol monitors.</summary>
internal sealed class SyntheticMonitorJsonConverter : DiscriminatorJsonConverter<SyntheticMonitor>
{
    protected override string DiscriminatorProperty => "type";

    protected override Type FallbackType => typeof(SyntheticMultiProtocolMonitor);

    protected override Type? Resolve(string discriminator) => discriminator == "BROWSER" ? typeof(SyntheticBrowserMonitor) : null;
}

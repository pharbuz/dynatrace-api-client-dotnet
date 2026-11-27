using System.Net;
using System.Net.Http.Headers;
using Dynatrace.Api.Client.Environment.V1;
using Dynatrace.Api.Client.Tests.Infrastructure;
using Xunit;
using static Dynatrace.Api.Client.Tests.Infrastructure.EnvironmentTestHarness;

namespace Dynatrace.Api.Client.Tests.Environment.V1;

/// <summary>Deployment metadata and downloads (ENV1-03, ENV1-04).</summary>
public sealed class DeploymentTests
{
    private const string Version = "1.215.159.20210428-145534";

    [Fact]
    [Trait("Matrix", "T-E1-04")]
    public async Task AgentInstallerLatestMetaInfo()
    {
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Get,
            "/api/v1/deployment/installer/agent/unix/paas/latest/metainfo",
            "GET_api_v1_deployment_installer_agent_unix_paas_latest_metainfo_162a156059a3150.json");

        var meta = await harness.V1.Deployment.GetAgentInstallerLatestMetaInfoAsync("unix", "paas", "musl", "x86", "64", Ct);

        Assert.Equal(Version, meta.LatestAgentVersion);
        Assert.Equal(
            [new("flavor", "musl"), new("arch", "x86"), new KeyValuePair<string, string>("bitness", "64")],
            harness.Request.Query);
    }

    [Fact]
    [Trait("Matrix", "T-E1-06")]
    public async Task AgentInstallerConnectionInfo()
    {
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Get, "/api/v1/deployment/installer/agent/connectioninfo", "GET_api_v1_deployment_installer_agent_connectioninfo_5cfedcf2b045507.json");

        var info = await harness.V1.Deployment.GetAgentInstallerConnectionInfoAsync(version: Version, cancellationToken: Ct);

        Assert.Equal("abc12345", info.TenantUuid);
        Assert.Equal("4BcD3fGh1JkLmN0p", info.TenantToken);
        Assert.Equal(4, info.CommunicationEndpoints.Count);
        Assert.Equal("https://host.docker.internal:9999/communication", info.CommunicationEndpoints[0]);
        Assert.StartsWith("{https://host.docker.internal:9999/communication", info.FormattedCommunicationEndpoints, StringComparison.Ordinal);
        Assert.Equal([new("networkZone", "default"), new KeyValuePair<string, string>("version", Version)], harness.Request.Query);
    }

    [Fact]
    [Trait("Matrix", "T-E1-07")]
    public async Task AgentInstallerConnectionEndpointsReturnsText()
    {
        using var harness = new EnvironmentTestHarness();
        harness.Api.Enqueue(() => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("https://a;https://b") });

        var endpoints = await harness.V1.Deployment.GetAgentInstallerConnectionEndpointsAsync(networkZone: null, Ct);

        Assert.Equal("https://a;https://b", endpoints);
        Assert.Equal("/api/v1/deployment/installer/agent/connectioninfo/endpoints", harness.Request.Path);
        Assert.Empty(harness.Request.Query);
    }

    [Fact]
    [Trait("Matrix", "T-E1-08")]
    public async Task AgentInstallerVersions()
    {
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Get, "/api/v1/deployment/installer/agent/versions/unix/paas", "GET_api_v1_deployment_installer_agent_versions_unix_paas_37c730b12310340.json");

        var versions = await harness.V1.Deployment.ListAgentInstallerVersionsAsync("unix", "paas", "musl", "x86", Ct);

        Assert.Equal(6, versions.AvailableVersions!.Count);
        Assert.Equal(Version, versions.AvailableVersions[0]);
    }

    [Fact]
    [Trait("Matrix", "T-E1-09")]
    public async Task GatewayInstallerConnectionInfo()
    {
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Get, "/api/v1/deployment/installer/gateway/connectioninfo", "GET_api_v1_deployment_installer_gateway_connectioninfo_5e7bba15048d70e.json");

        var info = await harness.V1.Deployment.GetGatewayInstallerConnectionInfoAsync(cancellationToken: Ct);

        Assert.Equal("abc12345", info.TenantUuid);
        Assert.Equal("4BcD3fGh1JkLmN0p", info.TenantToken);
        Assert.StartsWith("https://sg-eu-west-1234.domain.com", info.CommunicationEndpoints, StringComparison.Ordinal);
        Assert.Equal(["default"], harness.Request.QueryValues("networkZone"));
    }

    [Fact]
    [Trait("Matrix", "T-E1-10")]
    public async Task GatewayInstallerVersions()
    {
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Get, "/api/v1/deployment/installer/gateway/versions/unix", "GET_api_v1_deployment_installer_gateway_versions_unix.json");

        var versions = await harness.V1.Deployment.ListGatewayInstallerVersionsAsync("unix", Ct);

        Assert.Equal(6, versions.AvailableVersions!.Count);
        Assert.Equal(Version, versions.AvailableVersions[0]);
    }

    [Fact]
    [Trait("Matrix", "T-E1-12")]
    public async Task BoshReleaseVersions()
    {
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Get, "/api/v1/deployment/boshrelease/versions/unix", "GET_api_v1_deployment_boshrelease_versions_unix.json");

        var versions = await harness.V1.Deployment.ListBoshReleaseAgentVersionsAsync("unix", Ct);

        Assert.Equal(6, versions.AvailableVersions!.Count);
        Assert.Equal(Version, versions.AvailableVersions[0]);
    }

    [Fact]
    [Trait("Matrix", "T-E1-13")]
    public async Task BoshReleaseChecksum()
    {
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Get,
            $"/api/v1/deployment/boshrelease/agent/unix/version/{Version}/checksum",
            "GET_api_v1_deployment_boshrelease_agent_unix_version_1_215_159_20210428-145534_checksum_fad478b86718411.json");

        var checksum = await harness.V1.Deployment.GetBoshReleaseAgentChecksumAsync("unix", Version, cancellationToken: Ct);

        Assert.Equal("8747793999922D34666A26F48C2061E598B164159015D12103A5D55A4F05225C", checksum.Sha256);
    }

    [Fact]
    [Trait("Matrix", "T-E1-15")]
    public async Task LambdaAgentVersions()
    {
        using var harness = new EnvironmentTestHarness().Route(
            HttpMethod.Get, "/api/v1/deployment/lambda/agent/latest", "GET_api_v1_deployment_lambda_agent_latest.json");

        var versions = await harness.V1.Deployment.GetLambdaAgentVersionsAsync(Ct);

        Assert.Equal("Dynatrace_OneAgent_1_221_103_20210713-172057", versions.Java);
        Assert.Equal("Dynatrace_OneAgent_1_221_3_20210624-164237", versions.Python);
        Assert.Equal("Dynatrace_OneAgent_1_221_1_20210618-040655", versions.Nodejs);
    }

    [Fact]
    [Trait("Matrix", "T-E1-05")]
    public async Task AgentInstallerDownloadUsesVersionPrefixJoinedIncludeAndETag()
    {
        using var harness = new EnvironmentTestHarness();
        harness.Api.Enqueue(() => Bytes(HttpStatusCode.OK, [1, 2, 3], "\"etag-2\""));

        using var download = await harness.V1.Deployment.GetAgentInstallerAsync(
            "unix",
            "default",
            new AgentInstallerDownloadOptions
            {
                Version = Version,
                Flavor = "default",
                Arch = "x86",
                Include = ["java", "dotnet"],
                SkipMetadata = true,
                NetworkZone = "zone-a",
                IfNoneMatch = "\"etag-1\"",
            },
            Ct);

        using var buffer = new MemoryStream();
        await download.Content.CopyToAsync(buffer, Ct);
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.Equal([1, 2, 3], buffer.ToArray());
        Assert.Equal("\"etag-2\"", download.ETag);
        var request = harness.Request;
        Assert.Equal($"/api/v1/deployment/installer/agent/unix/default/version/{Version}", request.Path);
        Assert.Equal("*/*", request.Header("Accept"));
        Assert.Equal("\"etag-1\"", request.Header("If-None-Match"));
        // Include values are joined with "&include=" into one value (B-07); it is percent-encoded on the wire.
        Assert.Contains("include=java%26include%3Ddotnet", request.RequestUri.Query, StringComparison.Ordinal);
        Assert.Equal(["java&include=dotnet"], request.QueryValues("include"));
        Assert.Equal(["true"], request.QueryValues("skipMetadata"));
        Assert.Equal(["zone-a"], request.QueryValues("networkZone"));
    }

    [Fact]
    [Trait("Matrix", "T-E1-05")]
    public async Task AgentInstallerDownloadReturnsNotModified()
    {
        using var harness = new EnvironmentTestHarness();
        harness.Api.Enqueue(() => new HttpResponseMessage(HttpStatusCode.NotModified));

        using var download = await harness.V1.Deployment.GetAgentInstallerAsync(
            "unix", "default", new AgentInstallerDownloadOptions { IfNoneMatch = "\"etag-1\"" }, Ct);

        Assert.Equal(HttpStatusCode.NotModified, download.StatusCode);
        Assert.Equal(-1, download.Content.ReadByte());
        Assert.Equal("/api/v1/deployment/installer/agent/unix/default/latest", harness.Request.Path);
        Assert.Empty(harness.Request.Query);
    }

    [Fact]
    [Trait("Matrix", "T-E1-11")]
    public async Task GatewayInstallerDownload()
    {
        using var harness = new EnvironmentTestHarness();
        harness.Api.Enqueue(() => Bytes(HttpStatusCode.OK, [7]));
        harness.Api.Enqueue(() => Bytes(HttpStatusCode.OK, [8]));

        using (await harness.V1.Deployment.GetGatewayInstallerAsync("unix", cancellationToken: Ct))
        {
        }

        using (await harness.V1.Deployment.GetGatewayInstallerAsync("windows", Version, "\"e\"", Ct))
        {
        }

        Assert.Equal("/api/v1/deployment/installer/gateway/unix/latest", harness.Api.Requests[0].Path);
        Assert.Null(harness.Api.Requests[0].Header("If-None-Match"));
        Assert.Equal($"/api/v1/deployment/installer/gateway/windows/version/{Version}", harness.Api.Requests[1].Path);
        Assert.Equal("\"e\"", harness.Api.Requests[1].Header("If-None-Match"));
    }

    [Fact]
    [Trait("Matrix", "T-E1-14")]
    public async Task BoshReleaseDownload()
    {
        using var harness = new EnvironmentTestHarness();
        harness.Api.Enqueue(() => Bytes(HttpStatusCode.OK, [9]));

        using var download = await harness.V1.Deployment.GetBoshReleaseAgentAsync("unix", Version, skipMetadata: false, networkZone: "z", Ct);

        Assert.Equal($"/api/v1/deployment/boshrelease/agent/unix/version/{Version}", harness.Request.Path);
        Assert.Equal([new("skipMetadata", "false"), new KeyValuePair<string, string>("networkZone", "z")], harness.Request.Query);
    }

    [Fact]
    [Trait("Matrix", "T-E1-16..17")]
    public async Task OrchestrationAgentAndSignature()
    {
        using var harness = new EnvironmentTestHarness();
        harness.Api.Enqueue(() => Bytes(HttpStatusCode.OK, [1]));
        harness.Api.Enqueue(() => Bytes(HttpStatusCode.OK, [2]));

        using (await harness.V1.Deployment.GetOrchestrationAgentAsync("kubernetes", cancellationToken: Ct))
        {
        }

        using (await harness.V1.Deployment.GetOrchestrationAgentSignatureAsync("kubernetes", "1.2", Ct))
        {
        }

        Assert.Equal("/api/v1/deployment/orchestration/agent/kubernetes/latest", harness.Api.Requests[0].Path);
        Assert.Equal("/api/v1/deployment/orchestration/agent/kubernetes/version/1.2/signature", harness.Api.Requests[1].Path);
    }

    private static HttpResponseMessage Bytes(HttpStatusCode status, byte[] data, string? etag = null)
    {
        var response = new HttpResponseMessage(status) { Content = new ByteArrayContent(data) };
        response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        if (etag is not null)
        {
            response.Headers.ETag = EntityTagHeaderValue.Parse(etag);
        }

        return response;
    }
}

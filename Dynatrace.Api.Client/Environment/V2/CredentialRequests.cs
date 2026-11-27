using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Dynatrace.Api.Client.Internal.Serialization;

namespace Dynatrace.Api.Client.Environment.V2;

/// <summary>
/// A credential to store in the credential vault. Derived classes add the members of each
/// credential type; the body is builtlike <c>to_json()</c> methods. Secret values are never part of
/// <see cref="object.ToString"/>.
/// </summary>
public abstract class Credentials
{
    private protected Credentials(string name, IReadOnlyList<string>? scopes, string? scope, string type)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
        Scope = scope;
        Scopes = scopes ?? (string.IsNullOrEmpty(scope) ? [] : [scope]);
        Type = type;
    }

    /// <summary>Gets <c>name</c>.</summary>
    public string Name { get; }

    /// <summary>Gets <c>scopes</c>; when not given, <c>[scope]</c> or empty.</summary>
    public IReadOnlyList<string> Scopes { get; }

    /// <summary>Gets the legacy single <c>scope</c>, sent when set.</summary>
    public string? Scope { get; }

    /// <summary>Gets <c>type</c>; see <see cref="CredentialTypeValues"/>.</summary>
    public string Type { get; }

    /// <summary>Gets <c>description</c>.</summary>
    public string? Description { get; init; }

    /// <summary>Gets <c>ownerAccessOnly</c> (default <see langword="false"/>).</summary>
    public bool? OwnerAccessOnly { get; init; } = false;

    /// <summary>Gets <c>allowContextlessRequests</c>.</summary>
    public bool? AllowContextlessRequests { get; init; }

    /// <summary>Gets <c>allowedEntities</c>; sent only when not empty.</summary>
    public IReadOnlyList<CredentialAccessData>? AllowedEntities { get; init; }

    /// <summary>Gets <c>externalVault</c>.</summary>
    public JsonElement? ExternalVault { get; init; }

    /// <inheritdoc/>
    public override string ToString() => $"{GetType().Name} {{ Name = {Name}, Type = {Type} }}";

    internal JsonObject ToJson()
    {
        var body = new JsonObject
        {
            ["name"] = Name,
            ["scopes"] = JsonBody.Strings(Scopes),
            ["type"] = Type,
        };
        body.Set("scope", Scope)
            .Set("description", Description)
            .Set("ownerAccessOnly", OwnerAccessOnly)
            .Set("allowContextlessRequests", AllowContextlessRequests)
            .Set("externalVault", ExternalVault is { } vault ? JsonNode.Parse(vault.GetRawText()) : null);
        if (AllowedEntities is { Count: > 0 } entities)
        {
            body["allowedEntities"] = JsonBody.Array(entities, entity => new JsonObject().Set("id", entity.Id).Set("type", entity.Type));
        }

        AddMembers(body);
        return body;
    }

    private protected abstract void AddMembers(JsonObject body);

    private protected static string Base64(string value) => Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
}

/// <summary>A certificate credential.</summary>
public sealed class CertificateCredentials : Credentials
{
    private readonly string _certificate;
    private readonly string _password;

    /// <summary>Initializes a certificate credential.</summary>
    /// <param name="name">The credential name.</param>
    /// <param name="scopes">The scopes.</param>
    /// <param name="certificate">The certificate.</param>
    /// <param name="password">The certificate password.</param>
    /// <param name="certificateFormat">The certificate format, for example <c>PEM</c>.</param>
    /// <param name="scope">The legacy single scope.</param>
    /// <param name="encodeValues">Whether to Base64-encode the certificate and password (UTF-8); on by default.</param>
    public CertificateCredentials(
        string name, IReadOnlyList<string>? scopes, string certificate, string password, string certificateFormat, string? scope = null, bool encodeValues = true)
        : base(name, scopes, scope, CredentialTypeValues.Certificate)
    {
        _certificate = encodeValues ? Base64(certificate) : certificate;
        _password = encodeValues ? Base64(password) : password;
        CertificateFormat = certificateFormat;
    }

    /// <summary>Gets <c>certificateFormat</c>.</summary>
    public string CertificateFormat { get; }

    private protected override void AddMembers(JsonObject body)
    {
        body["certificate"] = _certificate;
        body["password"] = _password;
        body["certificateFormat"] = CertificateFormat;
    }
}

/// <summary>A public certificate credential.</summary>
public sealed class PublicCertificateCredentials : Credentials
{
    private readonly string _certificate;
    private readonly string _password;

    /// <summary>Initializes a public certificate credential.</summary>
    /// <param name="name">The credential name.</param>
    /// <param name="scopes">The scopes.</param>
    /// <param name="certificate">The certificate.</param>
    /// <param name="password">The password (sent as given).</param>
    /// <param name="certificateFormat">The certificate format.</param>
    /// <param name="scope">The legacy single scope.</param>
    /// <param name="encodeCertificate">Whether to Base64-encode the certificate (UTF-8); on by default.</param>
    public PublicCertificateCredentials(
        string name, IReadOnlyList<string>? scopes, string certificate, string password, string certificateFormat, string? scope = null, bool encodeCertificate = true)
        : base(name, scopes, scope, CredentialTypeValues.PublicCertificate)
    {
        _certificate = encodeCertificate ? Base64(certificate) : certificate;
        _password = password;
        CertificateFormat = certificateFormat;
    }

    /// <summary>Gets <c>certificateFormat</c>.</summary>
    public string CertificateFormat { get; }

    private protected override void AddMembers(JsonObject body)
    {
        body["certificate"] = _certificate;
        body["password"] = _password;
        body["certificateFormat"] = CertificateFormat;
    }
}

/// <summary>A user and password credential.</summary>
/// <param name="name">The credential name.</param>
/// <param name="scopes">The scopes.</param>
/// <param name="user">The user name.</param>
/// <param name="password">The password.</param>
/// <param name="scope">The legacy single scope.</param>
public sealed class UserPasswordCredentials(string name, IReadOnlyList<string>? scopes, string user, string password, string? scope = null)
    : Credentials(name, scopes, scope, CredentialTypeValues.UsernamePassword)
{
    /// <summary>Gets <c>user</c>.</summary>
    public string User { get; } = user;

    private protected override void AddMembers(JsonObject body)
    {
        body["user"] = User;
        body["password"] = password;
    }
}

/// <summary>A token credential.</summary>
/// <param name="name">The credential name.</param>
/// <param name="scopes">The scopes.</param>
/// <param name="token">The token.</param>
/// <param name="scope">The legacy single scope.</param>
public sealed class TokenCredentials(string name, IReadOnlyList<string>? scopes, string token, string? scope = null)
    : Credentials(name, scopes, scope, CredentialTypeValues.Token)
{
    private protected override void AddMembers(JsonObject body) => body["token"] = token;
}

/// <summary>An SNMPv3 credential.</summary>
/// <param name="name">The credential name.</param>
/// <param name="scopes">The scopes.</param>
/// <param name="username">The user name.</param>
/// <param name="securityLevel">The security level.</param>
/// <param name="scope">The legacy single scope.</param>
public sealed class SnmpV3Credentials(string name, IReadOnlyList<string>? scopes, string username, string securityLevel, string? scope = null)
    : Credentials(name, scopes, scope, CredentialTypeValues.SnmpV3)
{
    /// <summary>Gets <c>username</c>.</summary>
    public string Username { get; } = username;

    /// <summary>Gets <c>securityLevel</c>.</summary>
    public string SecurityLevel { get; } = securityLevel;

    /// <summary>Gets <c>authenticationProtocol</c>.</summary>
    public string? AuthenticationProtocol { get; init; }

    /// <summary>Gets <c>authenticationPassword</c>.</summary>
    public string? AuthenticationPassword { get; init; }

    /// <summary>Gets <c>privacyProtocol</c>.</summary>
    public string? PrivacyProtocol { get; init; }

    /// <summary>Gets <c>privacyPassword</c>.</summary>
    public string? PrivacyPassword { get; init; }

    private protected override void AddMembers(JsonObject body)
        => body.Set("username", Username)
            .Set("securityLevel", SecurityLevel)
            .Set("authenticationProtocol", AuthenticationProtocol)
            .Set("authenticationPassword", AuthenticationPassword)
            .Set("privacyProtocol", PrivacyProtocol)
            .Set("privacyPassword", PrivacyPassword);
}

/// <summary>An AWS key credential.</summary>
/// <param name="name">The credential name.</param>
/// <param name="scopes">The scopes.</param>
/// <param name="accessKeyId">The access key identifier (<c>accessKeyID</c>).</param>
/// <param name="secretKey">The secret key.</param>
/// <param name="awsPartition">The AWS partition.</param>
public sealed class AwsKeyBasedCredentials(string name, IReadOnlyList<string>? scopes, string accessKeyId, string secretKey, string awsPartition)
    : Credentials(name, scopes, null, CredentialTypeValues.AwsMonitoringKeyBased)
{
    /// <summary>Gets <c>accessKeyID</c>.</summary>
    public string AccessKeyId { get; } = accessKeyId;

    /// <summary>Gets <c>awsPartition</c>.</summary>
    public string AwsPartition { get; } = awsPartition;

    private protected override void AddMembers(JsonObject body)
    {
        body["accessKeyID"] = AccessKeyId;
        body["secretKey"] = secretKey;
        body["awsPartition"] = AwsPartition;
    }
}

/// <summary>An AWS role credential.</summary>
/// <param name="name">The credential name.</param>
/// <param name="scopes">The scopes.</param>
/// <param name="accountId">The AWS account identifier (<c>accountID</c>).</param>
/// <param name="iamRole">The IAM role.</param>
public sealed class AwsRoleBasedCredentials(string name, IReadOnlyList<string>? scopes, string accountId, string iamRole)
    : Credentials(name, scopes, null, CredentialTypeValues.AwsMonitoringRoleBased)
{
    /// <summary>Gets <c>accountID</c>.</summary>
    public string AccountId { get; } = accountId;

    /// <summary>Gets <c>iamRole</c>.</summary>
    public string IamRole { get; } = iamRole;

    private protected override void AddMembers(JsonObject body)
    {
        body["accountID"] = AccountId;
        body["iamRole"] = IamRole;
    }
}

/// <summary>Credential types sent by the request classes.</summary>
public static class CredentialTypeValues
{
    /// <summary><c>CERTIFICATE</c>.</summary>
    public const string Certificate = "CERTIFICATE";

    /// <summary><c>PUBLIC_CERTIFICATE</c>.</summary>
    public const string PublicCertificate = "PUBLIC_CERTIFICATE";

    /// <summary><c>USERNAME_PASSWORD</c>.</summary>
    public const string UsernamePassword = "USERNAME_PASSWORD";

    /// <summary><c>TOKEN</c>.</summary>
    public const string Token = "TOKEN";

    /// <summary><c>SNMPV3</c>.</summary>
    public const string SnmpV3 = "SNMPV3";

    /// <summary><c>AWS_MONITORING_KEY_BASED</c>.</summary>
    public const string AwsMonitoringKeyBased = "AWS_MONITORING_KEY_BASED";

    /// <summary><c>AWS_MONITORING_ROLE_BASED</c>.</summary>
    public const string AwsMonitoringRoleBased = "AWS_MONITORING_ROLE_BASED";
}

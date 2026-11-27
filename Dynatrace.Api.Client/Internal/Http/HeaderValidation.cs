namespace Dynatrace.Api.Client.Internal.Http;

internal static class HeaderValidation
{
    private static readonly HashSet<string> ReservedHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "Authorization",
        "Cookie",
        "Content-Type",
        "Content-Length",
        "Content-Encoding",
        "Content-Disposition",
        "Host",
    };

    internal static void ValidateDefaultHeader(string name, string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Any(character => character <= ' ' || character >= 127 || character == ':'))
        {
            throw new ArgumentException($"'{name}' is not a valid header name.", parameterName);
        }

        if (ReservedHeaders.Contains(name))
        {
            throw new ArgumentException($"The '{name}' header is managed by the client and cannot be a default header.", parameterName);
        }

        if (value is null || value.Any(character => character is '\r' or '\n' or '\0'))
        {
            throw new ArgumentException($"The value of the '{name}' header is not valid.", parameterName);
        }
    }
}

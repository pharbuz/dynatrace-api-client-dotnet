namespace Dynatrace.Api.Client;

/// <summary>A successful Dynatrace response could not be read according to the expected contract.</summary>
public sealed class DynatraceProtocolException : Exception
{
    internal DynatraceProtocolException(string operation, string reason, Exception? innerException = null)
        : base($"Dynatrace operation '{operation}' returned an unexpected response: {reason}", innerException)
    {
        Operation = operation;
    }

    /// <summary>Gets the name of the client operation whose response was unexpected.</summary>
    public string Operation { get; }
}

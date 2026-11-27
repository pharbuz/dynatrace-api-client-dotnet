namespace Dynatrace.Api.Client.Internal.Http;

/// <summary>
/// Tracks a top-level client's disposal: cancels in-flight operations and disposes the HTTP clients it owns.
/// </summary>
internal sealed class ClientLifetime : IDisposable
{
    private readonly CancellationTokenSource _cancellation = new();
    private readonly List<IDisposable> _owned = [];
    private readonly string _ownerName;
    private int _disposed;

    internal ClientLifetime(string ownerName)
    {
        _ownerName = ownerName;

        // Captured once: the token stays usable (and canceled) after the source is disposed.
        Token = _cancellation.Token;
    }

    internal CancellationToken Token { get; }

    internal bool IsDisposed => Volatile.Read(ref _disposed) != 0;

    internal void Own(IDisposable resource) => _owned.Add(resource);

    internal void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(IsDisposed, _ownerName);

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        _cancellation.Cancel();
        foreach (var resource in _owned)
        {
            resource.Dispose();
        }

        _cancellation.Dispose();
    }
}

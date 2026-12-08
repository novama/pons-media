namespace Pons.OpenSubtitles.Http;

/// <summary>Spaces actions by a minimum interval, in the order they ask for their turn.</summary>
internal sealed class RequestPacer : IDisposable
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly TimeProvider _time;
    private readonly TimeSpan _interval;
    private DateTimeOffset _next;

    /// <summary>Initializes a new instance of the <see cref="RequestPacer" /> class.</summary>
    /// <param name="time">The clock.</param>
    /// <param name="interval">The least time between two turns.</param>
    public RequestPacer(TimeProvider time, TimeSpan interval)
    {
        _time = time;
        _interval = interval;
    }

    /// <summary>Waits until the interval since the previous turn has passed, and takes the turn.</summary>
    /// <param name="cancellationToken">Cancels the wait.</param>
    /// <returns>A task that completes when the caller may go.</returns>
    public async Task WaitTurnAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var wait = _next - _time.GetUtcNow();
            if (wait > TimeSpan.Zero)
            {
                await Task.Delay(wait, _time, cancellationToken).ConfigureAwait(false);
            }

            _next = _time.GetUtcNow() + _interval;
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <inheritdoc />
    public void Dispose() => _gate.Dispose();
}

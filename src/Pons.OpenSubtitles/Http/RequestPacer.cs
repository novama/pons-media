namespace Pons.OpenSubtitles.Http;

/// <summary>Spaces actions by a minimum interval, in the order they ask for their turn.</summary>
internal sealed class RequestPacer : IDisposable
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly TimeProvider _time;
    private readonly TimeSpan _interval;
    private long? _previous;

    /// <summary>Initializes a new instance of the <see cref="RequestPacer" /> class.</summary>
    /// <param name="time">The clock.</param>
    /// <param name="interval">The least time between two turns.</param>
    public RequestPacer(TimeProvider time, TimeSpan interval)
    {
        _time = time;
        ArgumentOutOfRangeException.ThrowIfLessThan(interval, TimeSpan.Zero);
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
            var wait = _previous is { } previous
                ? _interval - _time.GetElapsedTime(previous)
                : TimeSpan.Zero;
            if (wait > TimeSpan.Zero)
            {
                await Task.Delay(wait, _time, cancellationToken).ConfigureAwait(false);
            }

            _previous = _time.GetTimestamp();
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <inheritdoc />
    public void Dispose() => _gate.Dispose();
}

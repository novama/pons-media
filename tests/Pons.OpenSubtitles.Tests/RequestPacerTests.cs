using Microsoft.Extensions.Time.Testing;
using Pons.OpenSubtitles.Http;

namespace Pons.OpenSubtitles.Tests;

public sealed class RequestPacerTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task WaitTurn_ConcurrentCallers_AreSpaced()
    {
        var time = new FakeTimeProvider();
        using var pacer = new RequestPacer(time, TimeSpan.FromSeconds(1));
        await pacer.WaitTurnAsync(Token);
        var second = pacer.WaitTurnAsync(Token);
        var third = pacer.WaitTurnAsync(Token);

        time.Advance(TimeSpan.FromMilliseconds(999));
        second.IsCompleted.ShouldBeFalse();
        time.Advance(TimeSpan.FromMilliseconds(1));
        await second.WaitAsync(TimeSpan.FromSeconds(5), Token);
        third.IsCompleted.ShouldBeFalse();
        time.Advance(TimeSpan.FromSeconds(1));
        await third.WaitAsync(TimeSpan.FromSeconds(5), Token);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public async Task WaitTurn_WallClockChanges_DoNotChangeTheInterval(int hours)
    {
        var elapsed = new FakeTimeProvider();
        var time = new WallClockTimeProvider(elapsed);
        using var pacer = new RequestPacer(time, TimeSpan.FromSeconds(1));
        await pacer.WaitTurnAsync(Token);

        // FakeTimeProvider.AdjustTime also changes its timestamp. Real clock adjustments do not.
        time.UtcOffset = TimeSpan.FromHours(hours);
        var second = pacer.WaitTurnAsync(Token);
        second.IsCompleted.ShouldBeFalse();
        elapsed.Advance(TimeSpan.FromSeconds(1));
        await second.WaitAsync(TimeSpan.FromSeconds(5), Token);
    }

    [Fact]
    public async Task WaitTurn_CanceledWait_DoesNotReserveAnExtraTurn()
    {
        var time = new FakeTimeProvider();
        using var pacer = new RequestPacer(time, TimeSpan.FromSeconds(1));
        await pacer.WaitTurnAsync(Token);
        using var canceled = CancellationTokenSource.CreateLinkedTokenSource(Token);
        var waiting = pacer.WaitTurnAsync(canceled.Token);

        await canceled.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => waiting);
        var next = pacer.WaitTurnAsync(Token);
        time.Advance(TimeSpan.FromSeconds(1));

        await next.WaitAsync(TimeSpan.FromSeconds(5), Token);
    }

    private sealed class WallClockTimeProvider(TimeProvider elapsed) : TimeProvider
    {
        public TimeSpan UtcOffset { get; set; }
        public override long TimestampFrequency => elapsed.TimestampFrequency;
        public override long GetTimestamp() => elapsed.GetTimestamp();
        public override DateTimeOffset GetUtcNow() => elapsed.GetUtcNow() + UtcOffset;
        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period) =>
            elapsed.CreateTimer(callback, state, dueTime, period);
    }
}

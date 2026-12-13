using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Polly.Timeout;

namespace Pons.Internal;

// Linked into provider assemblies only. Pons.Http retains its BCL-only dependency boundary.
internal sealed class ClientOperationDiagnostics<TClient>(ILogger<TClient> logger)
{
    private static readonly ActivitySource Source = new(ProviderLog.SourceName);

    private bool IsEnabled => logger.IsEnabled(LogLevel.Debug) || Source.HasListeners();

    internal Task<TResult> RunAsync<TState, TResult>(string operation, TState state,
        Func<TState, Task<TResult>> action, CancellationToken token)
    {
        var parent = Activity.Current;
        var frame = Begin(operation, token);
        if (frame is null)
        {
            return action(state);
        }
        try
        {
            return FinishAsync(action(state), frame);
        }
        catch (Exception error) when (IsRecoverable(error))
        {
            frame.Complete(Classify(error, token));
            throw;
        }
        finally
        {
            Activity.Current = parent;
        }
    }

    internal Task RunAsync<TState>(string operation, TState state, Func<TState, Task> action, CancellationToken token)
    {
        var parent = Activity.Current;
        var frame = Begin(operation, token);
        if (frame is null)
        {
            return action(state);
        }
        try
        {
            return FinishAsync(action(state), frame);
        }
        catch (Exception error) when (IsRecoverable(error))
        {
            frame.Complete(Classify(error, token));
            throw;
        }
        finally
        {
            Activity.Current = parent;
        }
    }

    internal IAsyncEnumerable<T> ObserveEnumerable<T>(string operation, IAsyncEnumerable<T> source,
        CancellationToken token) => new ObservedEnumerable<T>(this, operation, source, token);

    private Frame? Begin(string operation, CancellationToken token)
    {
        var logEnabled = logger.IsEnabled(LogLevel.Debug);
        if (!logEnabled && !Source.HasListeners())
        {
            return null;
        }
        var activity = Source.StartActivity(operation, ActivityKind.Internal);
        return logEnabled || activity is not null ? new Frame(logger, operation, logEnabled, activity, token) : null;
    }

    private static async Task<T> FinishAsync<T>(Task<T> task, Frame frame)
    {
        try
        {
            var value = await task.ConfigureAwait(false);
            frame.Complete("Success");
            return value;
        }
        catch (Exception error) when (IsRecoverable(error))
        {
            frame.Complete(Classify(error, frame.Token));
            throw;
        }
    }

    private static async Task FinishAsync(Task task, Frame frame)
    {
        try
        {
            await task.ConfigureAwait(false);
            frame.Complete("Success");
        }
        catch (Exception error) when (IsRecoverable(error))
        {
            frame.Complete(Classify(error, frame.Token));
            throw;
        }
    }

    private static bool IsRecoverable(Exception error) =>
        error is not (OutOfMemoryException or StackOverflowException or AccessViolationException);

    private static string Classify(Exception error, CancellationToken token) => error switch
    {
        OperationCanceledException when token.IsCancellationRequested => "Canceled",
        OperationCanceledException or TimeoutException or TimeoutRejectedException => "Timeout",
        HttpRequestException { HttpRequestError: HttpRequestError.ConfigurationLimitExceeded } => "InvalidResponse",
        HttpRequestException { StatusCode: not null } => "HttpFailure",
        HttpRequestException => "NetworkFailure",
        JsonException => "InvalidResponse",
        ArgumentException => "InvalidArgument",
        _ => ProviderLog.ClassifyApiError(error) ?? "Failure",
    };

    private sealed class Frame
    {
        private readonly ILogger<TClient> _logger;
        private readonly string _operation;
        private readonly bool _logEnabled;
        private readonly long _started = Stopwatch.GetTimestamp();
        private int _completed;

        internal Frame(ILogger<TClient> logger, string operation, bool logEnabled, Activity? activity,
            CancellationToken token)
        {
            _logger = logger;
            _operation = operation;
            Token = token;
            _logEnabled = logEnabled;
            Activity = activity;
            if (activity?.IsAllDataRequested == true)
            {
                activity.SetTag("pons.provider", ProviderLog.Provider);
                activity.SetTag("pons.operation", operation);
            }
        }

        internal CancellationToken Token { get; }
        internal Activity? Activity { get; }

        internal void Complete(string outcome)
        {
            if (Interlocked.Exchange(ref _completed, 1) != 0)
            {
                return;
            }
            try
            {
                if (Activity?.IsAllDataRequested == true)
                {
                    Activity.SetTag("pons.outcome", outcome);
                    if (outcome is not ("Success" or "Canceled" or "Abandoned"))
                    {
                        Activity.SetStatus(ActivityStatusCode.Error);
                    }
                }
                if (_logEnabled && _logger.IsEnabled(LogLevel.Debug))
                {
                    var durationMs = Stopwatch.GetElapsedTime(_started).TotalMilliseconds;
                    ProviderLog.Completed(_logger, ProviderLog.Provider, _operation, outcome, durationMs);
                }
            }
            finally
            {
                Activity?.Dispose();
            }
        }
    }

    private sealed class ObservedEnumerable<T>(ClientOperationDiagnostics<TClient> owner, string operation,
        IAsyncEnumerable<T> source, CancellationToken methodToken) : IAsyncEnumerable<T>
    {
        public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default) =>
            owner.IsEnabled
                ? new ObservedEnumerator<T>(owner, operation, source, methodToken, cancellationToken)
                : source.GetAsyncEnumerator(cancellationToken);
    }

    private sealed class ObservedEnumerator<T>(ClientOperationDiagnostics<TClient> owner, string operation,
        IAsyncEnumerable<T> source, CancellationToken methodToken, CancellationToken enumerationToken) : IAsyncEnumerator<T>
    {
        private IAsyncEnumerator<T>? _inner;
        private CancellationTokenSource? _linked;
        private Frame? _frame;
        private CancellationToken _token;
        private string _outcome = "Abandoned";
        private bool _started;
        private bool _disposed;

        public T Current => _inner!.Current;

        public ValueTask<bool> MoveNextAsync()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            var parent = Activity.Current;
            try
            {
                if (!_started)
                {
                    _started = true;
                    _token = methodToken;
                    if (enumerationToken.CanBeCanceled && enumerationToken != methodToken)
                    {
                        _linked = CancellationTokenSource.CreateLinkedTokenSource(methodToken, enumerationToken);
                        _token = _linked.Token;
                    }
                    _frame = owner.Begin(operation, _token);
                    _inner = source.GetAsyncEnumerator(_token);
                }
                else if (_frame?.Activity is { } activity)
                {
                    Activity.Current = activity;
                }
                var pending = _inner!.MoveNextAsync();
                return _frame is null ? pending : FinishMoveAsync(pending);
            }
            catch (Exception error) when (IsRecoverable(error))
            {
                _outcome = Classify(error, _token);
                _frame?.Complete(_outcome);
                throw;
            }
            finally
            {
                Activity.Current = parent;
            }
        }

        private async ValueTask<bool> FinishMoveAsync(ValueTask<bool> pending)
        {
            try
            {
                var moved = await pending.ConfigureAwait(false);
                if (!moved)
                {
                    _outcome = "Success";
                }
                return moved;
            }
            catch (Exception error) when (IsRecoverable(error))
            {
                _outcome = Classify(error, _token);
                _frame!.Complete(_outcome);
                throw;
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            var parent = Activity.Current;
            if (_frame?.Activity is { } activity)
            {
                Activity.Current = activity;
            }
            try
            {
                if (_inner is not null)
                {
                    await _inner.DisposeAsync().ConfigureAwait(false);
                }
            }
            catch (Exception error) when (IsRecoverable(error))
            {
                _outcome = Classify(error, _token);
                throw;
            }
            finally
            {
                try
                {
                    _frame?.Complete(_token.IsCancellationRequested && _outcome == "Abandoned" ? "Canceled" : _outcome);
                }
                finally
                {
                    _linked?.Dispose();
                    Activity.Current = parent;
                }
            }
        }
    }
}

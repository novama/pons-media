global using ProviderLog = Pons.Tautulli.Observability.ClientLog;
using Microsoft.Extensions.Logging;

namespace Pons.Tautulli.Observability;

internal static partial class ClientLog
{
    internal const string Provider = "Tautulli";
    internal const string SourceName = "Pons.Tautulli";

    [LoggerMessage(EventId = 7001, EventName = "OperationCompleted", Level = LogLevel.Debug,
        Message = "{Provider} {Operation} completed with {Outcome} in {DurationMs} ms")]
    internal static partial void Completed(ILogger logger, string provider, string operation, string outcome, double durationMs);

    internal static string? ClassifyApiError(Exception error) => error is TautulliException api
        ? api.IsInvalidResponse ? "InvalidResponse"
        : api.StatusCode is { } status ? (int)status is >= 200 and < 300 ? "ApiFailure" : "HttpFailure" : "InvalidResponse"
        : null;
}

global using ProviderLog = Pons.Seerr.Observability.ClientLog;
using Microsoft.Extensions.Logging;

namespace Pons.Seerr.Observability;

internal static partial class ClientLog
{
    internal const string Provider = "Seerr";
    internal const string SourceName = "Pons.Seerr";

    [LoggerMessage(EventId = 8001, EventName = "OperationCompleted", Level = LogLevel.Debug,
        Message = "{Provider} {Operation} completed with {Outcome} in {DurationMs} ms")]
    internal static partial void Completed(ILogger logger, string provider, string operation, string outcome, double durationMs);

    internal static string? ClassifyApiError(Exception error) => error is SeerrException api
        ? api.StatusCode is { } status ? (int)status is >= 200 and < 300 ? "ApiFailure" : "HttpFailure" : "InvalidResponse"
        : null;
}

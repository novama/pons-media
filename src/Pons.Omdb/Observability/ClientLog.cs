global using ProviderLog = Pons.Omdb.Observability.ClientLog;
using Microsoft.Extensions.Logging;

namespace Pons.Omdb.Observability;

internal static partial class ClientLog
{
    internal const string Provider = "Omdb";
    internal const string SourceName = "Pons.Omdb";

    [LoggerMessage(EventId = 9001, EventName = "OperationCompleted", Level = LogLevel.Debug,
        Message = "{Provider} {Operation} completed with {Outcome} in {DurationMs} ms")]
    internal static partial void Completed(ILogger logger, string provider, string operation, string outcome, double durationMs);

    internal static string? ClassifyApiError(Exception error) => error is OmdbException api
        ? api.StatusCode is { } status ? (int)status is >= 200 and < 300 ? "ApiFailure" : "HttpFailure" : "InvalidResponse"
        : null;
}

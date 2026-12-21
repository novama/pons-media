namespace Pons.Radarr.Serialization;

internal sealed record RadarrAddValidationError(string? PropertyName, string? ErrorCode, string? ErrorMessage);

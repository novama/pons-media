namespace Pons.Sonarr.Serialization;

internal sealed record SonarrAddValidationError(string? PropertyName, string? ErrorCode, string? ErrorMessage);

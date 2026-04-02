namespace SasdInstaller.Core.Validation;

/// <summary>
/// Ein einzelner Validierungshinweis.
/// </summary>
public sealed class ValidationMessage
{
    /// <summary>Technischer Fehlercode.</summary>
    public string Code { get; init; } = string.Empty;
    /// <summary>Lesbarer Text für den Benutzer oder Entwickler.</summary>
    public string Message { get; init; } = string.Empty;
    /// <summary>Optionales Feld, auf das sich der Fehler bezieht.</summary>
    public string? Field { get; init; }
}

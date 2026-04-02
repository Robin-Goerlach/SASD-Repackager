namespace SasdInstaller.Core.Validation;

/// <summary>
/// Ergebnis einer Validierung.
/// </summary>
public sealed class ValidationResult
{
    /// <summary>Fehlermeldungen.</summary>
    public List<ValidationMessage> Errors { get; } = new();
    /// <summary>Warnmeldungen.</summary>
    public List<ValidationMessage> Warnings { get; } = new();
    /// <summary>Bequeme Auswertung, ob die Validierung erfolgreich war.</summary>
    public bool IsValid => Errors.Count == 0;
}

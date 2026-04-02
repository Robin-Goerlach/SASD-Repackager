namespace SasdInstaller.Core.Definitions;

/// <summary>
/// Beschreibt den Wurzelpfad für spätere Dateiquellen.
/// </summary>
public sealed class FileDefinition
{
    /// <summary>Wurzelpfad für Quell-Dateien.</summary>
    public string SourceRoot { get; init; } = string.Empty;
}

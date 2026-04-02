namespace SasdInstaller.Core.Definitions;

/// <summary>
/// Standard-Registry-Ziele für spätere Erweiterungen.
/// </summary>
public sealed class RegistryDefinition
{
    /// <summary>Standard-Root für Benutzerkontext.</summary>
    public string? AppRoot { get; init; }
    /// <summary>Standard-Root für Maschinenkontext.</summary>
    public string? AppRootMachine { get; init; }
}

namespace SasdInstaller.Core.Definitions;

/// <summary>
/// Referenzen auf optionale SQL-Skripte für spätere Ausbaustufen.
/// </summary>
public sealed class SqlScriptsDefinition
{
    /// <summary>Pfad zum Schema-Skript.</summary>
    public string? CreateSchema { get; init; }
    /// <summary>Pfad zum View-Skript.</summary>
    public string? CreateViews { get; init; }
    /// <summary>Pfad zum Trigger-Skript.</summary>
    public string? CreateTriggers { get; init; }
    /// <summary>Pfad zu Seed-Daten.</summary>
    public string? SeedData { get; init; }
}

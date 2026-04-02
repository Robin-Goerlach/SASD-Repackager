namespace SasdInstaller.Core.Definitions;

/// <summary>
/// Enthält Standardpfade für unterschiedliche Installationskontexte.
/// </summary>
public sealed class PathsDefinition
{
    /// <summary>Standardpfad für per-user Installation.</summary>
    public string DefaultPerUser { get; init; } = string.Empty;
    /// <summary>Standardpfad für systemweite Installation.</summary>
    public string DefaultPerMachine { get; init; } = string.Empty;
    /// <summary>Ob der Pfad manuell geändert werden darf.</summary>
    public bool AllowCustomPath { get; init; } = true;
}

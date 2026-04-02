using SasdInstaller.Core.Enums;

namespace SasdInstaller.Core.Definitions;

/// <summary>
/// Beschreibt allgemeines Verhalten des Wizards.
/// </summary>
public sealed class BehaviorDefinition
{
    /// <summary>Standardwert für die Installationsart.</summary>
    public InstallMode DefaultInstallMode { get; init; } = InstallMode.Standard;
    /// <summary>Standardwert für den Installationskontext.</summary>
    public InstallScope DefaultScope { get; init; } = InstallScope.PerUser;
    /// <summary>Ob für PerMachine Administratorrechte verlangt werden sollen.</summary>
    public bool RequireAdminForPerMachine { get; init; }
    /// <summary>Ob ausführliches Logging angeboten werden darf.</summary>
    public bool AllowVerboseLogging { get; init; }
    /// <summary>Ob das Schreiben einer Logdatei angeboten werden darf.</summary>
    public bool AllowLogToFile { get; init; }
    /// <summary>Voreinstellung für Logdatei an/aus.</summary>
    public bool DefaultLogToFile { get; init; }
    /// <summary>Voreinstellung für ausführliches Logging.</summary>
    public bool DefaultVerboseLogging { get; init; }
    /// <summary>Ob auf einer späteren Progress-Seite Details gezeigt werden sollen.</summary>
    public bool ShowProgressDetails { get; init; }
    /// <summary>Ob der Benutzer die Installation abbrechen darf.</summary>
    public bool AllowCancelDuringInstall { get; init; }
}

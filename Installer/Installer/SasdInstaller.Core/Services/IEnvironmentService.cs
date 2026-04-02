namespace SasdInstaller.Core.Services;

/// <summary>
/// Kapselt Zugriff auf Umgebungs- und Windows-bezogene Informationen.
/// </summary>
public interface IEnvironmentService
{
    /// <summary>Prüft, ob der aktuelle Prozess erhöht läuft.</summary>
    bool IsCurrentProcessElevated();
    /// <summary>Liefert den aktuellen Benutzernamen.</summary>
    string GetCurrentUserName();
    /// <summary>Expandiert Umgebungsvariablen wie %ProgramFiles%.</summary>
    string ExpandEnvironmentVariables(string input);
}

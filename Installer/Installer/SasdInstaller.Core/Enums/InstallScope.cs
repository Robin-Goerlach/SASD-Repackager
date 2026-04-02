namespace SasdInstaller.Core.Enums;

/// <summary>
/// Beschreibt, ob die Installation pro Benutzer oder systemweit erfolgen soll.
/// </summary>
public enum InstallScope
{
    /// <summary>
    /// Installation nur für den aktuellen Benutzer.
    /// </summary>
    PerUser = 0,

    /// <summary>
    /// Installation für alle Benutzer des Systems.
    /// </summary>
    PerMachine = 1
}

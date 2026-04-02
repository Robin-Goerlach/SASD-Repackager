namespace SasdInstaller.Core.Enums;

/// <summary>
/// Beschreibt, ob der Assistent mit Standardwerten arbeitet oder dem Benutzer mehr Felder anbietet.
/// </summary>
public enum InstallMode
{
    /// <summary>
    /// Standardinstallation mit vordefinierten Werten.
    /// </summary>
    Standard = 0,

    /// <summary>
    /// Benutzerdefinierte Installation mit mehr Einfluss des Benutzers.
    /// </summary>
    Custom = 1
}

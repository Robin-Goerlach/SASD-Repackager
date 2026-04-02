namespace SasdInstaller.Core.Enums;

/// <summary>
/// Root-Hive-Auswahl für spätere Registry-Operationen.
/// </summary>
public enum RegistryRootMode
{
    /// <summary>HKEY_CURRENT_USER.</summary>
    CurrentUser = 0,
    /// <summary>HKEY_LOCAL_MACHINE.</summary>
    LocalMachine = 1,
    /// <summary>Automatische Auswahl abhängig vom Installationskontext.</summary>
    Auto = 2
}

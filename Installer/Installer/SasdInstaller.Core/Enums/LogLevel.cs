namespace SasdInstaller.Core.Enums;

/// <summary>
/// Log-Stufen für interne und spätere Installationsprotokolle.
/// </summary>
public enum LogLevel
{
    /// <summary>Sehr ausführliche Ablaufdetails.</summary>
    Trace = 0,
    /// <summary>Debug-Informationen.</summary>
    Debug = 1,
    /// <summary>Normale Informationen.</summary>
    Info = 2,
    /// <summary>Warnungen.</summary>
    Warning = 3,
    /// <summary>Fehler.</summary>
    Error = 4
}

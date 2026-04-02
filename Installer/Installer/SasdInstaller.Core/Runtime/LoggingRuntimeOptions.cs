namespace SasdInstaller.Core.Runtime;

/// <summary>
/// Laufzeitwerte für Logging.
/// </summary>
public sealed class LoggingRuntimeOptions
{
    /// <summary>Ob eine Logdatei geschrieben werden soll.</summary>
    public bool LogToFile { get; set; }
    /// <summary>Ob ausführliche Meldungen gezeigt werden sollen.</summary>
    public bool VerboseLogging { get; set; }
    /// <summary>Pfad der Logdatei.</summary>
    public string LogFilePath { get; set; } = string.Empty;
}

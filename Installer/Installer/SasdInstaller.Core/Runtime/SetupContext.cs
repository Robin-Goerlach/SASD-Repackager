namespace SasdInstaller.Core.Runtime;

/// <summary>
/// Zentraler Laufzeitkontext des Wizards.
/// </summary>
public sealed class SetupContext
{
    /// <summary>Produktwerte zur Laufzeit.</summary>
    public ProductRuntimeInfo Product { get; } = new();
    /// <summary>Installationsoptionen.</summary>
    public InstallRuntimeOptions Install { get; } = new();
    /// <summary>Logging-Optionen.</summary>
    public LoggingRuntimeOptions Logging { get; } = new();
    /// <summary>Shortcut-Optionen.</summary>
    public ShortcutRuntimeOptions Shortcuts { get; } = new();
    /// <summary>Komponentenauswahl.</summary>
    public Dictionary<string, ComponentSelection> Components { get; } = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>Optionale Datenbankwerte.</summary>
    public DatabaseSetupOptions? Database { get; set; }
    /// <summary>Freie Laufzeitvariablen.</summary>
    public Dictionary<string, string> Variables { get; } = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>Gesammelte Warnungen.</summary>
    public List<string> Warnings { get; } = new();
    /// <summary>Gesammelte Fehler.</summary>
    public List<string> Errors { get; } = new();
    /// <summary>Ob der Prozess erhöht läuft.</summary>
    public bool IsAdmin { get; set; }
    /// <summary>Name des aktuellen Benutzers.</summary>
    public string CurrentUserName { get; set; } = string.Empty;
    /// <summary>Bevorzugte UI-Kultur wie de-DE oder en-US.</summary>
    public string PreferredCulture { get; set; } = "de-DE";
}

using SasdInstaller.Core.Enums;

namespace SasdInstaller.Core.Definitions;

/// <summary>
/// Beschreibt spätere Datenbank-Fähigkeiten und Standardwerte.
/// </summary>
public sealed class DatabaseDefinition
{
    /// <summary>Ob das Produkt grundsätzlich eine Datenbank braucht.</summary>
    public bool Required { get; init; }
    /// <summary>Unterstützte Engines.</summary>
    public IReadOnlyList<DatabaseEngine> SupportedEngines { get; init; } = Array.Empty<DatabaseEngine>();
    /// <summary>Voreingestellte Engine.</summary>
    public DatabaseEngine DefaultEngine { get; init; } = DatabaseEngine.PostgreSql;
    /// <summary>Voreingestellter Hostname.</summary>
    public string DefaultHost { get; init; } = "localhost";
    /// <summary>Voreingestellter Port.</summary>
    public int DefaultPort { get; init; }
    /// <summary>Voreingestellter Datenbankname.</summary>
    public string DefaultDatabase { get; init; } = string.Empty;
    /// <summary>Voreingestelltes Schema.</summary>
    public string DefaultSchema { get; init; } = string.Empty;
    /// <summary>Voreingestellter Admin-Benutzer.</summary>
    public string DefaultAdminUser { get; init; } = string.Empty;
    /// <summary>Voreingestellter App-Benutzer.</summary>
    public string DefaultAppUser { get; init; } = string.Empty;
    /// <summary>Ob Datenbankerzeugung erlaubt ist.</summary>
    public bool AllowCreateDatabase { get; init; }
    /// <summary>Ob App-Benutzer angelegt werden darf.</summary>
    public bool AllowCreateAppUser { get; init; }
    /// <summary>Ob Schema-Installation erlaubt ist.</summary>
    public bool AllowInstallSchema { get; init; }
    /// <summary>Ob Views installiert werden dürfen.</summary>
    public bool AllowInstallViews { get; init; }
    /// <summary>Ob Trigger installiert werden dürfen.</summary>
    public bool AllowInstallTriggers { get; init; }
    /// <summary>Ob Seed-Daten installiert werden dürfen.</summary>
    public bool AllowSeedData { get; init; }
    /// <summary>Standardwert für Datenbankerzeugung.</summary>
    public bool DefaultCreateDatabase { get; init; }
    /// <summary>Standardwert für App-Benutzererzeugung.</summary>
    public bool DefaultCreateAppUser { get; init; }
    /// <summary>Standardwert für Schema-Installation.</summary>
    public bool DefaultInstallSchema { get; init; }
    /// <summary>Standardwert für View-Installation.</summary>
    public bool DefaultInstallViews { get; init; }
    /// <summary>Standardwert für Trigger-Installation.</summary>
    public bool DefaultInstallTriggers { get; init; }
    /// <summary>Standardwert für Seed-Daten.</summary>
    public bool DefaultSeedData { get; init; }
    /// <summary>Ob vor der Installation zwingend ein Verbindungstest erfolgen soll.</summary>
    public bool RequireTestConnection { get; init; }
}

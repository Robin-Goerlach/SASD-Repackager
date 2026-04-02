namespace SasdInstaller.Core.Definitions;

/// <summary>
/// Beschreibt, welche Felder auf einer späteren Datenbankseite sichtbar sind.
/// </summary>
public sealed class DatabaseUiDefinition
{
    /// <summary>Engine-Feld anzeigen.</summary>
    public bool ShowEngine { get; init; } = true;
    /// <summary>Host-Feld anzeigen.</summary>
    public bool ShowHost { get; init; } = true;
    /// <summary>Port-Feld anzeigen.</summary>
    public bool ShowPort { get; init; } = true;
    /// <summary>Datenbankname-Feld anzeigen.</summary>
    public bool ShowDatabaseName { get; init; } = true;
    /// <summary>Schema-Feld anzeigen.</summary>
    public bool ShowSchema { get; init; } = true;
    /// <summary>Admin-Benutzer anzeigen.</summary>
    public bool ShowAdminUser { get; init; } = true;
    /// <summary>Admin-Passwort anzeigen.</summary>
    public bool ShowAdminPassword { get; init; } = true;
    /// <summary>App-Benutzer anzeigen.</summary>
    public bool ShowAppUser { get; init; } = true;
    /// <summary>App-Passwort anzeigen.</summary>
    public bool ShowAppPassword { get; init; } = true;
    /// <summary>Checkbox für Datenbankerzeugung anzeigen.</summary>
    public bool ShowCreateDatabase { get; init; } = true;
    /// <summary>Checkbox für App-Benutzererzeugung anzeigen.</summary>
    public bool ShowCreateAppUser { get; init; } = true;
    /// <summary>Checkbox für Schema-Installation anzeigen.</summary>
    public bool ShowInstallSchema { get; init; } = true;
    /// <summary>Checkbox für Views anzeigen.</summary>
    public bool ShowInstallViews { get; init; } = true;
    /// <summary>Checkbox für Trigger anzeigen.</summary>
    public bool ShowInstallTriggers { get; init; } = true;
    /// <summary>Checkbox für Seed-Daten anzeigen.</summary>
    public bool ShowSeedData { get; init; } = true;
}

using SasdInstaller.Core.Enums;

namespace SasdInstaller.Core.Runtime;

/// <summary>
/// Laufzeitoptionen für eine spätere Datenbankkonfiguration.
/// </summary>
public sealed class DatabaseSetupOptions
{
    /// <summary>Gewählte Datenbank-Engine.</summary>
    public DatabaseEngine Engine { get; set; }
    /// <summary>Hostname.</summary>
    public string Host { get; set; } = string.Empty;
    /// <summary>Port.</summary>
    public int Port { get; set; }
    /// <summary>Datenbankname.</summary>
    public string DatabaseName { get; set; } = string.Empty;
    /// <summary>Schema.</summary>
    public string Schema { get; set; } = string.Empty;
    /// <summary>Admin-Benutzername.</summary>
    public string AdminUser { get; set; } = string.Empty;
    /// <summary>Admin-Passwort.</summary>
    public string AdminPassword { get; set; } = string.Empty;
    /// <summary>Anwendungsbenutzername.</summary>
    public string AppUser { get; set; } = string.Empty;
    /// <summary>Anwendungsbenutzerpasswort.</summary>
    public string AppPassword { get; set; } = string.Empty;
    /// <summary>Neue Datenbank anlegen.</summary>
    public bool CreateDatabase { get; set; }
    /// <summary>Neuen App-Benutzer anlegen.</summary>
    public bool CreateAppUser { get; set; }
    /// <summary>Schema installieren.</summary>
    public bool InstallSchema { get; set; }
    /// <summary>Views installieren.</summary>
    public bool InstallViews { get; set; }
    /// <summary>Trigger installieren.</summary>
    public bool InstallTriggers { get; set; }
    /// <summary>Seed-Daten installieren.</summary>
    public bool SeedData { get; set; }
    /// <summary>Ob ein Verbindungstest erfolgreich war.</summary>
    public bool ConnectionTestSucceeded { get; set; }
}

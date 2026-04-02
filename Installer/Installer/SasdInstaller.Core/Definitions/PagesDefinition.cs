namespace SasdInstaller.Core.Definitions;

/// <summary>
/// Schaltet bekannte Wizard-Seiten ein oder aus.
/// </summary>
public sealed class PagesDefinition
{
    /// <summary>Willkommensseite anzeigen.</summary>
    public bool ShowWelcomePage { get; init; } = true;
    /// <summary>Seite zur Installationsart anzeigen.</summary>
    public bool ShowInstallModePage { get; init; } = true;
    /// <summary>Seite zum Installationskontext anzeigen.</summary>
    public bool ShowScopePage { get; init; } = true;
    /// <summary>Seite zum Installationspfad anzeigen.</summary>
    public bool ShowPathPage { get; init; } = true;
    /// <summary>Komponentenseite anzeigen.</summary>
    public bool ShowComponentsPage { get; init; }
    /// <summary>Datenbankseite anzeigen.</summary>
    public bool ShowDatabasePage { get; init; }
    /// <summary>Zusammenfassungsseite anzeigen.</summary>
    public bool ShowSummaryPage { get; init; } = true;
    /// <summary>Abschlussseite anzeigen.</summary>
    public bool ShowFinishPage { get; init; }
}

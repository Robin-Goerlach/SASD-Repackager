namespace SasdInstaller.UI.Wpf.Localization;

/// <summary>
/// Sehr bewusst einfache, paketfreie Lokalisierungsschicht für die Installer-UI.
/// </summary>
public sealed class InstallerLocalizationService : ILocalizationService
{
    private readonly Dictionary<string, Dictionary<string, string>> _resources;
    private string _currentCultureName = "de-DE";

    /// <summary>
    /// Initialisiert die statischen Sprachressourcen.
    /// </summary>
    public InstallerLocalizationService()
    {
        SupportedLanguages = new List<LanguageOption>
        {
            new("de-DE", "Deutsch"),
            new("en-US", "English")
        };

        _resources = CreateResources();
    }

    public event EventHandler? CultureChanged;

    public string CurrentCultureName => _currentCultureName;

    public IReadOnlyList<LanguageOption> SupportedLanguages { get; }

    public void SetCulture(string cultureName)
    {
        if (string.IsNullOrWhiteSpace(cultureName))
            cultureName = "en-US";

        if (string.Equals(_currentCultureName, cultureName, StringComparison.OrdinalIgnoreCase))
            return;

        _currentCultureName = cultureName;
        CultureChanged?.Invoke(this, EventArgs.Empty);
    }

    public string GetString(string key)
    {
        if (_resources.TryGetValue(_currentCultureName, out var exact) && exact.TryGetValue(key, out var value))
            return value;

        var neutral = TryGetNeutralCulture(_currentCultureName);
        if (neutral is not null && _resources.TryGetValue(neutral, out var neutralMap) && neutralMap.TryGetValue(key, out value))
            return value;

        if (_resources.TryGetValue("en-US", out var english) && english.TryGetValue(key, out value))
            return value;

        return key;
    }

    private static string? TryGetNeutralCulture(string cultureName)
    {
        var index = cultureName.IndexOf('-');
        return index > 0 ? cultureName[..index] : null;
    }

    private static Dictionary<string, Dictionary<string, string>> CreateResources()
    {
        return new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase)
        {
            ["de-DE"] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Common.Back"] = "Zurück",
                ["Common.Next"] = "Weiter",
                ["Common.Cancel"] = "Abbrechen",
                ["Common.Install"] = "Installieren",
                ["Common.Close"] = "Schließen",
                ["Common.Language"] = "Sprache",
                ["Common.Yes"] = "Ja",
                ["Common.No"] = "Nein",
                ["Sidebar.Context"] = "Setup-Kontext",
                ["Sidebar.Status"] = "Status",
                ["Sidebar.Ready"] = "Bitte prüfen Sie die Angaben Schritt für Schritt.",
                ["Footer.Welcome.Lead"] = "Klare Führung statt lauter Effekte",
                ["Footer.Welcome.Sub"] = "Die ersten Seiten bauen Vertrauen auf und erklären den nächsten Schritt ohne unnötige Überfrachtung.",
                ["Footer.InstallMode.Lead"] = "Installationsmodus sauber trennen",
                ["Footer.InstallMode.Sub"] = "Standard und benutzerdefiniert werden visuell als klare Entscheidungen mit ruhigen Karten dargestellt.",
                ["Footer.Scope.Lead"] = "Ziel und Rechte früh sichtbar machen",
                ["Footer.Scope.Sub"] = "Benutzerkontext, Zielpfad und Adminhinweise bleiben logisch nachvollziehbar.",
                ["Footer.Path.Lead"] = "Zielpfad mit Kontext verstehen",
                ["Footer.Path.Sub"] = "Empfohlene Ordner und Hinweise zu Schreibrechten werden ruhig und verständlich dargestellt.",
                ["Footer.Components.Lead"] = "Installationsumfang präzise steuern",
                ["Footer.Components.Sub"] = "Komponenten, Gruppen und Speicherbedarf bleiben nachvollziehbar getrennt.",
                ["Footer.Summary.Lead"] = "Vor dem Start klar prüfen",
                ["Footer.Summary.Sub"] = "Die Zusammenfassung zeigt Umfang, Ziel und Komponenten in einer ruhigen Review-Ansicht.",
                ["Footer.Progress.Lead"] = "Ruhige Fortschrittsdarstellung",
                ["Footer.Progress.Sub"] = "Status, Fortschritt und Detailinformation werden klar voneinander getrennt.",
                ["Footer.Finish.Lead"] = "Sauberer Abschluss mit Vertrauen",
                ["Footer.Finish.Sub"] = "Ergebnis, nächste Schritte und wichtige Hinweise werden ruhig und ohne Überladung dargestellt.",
                ["Validation.PathRequired"] = "Bitte geben Sie ein Installationsverzeichnis an.",
                ["Validation.ComponentMainRequired"] = "Das Hauptprogramm ist eine Pflichtkomponente und kann nicht deaktiviert werden.",
                ["InstallMode.Standard.Title"] = "Standardinstallation",
                ["InstallMode.Standard.Body"] = "Empfohlene Einstellungen, sinnvoller Zielpfad und typischer Lieferumfang für die meisten Benutzer.",
                ["InstallMode.Custom.Title"] = "Benutzerdefinierte Installation",
                ["InstallMode.Custom.Body"] = "Erweiterte Steuerung für Zielpfad, Komponenten und spätere Plattformschritte.",
                ["Scope.PerUser.Title"] = "Nur für aktuellen Benutzer",
                ["Scope.PerUser.Body"] = "Kein systemweiter Eingriff. Gut für lokale oder nicht-administrative Installationen.",
                ["Scope.PerMachine.Title"] = "Für alle Benutzer",
                ["Scope.PerMachine.Body"] = "Systemweite Installation mit zentralem Zielpfad. In der Regel sind Administratorrechte erforderlich.",
                ["Components.Section.Title"] = "Installationsumfang",
                ["Components.Section.Body"] = "Wählen Sie die Bestandteile des Zielsystems. Pflichtkomponenten bleiben gesichert, optionale Bestandteile können passend zur Umgebung ergänzt oder weggelassen werden.",
                ["Components.Storage.Title"] = "Geschätzter Speicherbedarf",
                ["Components.Storage.Body"] = "Die Werte sind bewusst grob gehalten und dienen der transparenten Orientierung vor der eigentlichen Installation.",
                ["Progress.Title"] = "Aktueller Installationsstatus",
                ["Progress.Body"] = "Diese Version simuliert einen realistischen Ablauf. In der nächsten technischen Ausbaustufe wird dieselbe Oberfläche an die echte Installations-Engine gekoppelt.",
                ["Progress.Step.Validate"] = "Installationskonfiguration wird geprüft",
                ["Progress.Step.Validate.Detail"] = "Modus, Zielpfad, Rechte und Lokalisierungswerte werden konsistent aufbereitet.",
                ["Progress.Step.Directory"] = "Zielverzeichnisse werden vorbereitet",
                ["Progress.Step.Directory.Detail"] = "Die spätere Engine würde an dieser Stelle Verzeichnisse anlegen und Schreibrechte prüfen.",
                ["Progress.Step.CopyMain"] = "Hauptprogramm wird vorgesehen",
                ["Progress.Step.CopyMain.Detail"] = "Kernanwendung und Basiskonfiguration würden jetzt in den Zielpfad übernommen.",
                ["Progress.Step.CopyDocs"] = "Dokumentation wird vorgesehen",
                ["Progress.Step.CopyDocs.Detail"] = "Optionale Dokumentation wird in das spätere Zielsystem eingeplant.",
                ["Progress.Step.CopyExamples"] = "Beispieldateien werden vorgesehen",
                ["Progress.Step.CopyExamples.Detail"] = "Beispiele und Demonstrationsdaten würden an dieser Stelle eingeplant werden.",
                ["Progress.Step.Shortcuts"] = "Verknüpfungen werden vorbereitet",
                ["Progress.Step.Shortcuts.Detail"] = "Desktop- und Startmenüeinträge würden in einer echten Engine jetzt angelegt werden.",
                ["Progress.Step.Finalize"] = "Installationssitzung wird abgeschlossen",
                ["Progress.Step.Finalize.Detail"] = "Zusammenfassung, Logging und Abschlussinformationen werden konsistent vorbereitet.",
                ["Progress.Tag.Plan"] = "Plan",
                ["Progress.Tag.Feedback"] = "Rückmeldung",
                ["Progress.Tag.Ready"] = "Ausbaupfad",
                ["Finish.ResultTitle"] = "UI- und Lokalisierungskonzept erfolgreich integriert",
                ["Finish.ResultBody"] = "Der Installer besitzt nun eine geführte Sidebar, lokalisierbare UI-Texte, eine gruppierte Komponentenwahl, eine realistische Fortschrittsansicht und einen ruhigen Abschlussbildschirm.",
                ["Finish.Next.Title"] = "Nächste technische Ausbauschritte",
                ["Finish.Next.Item1"] = "Execution-Engine an die Progress-Seite koppeln",
                ["Finish.Next.Item2"] = "setup.ini um weitere lokalisierte Sektionen ergänzen",
                ["Finish.Next.Item3"] = "Datenbank- und Validierungsdialoge im gleichen Stil ausbauen",
                ["Summary.SectionTitle"] = "Zusammenfassung der gewählten Konfiguration",
                ["Summary.SectionBody"] = "Vor dem Installationsstart sollten alle grundlegenden Entscheidungen noch einmal ruhig und nachvollziehbar geprüft werden."
            },
            ["en-US"] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Common.Back"] = "Back",
                ["Common.Next"] = "Next",
                ["Common.Cancel"] = "Cancel",
                ["Common.Install"] = "Install",
                ["Common.Close"] = "Close",
                ["Common.Language"] = "Language",
                ["Common.Yes"] = "Yes",
                ["Common.No"] = "No",
                ["Sidebar.Context"] = "Setup context",
                ["Sidebar.Status"] = "Status",
                ["Sidebar.Ready"] = "Please review the information step by step.",
                ["Footer.Welcome.Lead"] = "Clear guidance instead of loud effects",
                ["Footer.Welcome.Sub"] = "The first pages build trust and explain the next step without unnecessary overload.",
                ["Footer.InstallMode.Lead"] = "Separate install modes clearly",
                ["Footer.InstallMode.Sub"] = "Standard and custom are presented as clear choices with calm selection cards.",
                ["Footer.Scope.Lead"] = "Make target and permissions visible early",
                ["Footer.Scope.Sub"] = "User scope, target path and admin hints remain logically understandable.",
                ["Footer.Path.Lead"] = "Understand the destination path in context",
                ["Footer.Path.Sub"] = "Recommended folders and write access notes are presented calmly and clearly.",
                ["Footer.Components.Lead"] = "Control installation scope precisely",
                ["Footer.Components.Sub"] = "Components, groups and disk footprint remain easy to understand.",
                ["Footer.Summary.Lead"] = "Review clearly before starting",
                ["Footer.Summary.Sub"] = "The summary shows scope, target and components in a calm review screen.",
                ["Footer.Progress.Lead"] = "Calm progress presentation",
                ["Footer.Progress.Sub"] = "Status, progress and detail information are clearly separated.",
                ["Footer.Finish.Lead"] = "Confident completion with trust",
                ["Footer.Finish.Sub"] = "Outcome, next steps and important notes are shown calmly and without overload.",
                ["Validation.PathRequired"] = "Please enter an installation directory.",
                ["Validation.ComponentMainRequired"] = "The main program is a required component and cannot be disabled.",
                ["InstallMode.Standard.Title"] = "Standard installation",
                ["InstallMode.Standard.Body"] = "Recommended settings, a sensible target path and a typical scope for most users.",
                ["InstallMode.Custom.Title"] = "Custom installation",
                ["InstallMode.Custom.Body"] = "Extended control over target path, components and later platform-specific steps.",
                ["Scope.PerUser.Title"] = "Current user only",
                ["Scope.PerUser.Body"] = "No system-wide impact. Suitable for local or non-administrative installations.",
                ["Scope.PerMachine.Title"] = "All users",
                ["Scope.PerMachine.Body"] = "System-wide installation with a central target path. Administrator rights are usually required.",
                ["Components.Section.Title"] = "Installation scope",
                ["Components.Section.Body"] = "Select the parts of the target system. Required components stay protected while optional parts can be added or omitted depending on the environment.",
                ["Components.Storage.Title"] = "Estimated disk footprint",
                ["Components.Storage.Body"] = "The numbers are intentionally rough and serve as transparent guidance before the actual installation.",
                ["Progress.Title"] = "Current installation status",
                ["Progress.Body"] = "This version simulates a realistic flow. In the next technical stage, the same surface will be connected to the actual installation engine.",
                ["Progress.Step.Validate"] = "Installation configuration is being validated",
                ["Progress.Step.Validate.Detail"] = "Mode, target path, permissions and localization values are prepared consistently.",
                ["Progress.Step.Directory"] = "Destination folders are being prepared",
                ["Progress.Step.Directory.Detail"] = "The later engine would create directories and verify write access at this point.",
                ["Progress.Step.CopyMain"] = "Main program is being planned",
                ["Progress.Step.CopyMain.Detail"] = "The core application and base configuration would now be transferred to the destination.",
                ["Progress.Step.CopyDocs"] = "Documentation is being planned",
                ["Progress.Step.CopyDocs.Detail"] = "Optional documentation is being included in the target system plan.",
                ["Progress.Step.CopyExamples"] = "Sample files are being planned",
                ["Progress.Step.CopyExamples.Detail"] = "Examples and demonstration data would now be scheduled.",
                ["Progress.Step.Shortcuts"] = "Shortcuts are being prepared",
                ["Progress.Step.Shortcuts.Detail"] = "Desktop and start menu entries would be created by the real engine at this point.",
                ["Progress.Step.Finalize"] = "Installation session is being finalized",
                ["Progress.Step.Finalize.Detail"] = "Summary, logging and completion details are prepared consistently.",
                ["Progress.Tag.Plan"] = "Plan",
                ["Progress.Tag.Feedback"] = "Feedback",
                ["Progress.Tag.Ready"] = "Next stage",
                ["Finish.ResultTitle"] = "UI and localization concept integrated successfully",
                ["Finish.ResultBody"] = "The installer now includes a guided sidebar, localizable UI texts, grouped component selection, a realistic progress surface and a calm completion screen.",
                ["Finish.Next.Title"] = "Next technical steps",
                ["Finish.Next.Item1"] = "Connect the execution engine to the progress page",
                ["Finish.Next.Item2"] = "Extend setup.ini with more localized sections",
                ["Finish.Next.Item3"] = "Expand database and validation dialogs in the same style",
                ["Summary.SectionTitle"] = "Summary of the selected configuration",
                ["Summary.SectionBody"] = "Before starting installation, all key decisions should be reviewed once more in a calm and traceable way."
            }
        };
    }
}

using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// Abschlussseite im gleichen Enterprise-Stil.
/// </summary>
public sealed class FinishPageViewModel : WizardPageViewModelBase
{
    public FinishPageViewModel(WizardState wizardState) : base(wizardState)
    {
    }

    public override string Title => "Installation bereit abgeschlossen zu werden";
    public override string Description => "Die Oberfläche demonstriert jetzt Welcome, Auswahlseiten, Summary, Fortschritt und Abschluss im gleichen Gestaltungsstil. Als nächster Schritt wird die echte Installations-Engine angeschlossen.";
    public override string StepTitle => "Abschluss";
    public override string StepGlyph => "\uE73E";
    public override string StepCaption => "Ergebnis und nächste Schritte";
    public override bool CanGoBack => false;
    public string ResultTitle => "UI-/UX-Konzept erfolgreich integriert";
    public string ResultSummary => "Der Installer besitzt nun eine sichtbar geführte Sidebar, Komponentenwahl, eine hochwertige Progress-Seite und einen klaren Abschlussbildschirm.";
}

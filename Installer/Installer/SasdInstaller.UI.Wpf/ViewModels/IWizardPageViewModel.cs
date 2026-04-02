using SasdInstaller.Core.Validation;

namespace SasdInstaller.UI.Wpf.ViewModels;

/// <summary>
/// Gemeinsamer Vertrag für alle Wizard-Seiten.
/// </summary>
public interface IWizardPageViewModel
{
    /// <summary>
    /// Großer Seitentitel in der rechten Hauptfläche.
    /// </summary>
    string Title { get; }

    /// <summary>
    /// Kurze Einordnung unterhalb des Seitentitels.
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Kurzer Titel in der Schrittleiste.
    /// </summary>
    string StepTitle { get; }

    /// <summary>
    /// Symbolischer Icon-Schlüssel für die Sidebar und Seitenelemente.
    /// </summary>
    string StepGlyph { get; }

    /// <summary>
    /// Optionaler kurzer Nebentext in der Schrittleiste.
    /// </summary>
    string StepCaption { get; }

    /// <summary>Ob Weiter erlaubt ist.</summary>
    bool CanGoNext { get; }

    /// <summary>Ob Zurück erlaubt ist.</summary>
    bool CanGoBack { get; }

    /// <summary>Ob Abbrechen erlaubt ist.</summary>
    bool CanCancel { get; }

    /// <summary>Wird beim Betreten der Seite aufgerufen.</summary>
    Task OnEnterAsync();

    /// <summary>Wird beim Verlassen der Seite aufgerufen.</summary>
    Task OnLeaveAsync();

    /// <summary>Validiert die Seite.</summary>
    Task<ValidationResult> ValidateAsync();
}

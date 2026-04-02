using SasdInstaller.Core.Validation;

namespace SasdInstaller.UI.Wpf.ViewModels;

/// <summary>
/// Gemeinsamer Vertrag für alle Wizard-Seiten.
/// </summary>
public interface IWizardPageViewModel
{
    /// <summary>Titel der Seite.</summary>
    string Title { get; }
    /// <summary>Beschreibung der Seite.</summary>
    string Description { get; }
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

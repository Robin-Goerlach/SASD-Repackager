using SasdInstaller.Core.Validation;

namespace SasdInstaller.UI.Wpf.ViewModels;

/// <summary>
/// Gemeinsamer Vertrag für alle Wizard-Seiten.
/// </summary>
public interface IWizardPageViewModel
{
    string Title { get; }
    string Description { get; }
    string StepTitle { get; }
    string StepGlyph { get; }
    string StepCaption { get; }
    bool CanGoNext { get; }
    bool CanGoBack { get; }
    bool CanCancel { get; }
    Task OnEnterAsync();
    Task OnLeaveAsync();
    Task<ValidationResult> ValidateAsync();
}

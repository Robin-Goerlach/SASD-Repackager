using SasdInstaller.Core.Validation;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels;

/// <summary>
/// Gemeinsame Basisklasse für alle Wizard-Seiten.
/// </summary>
public abstract class WizardPageViewModelBase : ViewModelBase, IWizardPageViewModel
{
    /// <summary>
    /// Initialisiert die Basisklasse mit dem gemeinsamen Wizard-Zustand.
    /// </summary>
    protected WizardPageViewModelBase(WizardState wizardState)
    {
        WizardState = wizardState;
    }

    /// <summary>
    /// Gemeinsamer Wizard-Zustand für alle Seiten.
    /// </summary>
    protected WizardState WizardState { get; }

    public abstract string Title { get; }
    public abstract string Description { get; }
    public abstract string StepTitle { get; }
    public abstract string StepGlyph { get; }
    public virtual string StepCaption => string.Empty;
    public virtual bool CanGoNext => true;
    public virtual bool CanGoBack => true;
    public virtual bool CanCancel => true;
    public virtual Task OnEnterAsync() => Task.CompletedTask;
    public virtual Task OnLeaveAsync() => Task.CompletedTask;
    public virtual Task<ValidationResult> ValidateAsync() => Task.FromResult(new ValidationResult());
}

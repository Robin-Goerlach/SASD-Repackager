using SasdInstaller.Core.Validation;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels;

/// <summary>
/// Basisklasse für Wizard-Seiten.
/// </summary>
public abstract class WizardPageViewModelBase : ViewModelBase, IWizardPageViewModel
{
    /// <summary>
    /// Zugriff auf Definition und Context.
    /// </summary>
    protected WizardState WizardState { get; }

    /// <summary>
    /// Erstellt die Seite mit gemeinsamem WizardState.
    /// </summary>
    protected WizardPageViewModelBase(WizardState wizardState)
    {
        WizardState = wizardState;
    }

    /// <inheritdoc />
    public abstract string Title { get; }
    /// <inheritdoc />
    public abstract string Description { get; }
    /// <inheritdoc />
    public virtual bool CanGoNext => true;
    /// <inheritdoc />
    public virtual bool CanGoBack => true;
    /// <inheritdoc />
    public virtual bool CanCancel => true;
    /// <inheritdoc />
    public virtual Task OnEnterAsync() => Task.CompletedTask;
    /// <inheritdoc />
    public virtual Task OnLeaveAsync() => Task.CompletedTask;
    /// <inheritdoc />
    public virtual Task<ValidationResult> ValidateAsync() => Task.FromResult(new ValidationResult());
}

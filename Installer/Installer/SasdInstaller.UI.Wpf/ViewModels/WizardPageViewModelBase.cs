using SasdInstaller.Core.Validation;
using SasdInstaller.UI.Wpf.Localization;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels;

/// <summary>
/// Gemeinsame Basisklasse für alle Wizard-Seiten.
/// </summary>
public abstract class WizardPageViewModelBase : ViewModelBase, IWizardPageViewModel
{
    protected WizardPageViewModelBase(WizardState wizardState, ILocalizationService localizationService)
    {
        WizardState = wizardState;
        LocalizationService = localizationService;
        LocalizationService.CultureChanged += OnCultureChanged;
    }

    protected WizardState WizardState { get; }
    protected ILocalizationService LocalizationService { get; }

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

    /// <summary>
    /// Wird bei Kulturwechsel aufgerufen, damit abgeleitete Klassen UI-Texte aktualisieren können.
    /// </summary>
    protected virtual void OnCultureChanged(object? sender, EventArgs e)
    {
        RaisePropertyChanged(nameof(Title), nameof(Description), nameof(StepTitle), nameof(StepCaption), nameof(CanGoNext));
    }
}

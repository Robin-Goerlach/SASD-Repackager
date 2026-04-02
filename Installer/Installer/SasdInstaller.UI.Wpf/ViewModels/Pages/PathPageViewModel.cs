using SasdInstaller.Core.Validation;
using SasdInstaller.UI.Wpf.Localization;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// Seite für das Zielverzeichnis.
/// </summary>
public sealed class PathPageViewModel : WizardPageViewModelBase
{
    public PathPageViewModel(WizardState wizardState, ILocalizationService localizationService)
        : base(wizardState, localizationService)
    {
    }

    public override string Title => WizardState.GetPageText("PathPage").Title;
    public override string Description => WizardState.GetPageText("PathPage").Body;
    public override string StepTitle => LocalizationService.CurrentCultureName.StartsWith("de", StringComparison.OrdinalIgnoreCase) ? "Zielpfad" : "Destination";
    public override string StepGlyph => "Path";
    public override string StepCaption => LocalizationService.CurrentCultureName.StartsWith("de", StringComparison.OrdinalIgnoreCase) ? "Ordner und Schreibrechte" : "Path and write access";

    public string InstallDirectory
    {
        get => WizardState.Context.Install.InstallDirectory;
        set { WizardState.Context.Install.InstallDirectory = value; RaisePropertyChanged(); }
    }

    public string ScopeHint => WizardState.Context.IsAdmin
        ? (LocalizationService.CurrentCultureName.StartsWith("de", StringComparison.OrdinalIgnoreCase)
            ? "Der aktuelle Prozess verfügt bereits über erhöhte Rechte."
            : "The current process already has elevated permissions.")
        : (LocalizationService.CurrentCultureName.StartsWith("de", StringComparison.OrdinalIgnoreCase)
            ? "Für eine systemweite Installation können erhöhte Rechte erforderlich sein."
            : "Elevated permissions may be required for a machine-wide installation.");

    public override Task<ValidationResult> ValidateAsync()
    {
        var result = new ValidationResult();
        if (string.IsNullOrWhiteSpace(InstallDirectory))
        {
            result.Errors.Add(new ValidationMessage
            {
                Code = "PATH_REQUIRED",
                Field = nameof(InstallDirectory),
                Message = LocalizationService.GetString("Validation.PathRequired")
            });
        }
        return Task.FromResult(result);
    }

    protected override void OnCultureChanged(object? sender, EventArgs e)
    {
        base.OnCultureChanged(sender, e);
        RaisePropertyChanged(nameof(ScopeHint));
    }
}

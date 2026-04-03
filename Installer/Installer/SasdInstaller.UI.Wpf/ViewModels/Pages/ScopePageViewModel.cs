using SasdInstaller.Core.Enums;
using SasdInstaller.Core.Services;
using SasdInstaller.UI.Wpf.Localization;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// Seite für Installationskontext und empfohlene Rechte.
/// </summary>
public sealed class ScopePageViewModel : WizardPageViewModelBase
{
    private readonly IEnvironmentService _environmentService;

    public ScopePageViewModel(WizardState wizardState, ILocalizationService localizationService, IEnvironmentService environmentService)
        : base(wizardState, localizationService)
    {
        _environmentService = environmentService;
    }

    public override string Title => WizardState.GetPageText("ScopePage").Title;
    public override string Description => WizardState.GetPageText("ScopePage").Body;
    public override string StepTitle => LocalizationService.CurrentCultureName.StartsWith("de", StringComparison.OrdinalIgnoreCase) ? "Zielgruppe" : "Scope";
    public override string StepGlyph => "Scope";
    public override string StepCaption => LocalizationService.CurrentCultureName.StartsWith("de", StringComparison.OrdinalIgnoreCase) ? "Benutzerkontext und Rechte" : "Context and permissions";

    /// <summary>
    /// True, wenn die Installation nur für den aktuellen Benutzer erfolgen soll.
    /// </summary>
    public bool IsPerUser
    {
        get => WizardState.Context.Install.Scope == InstallScope.PerUser;
        set
        {
            // Auch hier reagieren wir nur auf die tatsächliche Auswahl.
            if (!value)
                return;

            WizardState.Context.Install.Scope = InstallScope.PerUser;

            // Der empfohlene Zielpfad wird an den Scope angepasst.
            WizardState.Context.Install.InstallDirectory = _environmentService.ExpandEnvironmentVariables(WizardState.Definition.Paths.DefaultPerUser);
            RaisePropertyChanged(nameof(IsPerUser), nameof(IsPerMachine), nameof(RecommendedPathHint));
        }
    }

    /// <summary>
    /// True, wenn die Installation für alle Benutzer erfolgen soll.
    /// </summary>
    public bool IsPerMachine
    {
        get => WizardState.Context.Install.Scope == InstallScope.PerMachine;
        set
        {
            // Auch hier nur den Aktivierungsfall berücksichtigen.
            if (!value)
                return;

            WizardState.Context.Install.Scope = InstallScope.PerMachine;

            // Für den Maschinenkontext wird der systemweite Standardpfad vorgeschlagen.
            WizardState.Context.Install.InstallDirectory = _environmentService.ExpandEnvironmentVariables(WizardState.Definition.Paths.DefaultPerMachine);
            RaisePropertyChanged(nameof(IsPerUser), nameof(IsPerMachine), nameof(RecommendedPathHint));
        }
    }

    public string PerUserTitle => LocalizationService.GetString("Scope.PerUser.Title");
    public string PerUserBody => LocalizationService.GetString("Scope.PerUser.Body");
    public string PerMachineTitle => LocalizationService.GetString("Scope.PerMachine.Title");
    public string PerMachineBody => LocalizationService.GetString("Scope.PerMachine.Body");
    public string RecommendedPathHint => WizardState.Context.Install.Scope == InstallScope.PerMachine
        ? _environmentService.ExpandEnvironmentVariables(WizardState.Definition.Paths.DefaultPerMachine)
        : _environmentService.ExpandEnvironmentVariables(WizardState.Definition.Paths.DefaultPerUser);

    protected override void OnCultureChanged(object? sender, EventArgs e)
    {
        base.OnCultureChanged(sender, e);
        RaisePropertyChanged(nameof(PerUserTitle), nameof(PerUserBody), nameof(PerMachineTitle), nameof(PerMachineBody), nameof(RecommendedPathHint));
    }
}

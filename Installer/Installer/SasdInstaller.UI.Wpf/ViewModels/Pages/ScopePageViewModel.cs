using SasdInstaller.Core.Enums;
using SasdInstaller.Core.Services;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// Seite zur Auswahl des Installationskontexts.
/// </summary>
public sealed class ScopePageViewModel : WizardPageViewModelBase
{
    private readonly IVariableResolver _variableResolver;
    private readonly IEnvironmentService _environmentService;

    public ScopePageViewModel(WizardState wizardState, IVariableResolver variableResolver, IEnvironmentService environmentService)
        : base(wizardState)
    {
        _variableResolver = variableResolver;
        _environmentService = environmentService;
    }

    public override string Title => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("ScopePage").Title, WizardState.Context);
    public override string Description => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("ScopePage").Body, WizardState.Context);
    public override string StepTitle => "Zielgruppe";
    public override string StepGlyph => "\uE77B";
    public override string StepCaption => "Benutzerkontext und Rechte";

    public InstallScope SelectedScope
    {
        get => WizardState.Context.Install.Scope;
        set
        {
            if (WizardState.Context.Install.Scope == value) return;
            WizardState.Context.Install.Scope = value;
            WizardState.Context.Install.InstallDirectory = value == InstallScope.PerMachine
                ? _environmentService.ExpandEnvironmentVariables(WizardState.Definition.Paths.DefaultPerMachine)
                : _environmentService.ExpandEnvironmentVariables(WizardState.Definition.Paths.DefaultPerUser);
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(IsPerUserSelected));
            RaisePropertyChanged(nameof(IsPerMachineSelected));
            RaisePropertyChanged(nameof(ScopeHintText));
        }
    }

    public bool IsPerUserSelected { get => SelectedScope == InstallScope.PerUser; set { if (value) SelectedScope = InstallScope.PerUser; } }
    public bool IsPerMachineSelected { get => SelectedScope == InstallScope.PerMachine; set { if (value) SelectedScope = InstallScope.PerMachine; } }
    public string ScopeHintText => SelectedScope == InstallScope.PerMachine
        ? "Diese Variante installiert systemweit und erfordert in der Regel Administratorrechte."
        : "Diese Variante installiert nur für den aktuell angemeldeten Benutzer und vermeidet systemweite Änderungen.";
}

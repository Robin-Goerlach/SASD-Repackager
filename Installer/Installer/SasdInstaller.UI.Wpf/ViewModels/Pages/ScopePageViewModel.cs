using SasdInstaller.Core.Enums;
using SasdInstaller.Core.Services;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// ViewModel für den Installationskontext.
/// </summary>
public sealed class ScopePageViewModel : WizardPageViewModelBase
{
    private readonly IVariableResolver _variableResolver;
    private readonly IEnvironmentService _environmentService;

    /// <summary>
    /// Erstellt die Seite.
    /// </summary>
    public ScopePageViewModel(WizardState wizardState, IVariableResolver variableResolver, IEnvironmentService environmentService) : base(wizardState)
    {
        _variableResolver = variableResolver;
        _environmentService = environmentService;
    }

    /// <inheritdoc />
    public override string Title => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("ScopePage").Title, WizardState.Context);
    /// <inheritdoc />
    public override string Description => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("ScopePage").Body, WizardState.Context);

    /// <summary>Aktueller Installationskontext.</summary>
    public InstallScope SelectedScope
    {
        get => WizardState.Context.Install.Scope;
        set
        {
            WizardState.Context.Install.Scope = value;
            // Für die Minimalversion wird der Pfad beim Kontextwechsel auf den jeweiligen Default zurückgesetzt.
            WizardState.Context.Install.InstallDirectory = value == InstallScope.PerMachine
                ? _environmentService.ExpandEnvironmentVariables(WizardState.Definition.Paths.DefaultPerMachine)
                : _environmentService.ExpandEnvironmentVariables(WizardState.Definition.Paths.DefaultPerUser);
            RaisePropertyChanged();
        }
    }
}

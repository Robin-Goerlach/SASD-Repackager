using SasdInstaller.Core.Services;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// ViewModel der Willkommensseite.
/// </summary>
public sealed class WelcomePageViewModel : WizardPageViewModelBase
{
    private readonly IVariableResolver _variableResolver;

    /// <summary>
    /// Erstellt die Seite.
    /// </summary>
    public WelcomePageViewModel(WizardState wizardState, IVariableResolver variableResolver) : base(wizardState)
    {
        _variableResolver = variableResolver;
    }

    /// <inheritdoc />
    public override string Title => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("WelcomePage").Title, WizardState.Context);
    /// <inheritdoc />
    public override string Description => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("WelcomePage").Body, WizardState.Context);
    /// <inheritdoc />
    public override bool CanGoBack => false;
}

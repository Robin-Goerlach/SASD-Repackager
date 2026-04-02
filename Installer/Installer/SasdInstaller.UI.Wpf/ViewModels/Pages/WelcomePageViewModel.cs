using SasdInstaller.Core.Services;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// Erste Seite des Wizards mit Produktüberblick.
/// </summary>
public sealed class WelcomePageViewModel : WizardPageViewModelBase
{
    private readonly IVariableResolver _variableResolver;

    public WelcomePageViewModel(WizardState wizardState, IVariableResolver variableResolver)
        : base(wizardState)
    {
        _variableResolver = variableResolver;
    }

    public override string Title => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("WelcomePage").Title, WizardState.Context);
    public override string Description => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("WelcomePage").Body, WizardState.Context);
    public override string StepTitle => "Willkommen";
    public override string StepGlyph => "Welcome";
    public override string StepCaption => "Überblick und Einstieg";
    public override bool CanGoBack => false;

    public string ProductName => WizardState.Context.Product.Name;
    public string ProductVersion => WizardState.Context.Product.Version;
    public string Publisher => WizardState.Context.Product.Publisher;
    public string WelcomeBadgeText => "Enterprise Installer Preview";
}

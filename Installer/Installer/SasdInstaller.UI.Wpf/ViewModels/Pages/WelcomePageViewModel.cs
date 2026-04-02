using SasdInstaller.UI.Wpf.Localization;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// Willkommensseite mit produktbezogenem Einleitungstext aus setup.ini.
/// </summary>
public sealed class WelcomePageViewModel : WizardPageViewModelBase
{
    public WelcomePageViewModel(WizardState wizardState, ILocalizationService localizationService)
        : base(wizardState, localizationService)
    {
    }

    public override string Title => WizardState.GetPageText("WelcomePage").Title;
    public override string Description => WizardState.GetPageText("WelcomePage").Body;
    public override string StepTitle => WizardState.Context.PreferredCulture.StartsWith("de", StringComparison.OrdinalIgnoreCase) ? "Willkommen" : "Welcome";
    public override string StepGlyph => "Welcome";
    public override string StepCaption => WizardState.Context.Product.Publisher;
    public override bool CanGoBack => false;
}

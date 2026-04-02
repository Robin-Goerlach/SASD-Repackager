using SasdInstaller.UI.Wpf.Localization;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// Abschlussseite im gleichen ruhigen Enterprise-Stil.
/// </summary>
public sealed class FinishPageViewModel : WizardPageViewModelBase
{
    public FinishPageViewModel(WizardState wizardState, ILocalizationService localizationService)
        : base(wizardState, localizationService)
    {
    }

    public override string Title => WizardState.Context.PreferredCulture.StartsWith("de", StringComparison.OrdinalIgnoreCase)
        ? "Installation bereit abgeschlossen zu werden"
        : "Ready to complete the installation";

    public override string Description => WizardState.Context.PreferredCulture.StartsWith("de", StringComparison.OrdinalIgnoreCase)
        ? "Die Oberfläche verbindet nun Lokalisierung, Komponentenwahl, geführte Sidebar, realistischeren Fortschritt und Abschluss im gleichen Stil."
        : "The surface now combines localization, component selection, a guided sidebar, more realistic progress and completion in the same style.";

    public override string StepTitle => WizardState.Context.PreferredCulture.StartsWith("de", StringComparison.OrdinalIgnoreCase) ? "Abschluss" : "Finish";
    public override string StepGlyph => "Finish";
    public override string StepCaption => WizardState.Context.PreferredCulture.StartsWith("de", StringComparison.OrdinalIgnoreCase) ? "Ergebnis und nächste Schritte" : "Outcome and next steps";
    public override bool CanGoBack => false;

    public string ResultTitle => LocalizationService.GetString("Finish.ResultTitle");
    public string ResultSummary => LocalizationService.GetString("Finish.ResultBody");
    public string NextStepsTitle => LocalizationService.GetString("Finish.Next.Title");
    public string NextStep1 => LocalizationService.GetString("Finish.Next.Item1");
    public string NextStep2 => LocalizationService.GetString("Finish.Next.Item2");
    public string NextStep3 => LocalizationService.GetString("Finish.Next.Item3");

    protected override void OnCultureChanged(object? sender, EventArgs e)
    {
        base.OnCultureChanged(sender, e);
        RaisePropertyChanged(nameof(ResultTitle), nameof(ResultSummary), nameof(NextStepsTitle), nameof(NextStep1), nameof(NextStep2), nameof(NextStep3));
    }
}

using SasdInstaller.Core.Enums;
using SasdInstaller.UI.Wpf.Localization;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// Review-Seite vor dem Installationsstart.
/// </summary>
public sealed class SummaryPageViewModel : WizardPageViewModelBase
{
    public SummaryPageViewModel(WizardState wizardState, ILocalizationService localizationService)
        : base(wizardState, localizationService)
    {
    }

    public override string Title => WizardState.GetPageText("SummaryPage").Title;
    public override string Description => WizardState.GetPageText("SummaryPage").Body;
    public override string StepTitle => WizardState.Context.PreferredCulture.StartsWith("de", StringComparison.OrdinalIgnoreCase) ? "Zusammenfassung" : "Summary";
    public override string StepGlyph => "Summary";
    public override string StepCaption => WizardState.Context.PreferredCulture.StartsWith("de", StringComparison.OrdinalIgnoreCase) ? "Prüfen vor dem Start" : "Review before start";

    public string SectionTitle => LocalizationService.GetString("Summary.SectionTitle");
    public string SectionBody => LocalizationService.GetString("Summary.SectionBody");
    public string ProductName => WizardState.Context.Product.Name;
    public string ProductVersion => WizardState.Context.Product.Version;
    public string InstallMode => WizardState.Context.Install.Mode == InstallMode.Standard
        ? LocalizationService.GetString("InstallMode.Standard.Title")
        : LocalizationService.GetString("InstallMode.Custom.Title");
    public string InstallScope => WizardState.Context.Install.Scope == InstallScope.PerMachine
        ? LocalizationService.GetString("Scope.PerMachine.Title")
        : LocalizationService.GetString("Scope.PerUser.Title");
    public string InstallDirectory => WizardState.Context.Install.InstallDirectory;
    public string LogToFile => WizardState.Context.Logging.LogToFile ? LocalizationService.GetString("Common.Yes") : LocalizationService.GetString("Common.No");
    public string VerboseLogging => WizardState.Context.Logging.VerboseLogging ? LocalizationService.GetString("Common.Yes") : LocalizationService.GetString("Common.No");
    public string SelectedComponents => string.Join(", ",
        WizardState.Definition.Components.Values
            .Where(component => WizardState.Context.Components.TryGetValue(component.Id, out var selection) && selection.Selected)
            .Select(component => component.DisplayText));

    protected override void OnCultureChanged(object? sender, EventArgs e)
    {
        base.OnCultureChanged(sender, e);
        RaisePropertyChanged(nameof(SectionTitle), nameof(SectionBody), nameof(InstallMode), nameof(InstallScope), nameof(LogToFile), nameof(VerboseLogging), nameof(StepTitle), nameof(StepCaption));
    }
}

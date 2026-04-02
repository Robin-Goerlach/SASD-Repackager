using SasdInstaller.Core.Enums;
using SasdInstaller.Core.Services;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// Zusammenfassungsseite vor dem eigentlichen Installationsstart.
/// </summary>
public sealed class SummaryPageViewModel : WizardPageViewModelBase
{
    private readonly IVariableResolver _variableResolver;

    public SummaryPageViewModel(WizardState wizardState, IVariableResolver variableResolver)
        : base(wizardState)
    {
        _variableResolver = variableResolver;
    }

    public override string Title => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("SummaryPage").Title, WizardState.Context);
    public override string Description => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("SummaryPage").Body, WizardState.Context);
    public override string StepTitle => "Zusammenfassung";
    public override string StepGlyph => "Summary";
    public override string StepCaption => "Prüfen vor dem Start";

    public string ProductName => WizardState.Context.Product.Name;
    public string ProductVersion => WizardState.Context.Product.Version;
    public string InstallModeText => WizardState.Context.Install.Mode == InstallMode.Standard ? "Standardinstallation" : "Benutzerdefinierte Installation";
    public string InstallScopeText => WizardState.Context.Install.Scope == InstallScope.PerMachine ? "Für alle Benutzer" : "Nur für aktuellen Benutzer";
    public string InstallDirectory => WizardState.Context.Install.InstallDirectory;
    public string LoggingSummary => WizardState.Context.Logging.LogToFile && WizardState.Context.Logging.VerboseLogging
        ? "Dateiprotokoll und detaillierte Meldungen aktiviert"
        : WizardState.Context.Logging.LogToFile
            ? "Dateiprotokoll aktiviert"
            : WizardState.Context.Logging.VerboseLogging
                ? "Detaillierte Meldungen aktiviert"
                : "Standardprotokollierung";
    public string ComponentsSummary => "Hauptprogramm, Dokumentation, Startmenü-Eintrag und Desktop-Verknüpfung";
}

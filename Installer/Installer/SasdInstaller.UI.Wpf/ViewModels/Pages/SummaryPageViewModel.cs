using SasdInstaller.Core.Enums;
using SasdInstaller.Core.Services;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// ViewModel der Zusammenfassungsseite.
/// </summary>
public sealed class SummaryPageViewModel : WizardPageViewModelBase
{
    private readonly IVariableResolver _variableResolver;

    /// <summary>
    /// Erstellt die Seite.
    /// </summary>
    public SummaryPageViewModel(WizardState wizardState, IVariableResolver variableResolver) : base(wizardState)
    {
        _variableResolver = variableResolver;
    }

    /// <inheritdoc />
    public override string Title => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("SummaryPage").Title, WizardState.Context);
    /// <inheritdoc />
    public override string Description => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("SummaryPage").Body, WizardState.Context);

    /// <summary>Produktname.</summary>
    public string ProductName => WizardState.Context.Product.Name;
    /// <summary>Produktversion.</summary>
    public string ProductVersion => WizardState.Context.Product.Version;
    /// <summary>Lesbarer Text der Installationsart.</summary>
    public string InstallModeText => WizardState.Context.Install.Mode == InstallMode.Standard ? "Standard" : "Benutzerdefiniert";
    /// <summary>Lesbarer Text des Installationskontexts.</summary>
    public string InstallScopeText => WizardState.Context.Install.Scope == InstallScope.PerMachine ? "Für alle Benutzer" : "Nur für aktuellen Benutzer";
    /// <summary>Aktueller Installationspfad.</summary>
    public string InstallDirectory => WizardState.Context.Install.InstallDirectory;
    /// <summary>Lesbarer Text für Logdatei.</summary>
    public string LogToFileText => WizardState.Context.Logging.LogToFile ? "Ja" : "Nein";
    /// <summary>Lesbarer Text für ausführliches Logging.</summary>
    public string VerboseLoggingText => WizardState.Context.Logging.VerboseLogging ? "Ja" : "Nein";
}

using SasdInstaller.Core.Enums;
using SasdInstaller.UI.Wpf.Localization;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// Seite zur Auswahl zwischen Standard- und benutzerdefinierter Installation.
/// </summary>
public sealed class InstallModePageViewModel : WizardPageViewModelBase
{
    public InstallModePageViewModel(WizardState wizardState, ILocalizationService localizationService)
        : base(wizardState, localizationService)
    {
    }

    public override string Title => WizardState.GetPageText("InstallModePage").Title;
    public override string Description => WizardState.GetPageText("InstallModePage").Body;
    public override string StepTitle => LocalizationService.CurrentCultureName.StartsWith("de", StringComparison.OrdinalIgnoreCase) ? "Installationsart" : "Install mode";
    public override string StepGlyph => "InstallMode";
    public override string StepCaption => LocalizationService.CurrentCultureName.StartsWith("de", StringComparison.OrdinalIgnoreCase) ? "Standard oder benutzerdefiniert" : "Standard or custom";

    public bool IsStandardMode
    {
        get => WizardState.Context.Install.Mode == InstallMode.Standard;
        set
        {
            if (!value)
                return;
            WizardState.Context.Install.Mode = InstallMode.Standard;
            RaisePropertyChanged(nameof(IsStandardMode), nameof(IsCustomMode));
        }
    }

    public bool IsCustomMode
    {
        get => WizardState.Context.Install.Mode == InstallMode.Custom;
        set
        {
            if (!value)
                return;
            WizardState.Context.Install.Mode = InstallMode.Custom;
            RaisePropertyChanged(nameof(IsStandardMode), nameof(IsCustomMode));
        }
    }

    public bool LogToFile
    {
        get => WizardState.Context.Logging.LogToFile;
        set { WizardState.Context.Logging.LogToFile = value; RaisePropertyChanged(); }
    }

    public bool VerboseLogging
    {
        get => WizardState.Context.Logging.VerboseLogging;
        set { WizardState.Context.Logging.VerboseLogging = value; RaisePropertyChanged(); }
    }

    public string StandardCardTitle => LocalizationService.GetString("InstallMode.Standard.Title");
    public string StandardCardBody => LocalizationService.GetString("InstallMode.Standard.Body");
    public string CustomCardTitle => LocalizationService.GetString("InstallMode.Custom.Title");
    public string CustomCardBody => LocalizationService.GetString("InstallMode.Custom.Body");

    protected override void OnCultureChanged(object? sender, EventArgs e)
    {
        base.OnCultureChanged(sender, e);
        RaisePropertyChanged(nameof(StandardCardTitle), nameof(StandardCardBody), nameof(CustomCardTitle), nameof(CustomCardBody));
    }
}

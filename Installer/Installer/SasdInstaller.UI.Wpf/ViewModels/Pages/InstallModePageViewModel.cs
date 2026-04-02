using SasdInstaller.Core.Enums;
using SasdInstaller.Core.Services;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// Seite zur Auswahl des Installationsmodus.
/// </summary>
public sealed class InstallModePageViewModel : WizardPageViewModelBase
{
    private readonly IVariableResolver _variableResolver;

    public InstallModePageViewModel(WizardState wizardState, IVariableResolver variableResolver)
        : base(wizardState)
    {
        _variableResolver = variableResolver;
    }

    public override string Title => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("InstallModePage").Title, WizardState.Context);
    public override string Description => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("InstallModePage").Body, WizardState.Context);
    public override string StepTitle => "Installationsart";
    public override string StepGlyph => "InstallMode";
    public override string StepCaption => "Standard oder benutzerdefiniert";

    public InstallMode SelectedMode
    {
        get => WizardState.Context.Install.Mode;
        set
        {
            if (WizardState.Context.Install.Mode == value)
                return;
            WizardState.Context.Install.Mode = value;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(IsStandardSelected));
            RaisePropertyChanged(nameof(IsCustomSelected));
        }
    }

    public bool IsStandardSelected { get => SelectedMode == InstallMode.Standard; set { if (value) SelectedMode = InstallMode.Standard; } }
    public bool IsCustomSelected { get => SelectedMode == InstallMode.Custom; set { if (value) SelectedMode = InstallMode.Custom; } }

    public bool LogToFile
    {
        get => WizardState.Context.Logging.LogToFile;
        set
        {
            if (WizardState.Context.Logging.LogToFile == value) return;
            WizardState.Context.Logging.LogToFile = value;
            RaisePropertyChanged();
        }
    }

    public bool VerboseLogging
    {
        get => WizardState.Context.Logging.VerboseLogging;
        set
        {
            if (WizardState.Context.Logging.VerboseLogging == value) return;
            WizardState.Context.Logging.VerboseLogging = value;
            RaisePropertyChanged();
        }
    }
}

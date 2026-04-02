using SasdInstaller.Core.Enums;
using SasdInstaller.Core.Services;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// ViewModel der Seite für Installationsart und Logging.
/// </summary>
public sealed class InstallModePageViewModel : WizardPageViewModelBase
{
    private readonly IVariableResolver _variableResolver;

    /// <summary>
    /// Erstellt die Seite.
    /// </summary>
    public InstallModePageViewModel(WizardState wizardState, IVariableResolver variableResolver) : base(wizardState)
    {
        _variableResolver = variableResolver;
    }

    /// <inheritdoc />
    public override string Title => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("InstallModePage").Title, WizardState.Context);
    /// <inheritdoc />
    public override string Description => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("InstallModePage").Body, WizardState.Context);

    /// <summary>Gewählte Installationsart.</summary>
    public InstallMode SelectedMode
    {
        get => WizardState.Context.Install.Mode;
        set
        {
            WizardState.Context.Install.Mode = value;
            RaisePropertyChanged();
        }
    }

    /// <summary>Logdatei aktivieren.</summary>
    public bool LogToFile
    {
        get => WizardState.Context.Logging.LogToFile;
        set
        {
            WizardState.Context.Logging.LogToFile = value;
            RaisePropertyChanged();
        }
    }

    /// <summary>Ausführliche Meldungen aktivieren.</summary>
    public bool VerboseLogging
    {
        get => WizardState.Context.Logging.VerboseLogging;
        set
        {
            WizardState.Context.Logging.VerboseLogging = value;
            RaisePropertyChanged();
        }
    }
}

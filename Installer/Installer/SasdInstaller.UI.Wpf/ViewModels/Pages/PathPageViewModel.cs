using SasdInstaller.Core.Services;
using SasdInstaller.Core.Validation;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// ViewModel der Pfadseite.
/// </summary>
public sealed class PathPageViewModel : WizardPageViewModelBase
{
    private readonly IVariableResolver _variableResolver;

    /// <summary>
    /// Erstellt die Seite.
    /// </summary>
    public PathPageViewModel(WizardState wizardState, IVariableResolver variableResolver) : base(wizardState)
    {
        _variableResolver = variableResolver;
    }

    /// <inheritdoc />
    public override string Title => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("PathPage").Title, WizardState.Context);
    /// <inheritdoc />
    public override string Description => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("PathPage").Body, WizardState.Context);

    /// <summary>Aktuelles Installationsverzeichnis.</summary>
    public string InstallDirectory
    {
        get => WizardState.Context.Install.InstallDirectory;
        set
        {
            WizardState.Context.Install.InstallDirectory = value;
            RaisePropertyChanged();
        }
    }

    /// <inheritdoc />
    public override Task<ValidationResult> ValidateAsync()
    {
        var result = new ValidationResult();
        if (string.IsNullOrWhiteSpace(InstallDirectory))
        {
            result.Errors.Add(new ValidationMessage
            {
                Code = "PATH_REQUIRED",
                Field = nameof(InstallDirectory),
                Message = "Bitte geben Sie ein Installationsverzeichnis an."
            });
        }
        return Task.FromResult(result);
    }
}

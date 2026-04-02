using SasdInstaller.Core.Services;
using SasdInstaller.Core.Validation;
using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// Seite zur Auswahl des Zielverzeichnisses.
/// </summary>
public sealed class PathPageViewModel : WizardPageViewModelBase
{
    private readonly IVariableResolver _variableResolver;

    public PathPageViewModel(WizardState wizardState, IVariableResolver variableResolver)
        : base(wizardState)
    {
        _variableResolver = variableResolver;
    }

    public override string Title => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("PathPage").Title, WizardState.Context);
    public override string Description => _variableResolver.ResolveString(WizardState.Definition.Texts.Get("PathPage").Body, WizardState.Context);
    public override string StepTitle => "Zielpfad";
    public override string StepGlyph => "\uE838";
    public override string StepCaption => "Installationsverzeichnis prüfen";

    public string InstallDirectory
    {
        get => WizardState.Context.Install.InstallDirectory;
        set
        {
            if (WizardState.Context.Install.InstallDirectory == value) return;
            WizardState.Context.Install.InstallDirectory = value;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(DirectoryHintText));
        }
    }

    public string DirectoryHintText => string.IsNullOrWhiteSpace(InstallDirectory)
        ? "Bitte geben Sie ein gültiges Zielverzeichnis an."
        : $"Vorgesehenes Ziel: {InstallDirectory}";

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

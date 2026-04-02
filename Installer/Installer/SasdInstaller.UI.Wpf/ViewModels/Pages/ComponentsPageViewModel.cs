using System.Collections.ObjectModel;
using SasdInstaller.Core.Validation;
using SasdInstaller.UI.Wpf.Localization;
using SasdInstaller.UI.Wpf.Navigation;
using SasdInstaller.UI.Wpf.ViewModels.Components;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// Seite zur Auswahl und Gruppierung installierbarer Komponenten.
/// </summary>
public sealed class ComponentsPageViewModel : WizardPageViewModelBase
{
    public ComponentsPageViewModel(WizardState wizardState, ILocalizationService localizationService)
        : base(wizardState, localizationService)
    {
        Groups = BuildGroups();
    }

    public override string Title => WizardState.Context.PreferredCulture.StartsWith("de", StringComparison.OrdinalIgnoreCase) ? "Komponenten auswählen" : "Select components";
    public override string Description => LocalizationService.GetString("Components.Section.Body");
    public override string StepTitle => WizardState.Context.PreferredCulture.StartsWith("de", StringComparison.OrdinalIgnoreCase) ? "Komponenten" : "Components";
    public override string StepGlyph => "Components";
    public override string StepCaption => WizardState.Context.PreferredCulture.StartsWith("de", StringComparison.OrdinalIgnoreCase) ? "Umfang, Gruppen und Speicherbedarf" : "Scope, groups and footprint";

    public ObservableCollection<ComponentGroupViewModel> Groups { get; }
    public int SelectedSizeInMb => Groups.SelectMany(group => group.Items).Where(item => item.IsSelected).Sum(item => item.SizeInMb);
    public int OptionalSizeInMb => Groups.SelectMany(group => group.Items).Where(item => !item.IsRequired).Sum(item => item.SizeInMb);
    public int SelectedCount => Groups.SelectMany(group => group.Items).Count(item => item.IsSelected);
    public string StorageTitle => LocalizationService.GetString("Components.Storage.Title");
    public string StorageBody => LocalizationService.GetString("Components.Storage.Body");

    public override Task<ValidationResult> ValidateAsync()
    {
        var result = new ValidationResult();
        var mainProgram = Groups.SelectMany(group => group.Items).FirstOrDefault(item => string.Equals(item.Id, "MainProgram", StringComparison.OrdinalIgnoreCase));
        if (mainProgram is not null && !mainProgram.IsSelected)
        {
            result.Errors.Add(new ValidationMessage
            {
                Code = "COMPONENT_MAIN_REQUIRED",
                Message = LocalizationService.GetString("Validation.ComponentMainRequired")
            });
        }
        return Task.FromResult(result);
    }

    private ObservableCollection<ComponentGroupViewModel> BuildGroups()
    {
        var groups = new Dictionary<string, ComponentGroupViewModel>(StringComparer.OrdinalIgnoreCase);

        foreach (var definition in WizardState.Definition.Components.Values.Where(component => component.Visible).OrderBy(component => component.GroupName).ThenBy(component => component.DisplayText))
        {
            if (!WizardState.Context.Components.TryGetValue(definition.Id, out var selection))
                continue;

            if (!groups.TryGetValue(definition.GroupName, out var group))
            {
                group = new ComponentGroupViewModel(definition.GroupName, GetGroupIconKey(definition.GroupName));
                groups[definition.GroupName] = group;
            }

            var item = new ComponentChoiceViewModel(definition, selection);
            item.SelectionChanged += (_, _) => RaiseTotals();
            group.Items.Add(item);
        }

        return new ObservableCollection<ComponentGroupViewModel>(groups.Values.OrderBy(group => group.GroupName));
    }

    private void RaiseTotals() => RaisePropertyChanged(nameof(SelectedSizeInMb), nameof(OptionalSizeInMb), nameof(SelectedCount));

    private static string GetGroupIconKey(string groupName) => groupName.ToLowerInvariant() switch
    {
        "application" => "Package",
        "documentation" => "Documentation",
        "shortcuts" => "ShortcutGroup",
        "samples" => "Samples",
        _ => "Components"
    };

    protected override void OnCultureChanged(object? sender, EventArgs e)
    {
        base.OnCultureChanged(sender, e);
        RaisePropertyChanged(nameof(StorageTitle), nameof(StorageBody), nameof(Title), nameof(StepTitle), nameof(StepCaption));
    }
}

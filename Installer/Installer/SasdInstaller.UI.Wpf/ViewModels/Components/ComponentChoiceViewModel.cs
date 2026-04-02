using SasdInstaller.Core.Definitions;
using SasdInstaller.Core.Runtime;

namespace SasdInstaller.UI.Wpf.ViewModels.Components;

/// <summary>
/// UI-Repräsentation einer auswählbaren Installationskomponente.
/// </summary>
public sealed class ComponentChoiceViewModel : ViewModelBase
{
    private readonly ComponentSelection _selection;
    private bool _isSelected;

    public ComponentChoiceViewModel(ComponentDefinition definition, ComponentSelection selection)
    {
        Definition = definition;
        _selection = selection;
        _isSelected = selection.Selected;
    }

    public event EventHandler? SelectionChanged;

    public ComponentDefinition Definition { get; }
    public string Id => Definition.Id;
    public string GroupName => Definition.GroupName;
    public string DisplayText => Definition.DisplayText;
    public string Description => Definition.Description;
    public int SizeInMb => Definition.SizeInMb;
    public string SizeLabel => SizeInMb <= 0 ? "—" : $"{SizeInMb} MB";
    public string IconKey => Definition.IconKey;
    public bool IsRequired => Definition.Required;

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            var effectiveValue = IsRequired || value;
            if (_isSelected == effectiveValue)
                return;

            _isSelected = effectiveValue;
            _selection.Selected = effectiveValue;
            RaisePropertyChanged();
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}

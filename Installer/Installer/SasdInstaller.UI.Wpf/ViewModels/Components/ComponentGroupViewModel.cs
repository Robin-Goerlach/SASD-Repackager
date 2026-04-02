using System.Collections.ObjectModel;

namespace SasdInstaller.UI.Wpf.ViewModels.Components;

/// <summary>
/// Gruppiert Komponenten für eine ruhige Kartenansicht.
/// </summary>
public sealed class ComponentGroupViewModel : ViewModelBase
{
    public ComponentGroupViewModel(string groupName, string iconKey)
    {
        GroupName = groupName;
        IconKey = iconKey;
    }

    public string GroupName { get; }
    public string IconKey { get; }
    public ObservableCollection<ComponentChoiceViewModel> Items { get; } = new();
}

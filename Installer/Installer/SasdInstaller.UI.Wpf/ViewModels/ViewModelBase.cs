using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SasdInstaller.UI.Wpf.ViewModels;

/// <summary>
/// Sehr kleine, robuste ViewModel-Basis für WPF.
/// </summary>
public abstract class ViewModelBase : INotifyPropertyChanged
{
    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Meldet Property-Änderungen an WPF.
    /// </summary>
    protected void RaisePropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /// <summary>
    /// Meldet mehrere, zusammengehörende Änderungen in einem Rutsch.
    /// </summary>
    protected void RaisePropertyChanged(params string[] propertyNames)
    {
        foreach (var propertyName in propertyNames)
            RaisePropertyChanged(propertyName);
    }
}

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SasdInstaller.UI.Wpf.ViewModels;

/// <summary>
/// Basis für alle ViewModels mit PropertyChanged-Unterstützung.
/// </summary>
public abstract class ViewModelBase : INotifyPropertyChanged
{
    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Meldet WPF, dass sich eine Eigenschaft geändert hat.
    /// </summary>
    protected void RaisePropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

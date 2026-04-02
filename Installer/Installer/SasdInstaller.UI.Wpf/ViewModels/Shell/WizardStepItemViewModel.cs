using SasdInstaller.UI.Wpf.ViewModels;

namespace SasdInstaller.UI.Wpf.ViewModels.Shell;

/// <summary>
/// Repräsentiert einen einzelnen Schritt in der linken Wizard-Seitenleiste.
/// </summary>
public sealed class WizardStepItemViewModel : ViewModelBase
{
    private bool _isCurrent;
    private bool _isCompleted;

    /// <summary>
    /// Erstellt einen neuen Schritt für die Navigationsleiste.
    /// </summary>
    public WizardStepItemViewModel(int order, string title, string glyph, string caption)
    {
        Order = order;
        Title = title;
        Glyph = glyph;
        Caption = caption;
    }

    public int Order { get; }
    public string Title { get; }
    public string Caption { get; }
    public string Glyph { get; }

    public bool IsCurrent
    {
        get => _isCurrent;
        set
        {
            if (_isCurrent == value) return;
            _isCurrent = value;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(StatusText));
        }
    }

    public bool IsCompleted
    {
        get => _isCompleted;
        set
        {
            if (_isCompleted == value) return;
            _isCompleted = value;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(StatusText));
        }
    }

    public string StatusText => IsCompleted ? "✓" : Order.ToString();
}

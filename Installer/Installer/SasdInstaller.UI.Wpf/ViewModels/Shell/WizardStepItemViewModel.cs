namespace SasdInstaller.UI.Wpf.ViewModels.Shell;

/// <summary>
/// Ein einzelner Schritt in der Sidebar.
/// </summary>
public sealed class WizardStepItemViewModel : ViewModelBase
{
    private bool _isCurrent;
    private bool _isCompleted;
    private string _title;
    private string _caption;

    public WizardStepItemViewModel(int number, string title, string glyph, string caption)
    {
        Number = number;
        _title = title;
        Glyph = glyph;
        _caption = caption;
    }

    public int Number { get; }
    public string Glyph { get; }

    public string Title
    {
        get => _title;
        set { if (_title == value) return; _title = value; RaisePropertyChanged(); }
    }

    public string Caption
    {
        get => _caption;
        set { if (_caption == value) return; _caption = value; RaisePropertyChanged(); }
    }

    public bool IsCurrent
    {
        get => _isCurrent;
        set { if (_isCurrent == value) return; _isCurrent = value; RaisePropertyChanged(); RaisePropertyChanged(nameof(StatusText)); }
    }

    public bool IsCompleted
    {
        get => _isCompleted;
        set { if (_isCompleted == value) return; _isCompleted = value; RaisePropertyChanged(); RaisePropertyChanged(nameof(StatusText)); }
    }

    public string StatusText => IsCompleted ? "✓" : Number.ToString();
}

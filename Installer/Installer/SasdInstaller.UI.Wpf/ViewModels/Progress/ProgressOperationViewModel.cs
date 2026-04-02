namespace SasdInstaller.UI.Wpf.ViewModels.Progress;

/// <summary>
/// Ein einzelner Fortschrittsschritt innerhalb der Progress-Seite.
/// </summary>
public sealed class ProgressOperationViewModel : ViewModelBase
{
    private bool _isCurrent;
    private bool _isCompleted;

    public ProgressOperationViewModel(string title, string detail, string iconKey)
    {
        Title = title;
        Detail = detail;
        IconKey = iconKey;
    }

    public string Title { get; }
    public string Detail { get; }
    public string IconKey { get; }

    public bool IsCurrent
    {
        get => _isCurrent;
        set { if (_isCurrent == value) return; _isCurrent = value; RaisePropertyChanged(); }
    }

    public bool IsCompleted
    {
        get => _isCompleted;
        set { if (_isCompleted == value) return; _isCompleted = value; RaisePropertyChanged(); }
    }
}

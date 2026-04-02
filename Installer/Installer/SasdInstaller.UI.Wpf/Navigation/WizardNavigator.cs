using SasdInstaller.UI.Wpf.ViewModels;

namespace SasdInstaller.UI.Wpf.Navigation;

/// <summary>
/// Verwaltet die lineare Vor-/Zurück-Navigation des Wizards.
/// </summary>
public sealed class WizardNavigator
{
    private readonly List<IWizardPageViewModel> _pages = new();
    private int _currentIndex = -1;

    /// <summary>
    /// Aktuell sichtbare Seite.
    /// </summary>
    public IWizardPageViewModel? CurrentPage => _currentIndex >= 0 && _currentIndex < _pages.Count ? _pages[_currentIndex] : null;

    /// <summary>
    /// Aktueller 0-basierter Index.
    /// </summary>
    public int CurrentIndex => _currentIndex;

    /// <summary>
    /// Finale Seitenliste des Wizards.
    /// </summary>
    public IReadOnlyList<IWizardPageViewModel> Pages => _pages;

    /// <summary>
    /// Initialisiert den Navigator mit der finalen Seitenliste.
    /// </summary>
    public void Initialize(IEnumerable<IWizardPageViewModel> pages)
    {
        _pages.Clear();
        _pages.AddRange(pages);
        _currentIndex = _pages.Count > 0 ? 0 : -1;
    }

    /// <summary>
    /// Wechselt zur nächsten Seite.
    /// </summary>
    public bool MoveNext()
    {
        if (_currentIndex + 1 >= _pages.Count)
            return false;

        _currentIndex++;
        return true;
    }

    /// <summary>
    /// Wechselt zur vorherigen Seite.
    /// </summary>
    public bool MoveBack()
    {
        if (_currentIndex <= 0)
            return false;

        _currentIndex--;
        return true;
    }
}

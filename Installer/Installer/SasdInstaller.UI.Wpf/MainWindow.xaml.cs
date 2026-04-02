using System.Windows;
using SasdInstaller.UI.Wpf.ViewModels;

namespace SasdInstaller.UI.Wpf;

/// <summary>
/// Hauptfenster des Wizards.
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// Erstellt das Fenster und startet nach dem Laden das Initialisieren des ViewModels.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();

        Loaded += (_, _) =>
        {
            if (DataContext is MainWindowViewModel vm)
            {
                // Der Command kümmert sich selbst um async/sync.
                vm.LoadCommand.Execute(null);
            }
        };
    }
}

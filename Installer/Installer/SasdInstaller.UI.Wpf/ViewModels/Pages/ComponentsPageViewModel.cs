using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// Seite zur Auswahl optionaler Komponenten im gleichen ruhigen Kartenstil.
/// </summary>
public sealed class ComponentsPageViewModel : WizardPageViewModelBase
{
    public ComponentsPageViewModel(WizardState wizardState) : base(wizardState)
    {
    }

    public override string Title => "Komponenten auswählen";
    public override string Description => "Wählen Sie die Bestandteile der Installation. Die Voreinstellungen bilden ein typisches Enterprise-Setup mit Dokumentation und Verknüpfungen ab.";
    public override string StepTitle => "Komponenten";
    public override string StepGlyph => "Components";
    public override string StepCaption => "Umfang und Verknüpfungen";

    public bool InstallMainProgram { get; set; } = true;
    public bool InstallDocumentation { get; set; } = true;
    public bool InstallExamples { get; set; }
    public bool CreateDesktopShortcut { get; set; } = true;
    public bool CreateStartMenuShortcut { get; set; } = true;
    public string FootprintSummary => InstallExamples ? "Geschätzter Umfang: Standardpaket plus Beispieldaten." : "Geschätzter Umfang: Standardpaket ohne Beispieldaten.";
}

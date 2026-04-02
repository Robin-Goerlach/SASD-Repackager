using SasdInstaller.UI.Wpf.Navigation;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// Simulierte Fortschrittsseite für die UI-/UX-Version 1.1.
/// </summary>
public sealed class ProgressPageViewModel : WizardPageViewModelBase
{
    private double _progressValue;
    private string _currentPhase = "Installationsplan wird vorbereitet";
    private string _detailText = "Die eigentliche Installations-Engine wird in einer späteren Version angeschlossen.";
    private bool _isFinished;

    public ProgressPageViewModel(WizardState wizardState) : base(wizardState)
    {
    }

    public override string Title => "Installation wird vorbereitet";
    public override string Description => "Diese Seite zeigt bereits die gewünschte ruhige Progress-Oberfläche. In der nächsten technischen Ausbaustufe wird sie an die echte Installations-Engine gekoppelt.";
    public override string StepTitle => "Installation";
    public override string StepGlyph => "Progress";
    public override string StepCaption => "Fortschritt und Rückmeldung";
    public override bool CanGoBack => false;
    public override bool CanGoNext => IsFinished;

    public double ProgressValue
    {
        get => _progressValue;
        private set
        {
            if (Math.Abs(_progressValue - value) < 0.001) return;
            _progressValue = value;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(ProgressPercentText));
        }
    }

    public string ProgressPercentText => $"{ProgressValue:0}%";
    public string CurrentPhase { get => _currentPhase; private set { if (_currentPhase == value) return; _currentPhase = value; RaisePropertyChanged(); } }
    public string DetailText { get => _detailText; private set { if (_detailText == value) return; _detailText = value; RaisePropertyChanged(); } }
    public bool IsFinished { get => _isFinished; private set { if (_isFinished == value) return; _isFinished = value; RaisePropertyChanged(); RaisePropertyChanged(nameof(CanGoNext)); } }

    public override async Task OnEnterAsync()
    {
        if (IsFinished) return;
        var phases = new[]
        {
            (18d, "Installationsplan wird erstellt", "Aktionen, Komponenten und Zielpfad werden konsistent geprüft."),
            (44d, "Dateioperationen werden vorbereitet", "Verzeichnisse, Kopierlisten und Verknüpfungen würden an dieser Stelle aufgelöst."),
            (72d, "Konfigurations- und Plattformschritte werden vorbereitet", "Spätere Versionen koppeln hier Logging, Registry, Datenbank und Dienste ein."),
            (100d, "UI-Prototyp abgeschlossen", "Die Fortschrittsseite ist bereit, um in der nächsten Stufe mit der echten Engine verbunden zu werden.")
        };
        foreach (var phase in phases)
        {
            CurrentPhase = phase.Item2;
            DetailText = phase.Item3;
            ProgressValue = phase.Item1;
            await Task.Delay(280);
        }
        IsFinished = true;
    }
}

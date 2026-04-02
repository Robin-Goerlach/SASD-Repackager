using System.Collections.ObjectModel;
using SasdInstaller.UI.Wpf.Localization;
using SasdInstaller.UI.Wpf.Navigation;
using SasdInstaller.UI.Wpf.ViewModels.Progress;

namespace SasdInstaller.UI.Wpf.ViewModels.Pages;

/// <summary>
/// Fortschrittsseite mit realistisch wirkendem, aber noch simuliertem Ablauf.
/// </summary>
public sealed class ProgressPageViewModel : WizardPageViewModelBase
{
    private readonly List<ProgressOperationViewModel> _operations = new();
    private double _progressValue;
    private string _currentPhase = string.Empty;
    private string _detailText = string.Empty;
    private bool _isFinished;
    private bool _hasRun;

    public ProgressPageViewModel(WizardState wizardState, ILocalizationService localizationService)
        : base(wizardState, localizationService)
    {
        BuildOperationList();
        Operations = new ObservableCollection<ProgressOperationViewModel>(_operations);
    }

    public override string Title => LocalizationService.GetString("Progress.Title");
    public override string Description => LocalizationService.GetString("Progress.Body");
    public override string StepTitle => WizardState.Context.PreferredCulture.StartsWith("de", StringComparison.OrdinalIgnoreCase) ? "Installation" : "Installation";
    public override string StepGlyph => "Progress";
    public override string StepCaption => WizardState.Context.PreferredCulture.StartsWith("de", StringComparison.OrdinalIgnoreCase) ? "Fortschritt und Rückmeldung" : "Progress and feedback";
    public override bool CanGoBack => false;
    public override bool CanGoNext => IsFinished;

    public ObservableCollection<ProgressOperationViewModel> Operations { get; }

    public double ProgressValue
    {
        get => _progressValue;
        private set
        {
            if (Math.Abs(_progressValue - value) < 0.001)
                return;
            _progressValue = value;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(ProgressPercentText));
        }
    }

    public string ProgressPercentText => $"{ProgressValue:0}%";

    public string CurrentPhase
    {
        get => _currentPhase;
        private set { if (_currentPhase == value) return; _currentPhase = value; RaisePropertyChanged(); }
    }

    public string DetailText
    {
        get => _detailText;
        private set { if (_detailText == value) return; _detailText = value; RaisePropertyChanged(); }
    }

    public bool IsFinished
    {
        get => _isFinished;
        private set
        {
            if (_isFinished == value)
                return;
            _isFinished = value;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(CanGoNext));
        }
    }

    public string PlanTag => LocalizationService.GetString("Progress.Tag.Plan");
    public string FeedbackTag => LocalizationService.GetString("Progress.Tag.Feedback");
    public string ReadyTag => LocalizationService.GetString("Progress.Tag.Ready");

    public override async Task OnEnterAsync()
    {
        if (_hasRun)
            return;

        _hasRun = true;
        CurrentPhase = Operations.FirstOrDefault()?.Title ?? string.Empty;
        DetailText = Operations.FirstOrDefault()?.Detail ?? string.Empty;

        var total = Math.Max(Operations.Count, 1);
        for (var index = 0; index < Operations.Count; index++)
        {
            var operation = Operations[index];
            SetCurrentOperation(index);
            CurrentPhase = operation.Title;
            DetailText = operation.Detail;

            var start = index == 0 ? 0d : ((index * 100d) / total);
            var target = ((index + 1) * 100d) / total;
            foreach (var value in CreateSmoothRange(start, target, 10))
            {
                ProgressValue = value;
                await Task.Delay(85);
            }

            operation.IsCurrent = false;
            operation.IsCompleted = true;
        }

        ProgressValue = 100d;
        IsFinished = true;
    }

    private void BuildOperationList()
    {
        _operations.Clear();
        _operations.Add(new ProgressOperationViewModel(LocalizationService.GetString("Progress.Step.Validate"), LocalizationService.GetString("Progress.Step.Validate.Detail"), "Summary"));
        _operations.Add(new ProgressOperationViewModel(LocalizationService.GetString("Progress.Step.Directory"), LocalizationService.GetString("Progress.Step.Directory.Detail"), "Path"));
        _operations.Add(new ProgressOperationViewModel(LocalizationService.GetString("Progress.Step.CopyMain"), LocalizationService.GetString("Progress.Step.CopyMain.Detail"), "Package"));

        if (IsComponentSelected("Documentation"))
            _operations.Add(new ProgressOperationViewModel(LocalizationService.GetString("Progress.Step.CopyDocs"), LocalizationService.GetString("Progress.Step.CopyDocs.Detail"), "Documentation"));
        if (IsComponentSelected("Examples"))
            _operations.Add(new ProgressOperationViewModel(LocalizationService.GetString("Progress.Step.CopyExamples"), LocalizationService.GetString("Progress.Step.CopyExamples.Detail"), "Samples"));
        if (IsComponentSelected("DesktopShortcut") || IsComponentSelected("StartMenuShortcut"))
            _operations.Add(new ProgressOperationViewModel(LocalizationService.GetString("Progress.Step.Shortcuts"), LocalizationService.GetString("Progress.Step.Shortcuts.Detail"), "ShortcutGroup"));

        _operations.Add(new ProgressOperationViewModel(LocalizationService.GetString("Progress.Step.Finalize"), LocalizationService.GetString("Progress.Step.Finalize.Detail"), "Finish"));
    }

    private bool IsComponentSelected(string id)
        => WizardState.Context.Components.TryGetValue(id, out var selection) && selection.Selected;

    private void SetCurrentOperation(int currentIndex)
    {
        for (var index = 0; index < Operations.Count; index++)
        {
            Operations[index].IsCurrent = index == currentIndex;
            Operations[index].IsCompleted = index < currentIndex;
        }
    }

    private static IEnumerable<double> CreateSmoothRange(double start, double end, int steps)
    {
        if (steps <= 1)
        {
            yield return end;
            yield break;
        }

        var delta = (end - start) / steps;
        for (var step = 1; step <= steps; step++)
            yield return start + (delta * step);
    }

    protected override void OnCultureChanged(object? sender, EventArgs e)
    {
        BuildOperationList();
        Operations.Clear();
        foreach (var operation in _operations)
            Operations.Add(operation);

        base.OnCultureChanged(sender, e);
        RaisePropertyChanged(nameof(PlanTag), nameof(FeedbackTag), nameof(ReadyTag));
    }
}

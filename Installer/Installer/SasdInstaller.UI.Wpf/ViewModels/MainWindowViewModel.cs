using System.Collections.ObjectModel;
using System.Windows;
using SasdInstaller.Core.Enums;
using SasdInstaller.Core.Services;
using SasdInstaller.UI.Wpf.Commands;
using SasdInstaller.UI.Wpf.Navigation;
using SasdInstaller.UI.Wpf.ViewModels.Pages;
using SasdInstaller.UI.Wpf.ViewModels.Shell;

namespace SasdInstaller.UI.Wpf.ViewModels;

/// <summary>
/// Zentrales ViewModel des Hauptfensters.
/// </summary>
public sealed class MainWindowViewModel : ViewModelBase
{
    private readonly ISetupDefinitionLoader _definitionLoader;
    private readonly ISetupContextFactory _contextFactory;
    private readonly IEnvironmentService _environmentService;
    private readonly IVariableResolver _variableResolver;
    private readonly WizardNavigator _navigator = new();

    private WizardState? _wizardState;
    private IWizardPageViewModel? _currentPage;
    private string _productName = "SASD Installer";
    private string _productVersion = "";
    private string _publisher = "SASD GmbH";
    private string _sidebarStatusText = "Setup wird initialisiert.";
    private string _footerLeadText = "Technisch ruhiger Wizard im Enterprise-Stil";
    private string _footerSubText = "Klar geführte Einrichtung mit nachvollziehbaren Schritten.";

    public MainWindowViewModel(ISetupDefinitionLoader definitionLoader, ISetupContextFactory contextFactory, IEnvironmentService environmentService, IVariableResolver variableResolver)
    {
        _definitionLoader = definitionLoader;
        _contextFactory = contextFactory;
        _environmentService = environmentService;
        _variableResolver = variableResolver;

        Steps = new ObservableCollection<WizardStepItemViewModel>();
        LoadCommand = new AsyncRelayCommand(LoadAsync);
        NextCommand = new AsyncRelayCommand(GoNextAsync, () => CanGoNext);
        BackCommand = new AsyncRelayCommand(GoBackAsync, () => CanGoBack);
        CancelCommand = new AsyncRelayCommand(CancelAsync, () => CanCancel);
    }

    public string ProductName { get => _productName; private set { if (_productName == value) return; _productName = value; RaisePropertyChanged(); } }
    public string ProductVersion { get => _productVersion; private set { if (_productVersion == value) return; _productVersion = value; RaisePropertyChanged(); } }
    public string Publisher { get => _publisher; private set { if (_publisher == value) return; _publisher = value; RaisePropertyChanged(); } }
    public string SidebarStatusText { get => _sidebarStatusText; private set { if (_sidebarStatusText == value) return; _sidebarStatusText = value; RaisePropertyChanged(); } }
    public string FooterLeadText { get => _footerLeadText; private set { if (_footerLeadText == value) return; _footerLeadText = value; RaisePropertyChanged(); } }
    public string FooterSubText { get => _footerSubText; private set { if (_footerSubText == value) return; _footerSubText = value; RaisePropertyChanged(); } }

    public IWizardPageViewModel? CurrentPage
    {
        get => _currentPage;
        private set
        {
            _currentPage = value;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(CanGoNext));
            RaisePropertyChanged(nameof(CanGoBack));
            RaisePropertyChanged(nameof(CanCancel));
            RaisePropertyChanged(nameof(PrimaryActionText));
            RaisePropertyChanged(nameof(CurrentStepText));
            RaisePropertyChanged(nameof(CurrentContextSummary));
            NextCommand.RaiseCanExecuteChanged();
            BackCommand.RaiseCanExecuteChanged();
            CancelCommand.RaiseCanExecuteChanged();
            UpdateFooterText();
        }
    }

    public ObservableCollection<WizardStepItemViewModel> Steps { get; }
    public bool CanGoNext => CurrentPage?.CanGoNext ?? false;
    public bool CanGoBack => CurrentPage?.CanGoBack ?? false;
    public bool CanCancel => CurrentPage?.CanCancel ?? false;

    public string PrimaryActionText
    {
        get
        {
            if (CurrentPage is SummaryPageViewModel)
                return "Installieren";
            if (CurrentPage is FinishPageViewModel)
                return "Schließen";
            return "Weiter";
        }
    }

    public string CurrentStepText => Steps.Count == 0 ? string.Empty : $"Schritt {_navigator.CurrentIndex + 1} von {Steps.Count}";
    public string CurrentContextSummary => _wizardState is null ? "Setup wird vorbereitet" : $"{GetInstallModeSummary()} • {GetInstallScopeSummary()}";

    public AsyncRelayCommand LoadCommand { get; }
    public AsyncRelayCommand NextCommand { get; }
    public AsyncRelayCommand BackCommand { get; }
    public AsyncRelayCommand CancelCommand { get; }

    private async Task LoadAsync()
    {
        var definition = await _definitionLoader.LoadAsync("setup.ini");
        var context = _contextFactory.CreateDefaultContext(definition);
        context.IsAdmin = _environmentService.IsCurrentProcessElevated();
        context.CurrentUserName = _environmentService.GetCurrentUserName();
        context.Install.InstallDirectory = _environmentService.ExpandEnvironmentVariables(context.Install.InstallDirectory);

        ProductName = context.Product.Name;
        ProductVersion = string.IsNullOrWhiteSpace(context.Product.Version) ? "Version unbekannt" : context.Product.Version;
        Publisher = string.IsNullOrWhiteSpace(context.Product.Publisher) ? "Hersteller unbekannt" : context.Product.Publisher;

        _wizardState = new WizardState(definition, context);
        var pages = BuildPages(_wizardState);
        _navigator.Initialize(pages);
        BuildStepItems(_navigator.Pages);
        CurrentPage = _navigator.CurrentPage;
        UpdateStepState();
        SidebarStatusText = "Bitte prüfen Sie die Angaben Schritt für Schritt.";

        if (CurrentPage is not null)
            await CurrentPage.OnEnterAsync();
    }

    private List<IWizardPageViewModel> BuildPages(WizardState state)
    {
        var list = new List<IWizardPageViewModel>();
        if (state.Definition.Pages.ShowWelcomePage) list.Add(new WelcomePageViewModel(state, _variableResolver));
        if (state.Definition.Pages.ShowInstallModePage) list.Add(new InstallModePageViewModel(state, _variableResolver));
        if (state.Definition.Pages.ShowScopePage) list.Add(new ScopePageViewModel(state, _variableResolver, _environmentService));
        if (state.Definition.Pages.ShowPathPage) list.Add(new PathPageViewModel(state, _variableResolver));
        if (state.Definition.Pages.ShowComponentsPage) list.Add(new ComponentsPageViewModel(state));
        if (state.Definition.Pages.ShowSummaryPage) list.Add(new SummaryPageViewModel(state, _variableResolver));

        // Progress und Abschluss sind bewusst fest verdrahtet,
        // damit die Zielanmutung für Version 1.1 vollständig sichtbar wird.
        list.Add(new ProgressPageViewModel(state));
        list.Add(new FinishPageViewModel(state));
        return list;
    }

    private void BuildStepItems(IReadOnlyList<IWizardPageViewModel> pages)
    {
        Steps.Clear();
        for (var index = 0; index < pages.Count; index++)
        {
            var page = pages[index];
            Steps.Add(new WizardStepItemViewModel(index + 1, page.StepTitle, page.StepGlyph, page.StepCaption));
        }
    }

    private void UpdateStepState()
    {
        for (var index = 0; index < Steps.Count; index++)
        {
            var step = Steps[index];
            step.IsCurrent = index == _navigator.CurrentIndex;
            step.IsCompleted = index < _navigator.CurrentIndex;
        }
        RaisePropertyChanged(nameof(CurrentStepText));
        RaisePropertyChanged(nameof(CurrentContextSummary));
        SidebarStatusText = CurrentPage is null ? "Wizard wird vorbereitet." : $"Aktiver Bereich: {CurrentPage.StepTitle}";
        UpdateFooterText();
    }

    private async Task GoNextAsync()
    {
        if (CurrentPage is null)
            return;
        if (CurrentPage is FinishPageViewModel)
        {
            Application.Current.Shutdown();
            return;
        }

        var validation = await CurrentPage.ValidateAsync();
        if (!validation.IsValid)
        {
            SidebarStatusText = validation.Errors.FirstOrDefault()?.Message ?? "Bitte korrigieren Sie die Eingaben auf dieser Seite.";
            return;
        }

        await CurrentPage.OnLeaveAsync();
        if (_navigator.MoveNext())
        {
            CurrentPage = _navigator.CurrentPage;
            UpdateStepState();
            if (CurrentPage is not null)
                await CurrentPage.OnEnterAsync();
        }
    }

    private async Task GoBackAsync()
    {
        if (CurrentPage is not null)
            await CurrentPage.OnLeaveAsync();
        if (_navigator.MoveBack())
        {
            CurrentPage = _navigator.CurrentPage;
            UpdateStepState();
            if (CurrentPage is not null)
                await CurrentPage.OnEnterAsync();
        }
    }

    private Task CancelAsync()
    {
        Application.Current.Shutdown();
        return Task.CompletedTask;
    }

    private void UpdateFooterText()
    {
        switch (CurrentPage)
        {
            case ComponentsPageViewModel:
                FooterLeadText = "Installationsumfang präzise steuern";
                FooterSubText = "Komponenten, Verknüpfungen und Dokumentation bleiben nachvollziehbar getrennt.";
                break;
            case ProgressPageViewModel:
                FooterLeadText = "Ruhige Fortschrittsdarstellung";
                FooterSubText = "Status, Fortschritt und Detailinformation werden klar voneinander getrennt.";
                break;
            case FinishPageViewModel:
                FooterLeadText = "Klarer Abschluss ohne Überraschungen";
                FooterSubText = "Ergebnis, nächste Schritte und spätere Erweiterungen bleiben transparent.";
                break;
            default:
                FooterLeadText = "Technisch ruhiger Wizard im Enterprise-Stil";
                FooterSubText = "Klar geführte Einrichtung mit nachvollziehbaren Schritten.";
                break;
        }
    }

    private string GetInstallModeSummary() => _wizardState!.Context.Install.Mode == InstallMode.Standard ? "Standard" : "Benutzerdefiniert";
    private string GetInstallScopeSummary() => _wizardState!.Context.Install.Scope == InstallScope.PerMachine ? "Alle Benutzer" : "Aktueller Benutzer";
}

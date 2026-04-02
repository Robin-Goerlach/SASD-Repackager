using System.Windows;
using SasdInstaller.Core.Services;
using SasdInstaller.UI.Wpf.Commands;
using SasdInstaller.UI.Wpf.Navigation;
using SasdInstaller.UI.Wpf.ViewModels.Pages;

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

    private IWizardPageViewModel? _currentPage;

    /// <summary>Aktuell sichtbare Wizard-Seite.</summary>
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
            NextCommand.RaiseCanExecuteChanged();
            BackCommand.RaiseCanExecuteChanged();
            CancelCommand.RaiseCanExecuteChanged();
        }
    }

    /// <summary>Ob Weiter aktuell erlaubt ist.</summary>
    public bool CanGoNext => CurrentPage?.CanGoNext ?? false;
    /// <summary>Ob Zurück aktuell erlaubt ist.</summary>
    public bool CanGoBack => CurrentPage?.CanGoBack ?? false;
    /// <summary>Ob Abbrechen aktuell erlaubt ist.</summary>
    public bool CanCancel => CurrentPage?.CanCancel ?? false;

    /// <summary>Initialisiert den Wizard nach dem Start.</summary>
    public AsyncRelayCommand LoadCommand { get; }
    /// <summary>Wechselt zur nächsten Seite.</summary>
    public AsyncRelayCommand NextCommand { get; }
    /// <summary>Wechselt zur vorherigen Seite.</summary>
    public AsyncRelayCommand BackCommand { get; }
    /// <summary>Beendet die Anwendung.</summary>
    public AsyncRelayCommand CancelCommand { get; }

    /// <summary>
    /// Erstellt das Haupt-ViewModel.
    /// </summary>
    public MainWindowViewModel(
        ISetupDefinitionLoader definitionLoader,
        ISetupContextFactory contextFactory,
        IEnvironmentService environmentService,
        IVariableResolver variableResolver)
    {
        _definitionLoader = definitionLoader;
        _contextFactory = contextFactory;
        _environmentService = environmentService;
        _variableResolver = variableResolver;

        LoadCommand = new AsyncRelayCommand(LoadAsync);
        NextCommand = new AsyncRelayCommand(GoNextAsync, () => CanGoNext);
        BackCommand = new AsyncRelayCommand(GoBackAsync, () => CanGoBack);
        CancelCommand = new AsyncRelayCommand(CancelAsync, () => CanCancel);
    }

    private async Task LoadAsync()
    {
        // setup.ini liegt bewusst im Ausgabeverzeichnis des WPF-Projekts.
        var definition = await _definitionLoader.LoadAsync("setup.ini");
        var context = _contextFactory.CreateDefaultContext(definition);

        context.IsAdmin = _environmentService.IsCurrentProcessElevated();
        context.CurrentUserName = _environmentService.GetCurrentUserName();
        context.Install.InstallDirectory = _environmentService.ExpandEnvironmentVariables(context.Install.InstallDirectory);

        var wizardState = new WizardState(definition, context);
        var pages = BuildPages(wizardState);

        _navigator.Initialize(pages);
        CurrentPage = _navigator.CurrentPage;

        if (CurrentPage is not null)
            await CurrentPage.OnEnterAsync();
    }

    private List<IWizardPageViewModel> BuildPages(WizardState state)
    {
        // Für die Minimalversion ist die Seitenliste hier noch direkt aufgebaut.
        // Später sollte eine eigene PageFactory daraus werden.
        var list = new List<IWizardPageViewModel>();

        if (state.Definition.Pages.ShowWelcomePage)
            list.Add(new WelcomePageViewModel(state, _variableResolver));
        if (state.Definition.Pages.ShowInstallModePage)
            list.Add(new InstallModePageViewModel(state, _variableResolver));
        if (state.Definition.Pages.ShowScopePage)
            list.Add(new ScopePageViewModel(state, _variableResolver, _environmentService));
        if (state.Definition.Pages.ShowPathPage)
            list.Add(new PathPageViewModel(state, _variableResolver));
        if (state.Definition.Pages.ShowSummaryPage)
            list.Add(new SummaryPageViewModel(state, _variableResolver));

        return list;
    }

    private async Task GoNextAsync()
    {
        if (CurrentPage is null)
            return;

        var validation = await CurrentPage.ValidateAsync();
        if (!validation.IsValid)
        {
            // Minimalversion: noch keine gesonderte UI-Fehleranzeige.
            return;
        }

        await CurrentPage.OnLeaveAsync();

        if (_navigator.MoveNext())
        {
            CurrentPage = _navigator.CurrentPage;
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
            if (CurrentPage is not null)
                await CurrentPage.OnEnterAsync();
        }
    }

    private Task CancelAsync()
    {
        Application.Current.Shutdown();
        return Task.CompletedTask;
    }
}

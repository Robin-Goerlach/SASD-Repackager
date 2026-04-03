using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using SasdInstaller.Core.Enums;
using SasdInstaller.Core.Services;
using SasdInstaller.UI.Wpf.Commands;
using SasdInstaller.UI.Wpf.Localization;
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
    private readonly ILocalizationService _localizationService;
    private readonly WizardNavigator _navigator = new();

    private WizardState? _wizardState;
    private IWizardPageViewModel? _currentPage;
    private string _productName = "SASD Installer";
    private string _productVersion = string.Empty;
    private string _publisher = "SASD GmbH";
    private string _sidebarStatusText = string.Empty;
    private string _footerLeadText = string.Empty;
    private string _footerSubText = string.Empty;
    private LanguageOption? _selectedLanguage;

    public MainWindowViewModel(
        ISetupDefinitionLoader definitionLoader,
        ISetupContextFactory contextFactory,
        IEnvironmentService environmentService,
        IVariableResolver variableResolver,
        ILocalizationService localizationService)
    {
        _definitionLoader = definitionLoader;
        _contextFactory = contextFactory;
        _environmentService = environmentService;
        _variableResolver = variableResolver;
        _localizationService = localizationService;
        _localizationService.CultureChanged += OnCultureChanged;

        Steps = new ObservableCollection<WizardStepItemViewModel>();
        AvailableLanguages = new ObservableCollection<LanguageOption>(_localizationService.SupportedLanguages);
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

    public ObservableCollection<LanguageOption> AvailableLanguages { get; }

    public LanguageOption? SelectedLanguage
    {
        get => _selectedLanguage;
        set
        {
            if (_selectedLanguage?.CultureName == value?.CultureName)
                return;

            _selectedLanguage = value;
            RaisePropertyChanged();

            if (value is not null)
                _localizationService.SetCulture(value.CultureName);
        }
    }

    public IWizardPageViewModel? CurrentPage
    {
        get => _currentPage;
        private set
        {
            _currentPage = value;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(CanGoNext), nameof(CanGoBack), nameof(CanCancel), nameof(PrimaryActionText), nameof(CurrentStepText), nameof(CurrentContextSummary));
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

    public string BackText => _localizationService.GetString("Common.Back");
    public string CancelText => _localizationService.GetString("Common.Cancel");
    public string LanguageLabel => _localizationService.GetString("Common.Language");
    public string ContextLabel => _localizationService.GetString("Sidebar.Context");
    public string StatusLabel => _localizationService.GetString("Sidebar.Status");

    public string PrimaryActionText
    {
        get
        {
            if (CurrentPage is SummaryPageViewModel)
                return _localizationService.GetString("Common.Install");
            if (CurrentPage is FinishPageViewModel)
                return _localizationService.GetString("Common.Close");
            return _localizationService.GetString("Common.Next");
        }
    }

    public string CurrentStepText => Steps.Count == 0 ? string.Empty : $"{_navigator.CurrentIndex + 1}/{Steps.Count}";
    public string CurrentContextSummary => _wizardState is null ? string.Empty : $"{GetInstallModeSummary()} • {GetInstallScopeSummary()}";

    public AsyncRelayCommand LoadCommand { get; }
    public AsyncRelayCommand NextCommand { get; }
    public AsyncRelayCommand BackCommand { get; }
    public AsyncRelayCommand CancelCommand { get; }

    private async Task LoadAsync()
    {
        // setup.ini aus dem Ausgabeverzeichnis laden, damit Starten aus Visual Studio und aus dem Explorer gleich funktioniert.
        var setupPath = Path.Combine(AppContext.BaseDirectory, "setup.ini");
        var definition = await _definitionLoader.LoadAsync(setupPath);
        var context = _contextFactory.CreateDefaultContext(definition);
        context.IsAdmin = _environmentService.IsCurrentProcessElevated();
        context.CurrentUserName = _environmentService.GetCurrentUserName();
        context.Install.InstallDirectory = _environmentService.ExpandEnvironmentVariables(context.Install.InstallDirectory);

        ProductName = context.Product.Name;
        ProductVersion = context.Product.Version;
        Publisher = context.Product.Publisher;

        // Sprache zuerst aus setup.ini übernehmen und dann im Installer aktivieren.
        var initialLanguage = _localizationService.SupportedLanguages.FirstOrDefault(option => string.Equals(option.CultureName, context.PreferredCulture, StringComparison.OrdinalIgnoreCase))
            ?? _localizationService.SupportedLanguages.First();
        _localizationService.SetCulture(initialLanguage.CultureName);
        SelectedLanguage = initialLanguage;

        _wizardState = new WizardState(definition, context, _variableResolver);
        var pages = BuildPages(_wizardState);
        _navigator.Initialize(pages);
        BuildStepItems(_navigator.Pages);
        CurrentPage = _navigator.CurrentPage;
        UpdateStepState();
        SidebarStatusText = _localizationService.GetString("Sidebar.Ready");

        if (CurrentPage is not null)
            await CurrentPage.OnEnterAsync();
    }

    private List<IWizardPageViewModel> BuildPages(WizardState state)
    {
        var list = new List<IWizardPageViewModel>();
        if (state.Definition.Pages.ShowWelcomePage) list.Add(new WelcomePageViewModel(state, _localizationService));
        if (state.Definition.Pages.ShowInstallModePage) list.Add(new InstallModePageViewModel(state, _localizationService));
        if (state.Definition.Pages.ShowScopePage) list.Add(new ScopePageViewModel(state, _localizationService, _environmentService));
        if (state.Definition.Pages.ShowPathPage) list.Add(new PathPageViewModel(state, _localizationService));
        if (state.Definition.Pages.ShowComponentsPage) list.Add(new ComponentsPageViewModel(state, _localizationService));
        if (state.Definition.Pages.ShowSummaryPage) list.Add(new SummaryPageViewModel(state, _localizationService));
        list.Add(new ProgressPageViewModel(state, _localizationService));
        list.Add(new FinishPageViewModel(state, _localizationService));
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
            if (index < _navigator.Pages.Count)
            {
                step.Title = _navigator.Pages[index].StepTitle;
                step.Caption = _navigator.Pages[index].StepCaption;
            }
        }

        RaisePropertyChanged(nameof(CurrentStepText), nameof(CurrentContextSummary));
        SidebarStatusText = CurrentPage is null ? string.Empty : $"{StatusLabel}: {CurrentPage.StepTitle}";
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
            SidebarStatusText = validation.Errors.FirstOrDefault()?.Message ?? _localizationService.GetString("Sidebar.Ready");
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

    private void OnCultureChanged(object? sender, EventArgs e)
    {
        if (_wizardState is not null)
            _wizardState.Context.PreferredCulture = _localizationService.CurrentCultureName;

        RaisePropertyChanged(nameof(BackText), nameof(CancelText), nameof(LanguageLabel), nameof(ContextLabel), nameof(StatusLabel), nameof(PrimaryActionText), nameof(CurrentContextSummary));
        UpdateStepState();
        UpdateFooterText();
    }

    private void UpdateFooterText()
    {
        var pageKey = CurrentPage switch
        {
            WelcomePageViewModel => "Welcome",
            InstallModePageViewModel => "InstallMode",
            ScopePageViewModel => "Scope",
            PathPageViewModel => "Path",
            ComponentsPageViewModel => "Components",
            SummaryPageViewModel => "Summary",
            ProgressPageViewModel => "Progress",
            FinishPageViewModel => "Finish",
            _ => "Welcome"
        };

        FooterLeadText = _localizationService.GetString($"Footer.{pageKey}.Lead");
        FooterSubText = _localizationService.GetString($"Footer.{pageKey}.Sub");
    }

    private string GetInstallModeSummary() => _wizardState?.Context.Install.Mode == InstallMode.Custom
        ? _localizationService.GetString("InstallMode.Custom.Title")
        : _localizationService.GetString("InstallMode.Standard.Title");

    private string GetInstallScopeSummary() => _wizardState?.Context.Install.Scope == InstallScope.PerMachine
        ? _localizationService.GetString("Scope.PerMachine.Title")
        : _localizationService.GetString("Scope.PerUser.Title");
}

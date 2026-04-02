using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using SasdInstaller.Core.Services;
using SasdInstaller.Execution.Context;
using SasdInstaller.Execution.Variables;
using SasdInstaller.Parser.Ini;
using SasdInstaller.Parser.Loaders;
using SasdInstaller.Parser.Mapping;
using SasdInstaller.UI.Wpf.Services;
using SasdInstaller.UI.Wpf.ViewModels;

namespace SasdInstaller.UI.Wpf;

/// <summary>
/// Einstiegspunkt der WPF-Anwendung.
/// </summary>
public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    /// <summary>
    /// Startet die Anwendung und baut die DI-Registrierung auf.
    /// </summary>
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();

        // Parser und Definition laden.
        services.AddSingleton<IIniReader, SimpleIniReader>();
        services.AddSingleton<ISetupDefinitionMapper, SetupDefinitionMapper>();
        services.AddSingleton<ISetupDefinitionLoader, SetupDefinitionLoader>();

        // Execution-Minimaldienste.
        services.AddSingleton<ISetupContextFactory, SetupContextFactory>();
        services.AddSingleton<IVariableResolver, DefaultVariableResolver>();

        // Windows-/Umgebungsdienste.
        services.AddSingleton<IEnvironmentService, EnvironmentService>();

        // UI.
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<MainWindow>();

        _serviceProvider = services.BuildServiceProvider();

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.DataContext = _serviceProvider.GetRequiredService<MainWindowViewModel>();
        mainWindow.Show();
    }
}

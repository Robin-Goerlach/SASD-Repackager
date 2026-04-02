using SasdInstaller.Core.Definitions;
using SasdInstaller.Core.Enums;
using SasdInstaller.Core.Runtime;
using SasdInstaller.Core.Services;

namespace SasdInstaller.Execution.Context;

/// <summary>
/// Erzeugt den initialen Laufzeitkontext aus der geladenen Definition.
/// </summary>
public sealed class SetupContextFactory : ISetupContextFactory
{
    /// <inheritdoc />
    public SetupContext CreateDefaultContext(SetupDefinition definition)
    {
        // Hier werden nur Defaultwerte gesetzt.
        // Keine UI-Logik und keine Installationslogik.
        var context = new SetupContext();

        context.Product.Name = definition.Product.Name;
        context.Product.Version = definition.Product.Version;
        context.Product.Publisher = definition.Product.Publisher;

        context.Install.Mode = definition.Behavior.DefaultInstallMode;
        context.Install.Scope = definition.Behavior.DefaultScope;
        context.Install.InstallDirectory = definition.Behavior.DefaultScope == InstallScope.PerMachine
            ? definition.Paths.DefaultPerMachine
            : definition.Paths.DefaultPerUser;

        context.Logging.LogToFile = definition.Behavior.DefaultLogToFile;
        context.Logging.VerboseLogging = definition.Behavior.DefaultVerboseLogging;

        context.Shortcuts.CreateDesktopShortcut = definition.Shortcuts.DefaultDesktopShortcut;
        context.Shortcuts.CreateStartMenuShortcut = definition.Shortcuts.DefaultStartMenuShortcut;
        context.Shortcuts.StartMenuFolder = definition.Shortcuts.StartMenuFolder;

        return context;
    }
}

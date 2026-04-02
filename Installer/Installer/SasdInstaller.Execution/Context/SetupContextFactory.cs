using SasdInstaller.Core.Definitions;
using SasdInstaller.Core.Enums;
using SasdInstaller.Core.Runtime;
using SasdInstaller.Core.Services;

namespace SasdInstaller.Execution.Context;

/// <summary>
/// Erzeugt den ersten konsistenten Laufzeitkontext aus der statischen Setup-Definition.
/// </summary>
public sealed class SetupContextFactory : ISetupContextFactory
{
    /// <inheritdoc />
    public SetupContext CreateDefaultContext(SetupDefinition definition)
    {
        var context = new SetupContext
        {
            PreferredCulture = string.IsNullOrWhiteSpace(definition.Language) ? "de-DE" : definition.Language
        };

        // Produktdaten übernehmen.
        context.Product.Name = definition.Product.Name;
        context.Product.Version = definition.Product.Version;
        context.Product.Publisher = definition.Product.Publisher;

        // Standard-Installationsmodus und Ziel ableiten.
        context.Install.Mode = definition.Behavior.DefaultInstallMode;
        context.Install.Scope = definition.Behavior.DefaultScope;
        context.Install.InstallDirectory = definition.Behavior.DefaultScope == InstallScope.PerMachine
            ? definition.Paths.DefaultPerMachine
            : definition.Paths.DefaultPerUser;

        // Logging und Verknüpfungen übernehmen.
        context.Logging.LogToFile = definition.Behavior.DefaultLogToFile;
        context.Logging.VerboseLogging = definition.Behavior.DefaultVerboseLogging;
        context.Shortcuts.CreateDesktopShortcut = definition.Shortcuts.DefaultDesktopShortcut;
        context.Shortcuts.CreateStartMenuShortcut = definition.Shortcuts.DefaultStartMenuShortcut;
        context.Shortcuts.StartMenuFolder = definition.Shortcuts.StartMenuFolder;

        // Komponenten in eine reine Laufzeitauswahl übersetzen.
        foreach (var component in definition.Components.Values)
        {
            context.Components[component.Id] = new ComponentSelection
            {
                Id = component.Id,
                Selected = component.Required || component.SelectedByDefault
            };
        }

        context.Variables["CultureName"] = context.PreferredCulture;
        return context;
    }
}

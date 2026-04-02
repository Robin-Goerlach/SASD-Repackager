using SasdInstaller.Core.Definitions;
using SasdInstaller.Core.Enums;
using SasdInstaller.Parser.Ini;

namespace SasdInstaller.Parser.Mapping;

/// <summary>
/// Einfacher Mapper von INI-Sektionen auf das Core-Modell.
/// </summary>
public sealed class SetupDefinitionMapper : ISetupDefinitionMapper
{
    /// <inheritdoc />
    public SetupDefinition Map(IniDocument document)
    {
        var setup = document.GetSection("Setup");
        var product = document.GetSection("Product");
        var behavior = document.GetSection("Behavior");
        var pages = document.GetSection("Pages");
        var paths = document.GetSection("Paths");
        var shortcuts = document.GetSection("Shortcuts");

        var texts = new TextCatalog();
        MapTextSection(document, texts, "Texts.WelcomePage", "WelcomePage");
        MapTextSection(document, texts, "Texts.InstallModePage", "InstallModePage");
        MapTextSection(document, texts, "Texts.ScopePage", "ScopePage");
        MapTextSection(document, texts, "Texts.PathPage", "PathPage");
        MapTextSection(document, texts, "Texts.SummaryPage", "SummaryPage");

        return new SetupDefinition
        {
            SchemaVersion = setup?.GetString("SchemaVersion", "1.0") ?? "1.0",
            SetupId = setup?.GetString("SetupId") ?? string.Empty,
            Language = setup?.GetString("Language", "de") ?? "de",
            DefaultLogLevel = ParseLogLevel(setup?.GetString("LogLevel", "Info")),
            Product = new ProductDefinition
            {
                Name = product?.GetString("Name") ?? string.Empty,
                Version = product?.GetString("Version") ?? string.Empty,
                Publisher = product?.GetString("Publisher") ?? string.Empty,
                Description = product?.GetString("Description") ?? string.Empty
            },
            Behavior = new BehaviorDefinition
            {
                DefaultInstallMode = ParseInstallMode(behavior?.GetString("DefaultInstallMode", "Standard")),
                DefaultScope = ParseInstallScope(behavior?.GetString("DefaultScope", "PerUser")),
                RequireAdminForPerMachine = behavior?.GetBool("RequireAdminForPerMachine") ?? false,
                AllowVerboseLogging = behavior?.GetBool("AllowVerboseLogging") ?? false,
                AllowLogToFile = behavior?.GetBool("AllowLogToFile") ?? false,
                DefaultLogToFile = behavior?.GetBool("DefaultLogToFile") ?? false,
                DefaultVerboseLogging = behavior?.GetBool("DefaultVerboseLogging") ?? false,
                ShowProgressDetails = behavior?.GetBool("ShowProgressDetails") ?? false,
                AllowCancelDuringInstall = behavior?.GetBool("AllowCancelDuringInstall", true) ?? true
            },
            Pages = new PagesDefinition
            {
                ShowWelcomePage = pages?.GetBool("ShowWelcomePage", true) ?? true,
                ShowInstallModePage = pages?.GetBool("ShowInstallModePage", true) ?? true,
                ShowScopePage = pages?.GetBool("ShowScopePage", true) ?? true,
                ShowPathPage = pages?.GetBool("ShowPathPage", true) ?? true,
                ShowComponentsPage = pages?.GetBool("ShowComponentsPage", false) ?? false,
                ShowDatabasePage = pages?.GetBool("ShowDatabasePage", false) ?? false,
                ShowSummaryPage = pages?.GetBool("ShowSummaryPage", true) ?? true,
                ShowFinishPage = pages?.GetBool("ShowFinishPage", false) ?? false
            },
            Paths = new PathsDefinition
            {
                DefaultPerUser = paths?.GetString("DefaultPerUser") ?? string.Empty,
                DefaultPerMachine = paths?.GetString("DefaultPerMachine") ?? string.Empty,
                AllowCustomPath = paths?.GetBool("AllowCustomPath", true) ?? true
            },
            Shortcuts = new ShortcutsDefinition
            {
                AllowDesktopShortcut = shortcuts?.GetBool("AllowDesktopShortcut") ?? false,
                DefaultDesktopShortcut = shortcuts?.GetBool("DefaultDesktopShortcut") ?? false,
                AllowStartMenuShortcut = shortcuts?.GetBool("AllowStartMenuShortcut") ?? false,
                DefaultStartMenuShortcut = shortcuts?.GetBool("DefaultStartMenuShortcut") ?? false,
                StartMenuFolder = shortcuts?.GetString("StartMenuFolder") ?? string.Empty
            },
            Texts = texts
        };
    }

    // Einzelne Textsektionen werden hier bewusst zentral zugeordnet.
    private static void MapTextSection(IniDocument document, TextCatalog texts, string sectionName, string key)
    {
        var section = document.GetSection(sectionName);
        if (section is null)
            return;

        texts.Add(key, new PageText
        {
            Title = section.GetString("Title"),
            Body = section.GetString("Body")
        });
    }

    private static InstallMode ParseInstallMode(string? raw) =>
        string.Equals(raw, "Custom", StringComparison.OrdinalIgnoreCase)
            ? InstallMode.Custom
            : InstallMode.Standard;

    private static InstallScope ParseInstallScope(string? raw) =>
        string.Equals(raw, "PerMachine", StringComparison.OrdinalIgnoreCase)
            ? InstallScope.PerMachine
            : InstallScope.PerUser;

    private static LogLevel ParseLogLevel(string? raw) => raw?.ToLowerInvariant() switch
    {
        "trace" => LogLevel.Trace,
        "debug" => LogLevel.Debug,
        "warning" => LogLevel.Warning,
        "error" => LogLevel.Error,
        _ => LogLevel.Info
    };
}

using System.Text.RegularExpressions;
using SasdInstaller.Core.Definitions;
using SasdInstaller.Core.Enums;
using SasdInstaller.Parser.Ini;

namespace SasdInstaller.Parser.Mapping;

/// <summary>
/// Einfacher Mapper von INI-Sektionen auf das Core-Modell.
/// </summary>
public sealed class SetupDefinitionMapper : ISetupDefinitionMapper
{
    private static readonly Regex LocalizedTextSectionRegex = new(
        @"^Texts\.(?<culture>[A-Za-z]{2}(?:-[A-Za-z]{2})?)\.(?<page>[A-Za-z0-9]+)$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex InvariantTextSectionRegex = new(
        @"^Texts\.(?<page>[A-Za-z0-9]+)$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex ComponentSectionRegex = new(
        @"^Component\.(?<id>[A-Za-z0-9_\-]+)$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <inheritdoc />
    public SetupDefinition Map(IniDocument document)
    {
        var setup = document.GetSection("Setup");
        var product = document.GetSection("Product");
        var behavior = document.GetSection("Behavior");
        var pages = document.GetSection("Pages");
        var paths = document.GetSection("Paths");
        var shortcuts = document.GetSection("Shortcuts");

        var texts = MapTexts(document);
        var components = MapComponents(document);

        return new SetupDefinition
        {
            SchemaVersion = setup?.GetString("SchemaVersion", "1.0") ?? "1.0",
            SetupId = setup?.GetString("SetupId") ?? string.Empty,
            Language = setup?.GetString("Language", "de-DE") ?? "de-DE",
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
                ShowComponentsPage = pages?.GetBool("ShowComponentsPage", true) ?? true,
                ShowDatabasePage = pages?.GetBool("ShowDatabasePage", false) ?? false,
                ShowSummaryPage = pages?.GetBool("ShowSummaryPage", true) ?? true,
                ShowFinishPage = pages?.GetBool("ShowFinishPage", true) ?? true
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
            Components = components,
            Texts = texts
        };
    }

    private static TextCatalog MapTexts(IniDocument document)
    {
        var texts = new TextCatalog();

        foreach (var section in document.Sections.Values)
        {
            var localizedMatch = LocalizedTextSectionRegex.Match(section.Name);
            if (localizedMatch.Success)
            {
                texts.Add(
                    localizedMatch.Groups["page"].Value,
                    localizedMatch.Groups["culture"].Value,
                    new PageText
                    {
                        Title = section.GetString("Title"),
                        Body = section.GetString("Body")
                    });
                continue;
            }

            var invariantMatch = InvariantTextSectionRegex.Match(section.Name);
            if (invariantMatch.Success)
            {
                texts.Add(
                    invariantMatch.Groups["page"].Value,
                    string.Empty,
                    new PageText
                    {
                        Title = section.GetString("Title"),
                        Body = section.GetString("Body")
                    });
            }
        }

        return texts;
    }

    private static IReadOnlyDictionary<string, ComponentDefinition> MapComponents(IniDocument document)
    {
        var result = new Dictionary<string, ComponentDefinition>(StringComparer.OrdinalIgnoreCase);

        foreach (var section in document.Sections.Values)
        {
            var match = ComponentSectionRegex.Match(section.Name);
            if (!match.Success)
                continue;

            var id = match.Groups["id"].Value;
            result[id] = new ComponentDefinition
            {
                Id = id,
                DisplayText = section.GetString("Text", id),
                Description = section.GetString("Description"),
                GroupName = section.GetString("Group", "General"),
                SizeInMb = section.GetInt("SizeInMb", 0),
                IconKey = section.GetString("IconKey", "Package"),
                Visible = section.GetBool("Visible", true),
                SelectedByDefault = section.GetBool("Selected", false),
                Required = section.GetBool("Required", false)
            };
        }

        return result;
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

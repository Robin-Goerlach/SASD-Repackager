using SasdInstaller.Core.Enums;

namespace SasdInstaller.Core.Definitions;

/// <summary>
/// Gesamte, aus der setup.ini geladene Definition.
/// </summary>
public sealed class SetupDefinition
{
    /// <summary>Version des Definitionsschemas.</summary>
    public string SchemaVersion { get; init; } = "1.0";
    /// <summary>Technische Kennung des Setups.</summary>
    public string SetupId { get; init; } = string.Empty;
    /// <summary>Standardsprache des Setups.</summary>
    public string Language { get; init; } = "de";
    /// <summary>Default-Logstufe.</summary>
    public LogLevel DefaultLogLevel { get; init; } = LogLevel.Info;
    /// <summary>Produkt-Metadaten.</summary>
    public ProductDefinition Product { get; init; } = new();
    /// <summary>Allgemeine Wizard-Regeln.</summary>
    public BehaviorDefinition Behavior { get; init; } = new();
    /// <summary>Seitenschalter.</summary>
    public PagesDefinition Pages { get; init; } = new();
    /// <summary>Pfaddefinitionen.</summary>
    public PathsDefinition Paths { get; init; } = new();
    /// <summary>Shortcut-Definitionen.</summary>
    public ShortcutsDefinition Shortcuts { get; init; } = new();
    /// <summary>Spätere Komponenten.</summary>
    public IReadOnlyDictionary<string, ComponentDefinition> Components { get; init; } = new Dictionary<string, ComponentDefinition>(StringComparer.OrdinalIgnoreCase);
    /// <summary>Optionale Datenbankdefinition.</summary>
    public DatabaseDefinition? Database { get; init; }
    /// <summary>Optionale Sichtbarkeitsdefinition für DB-UI.</summary>
    public DatabaseUiDefinition? DatabaseUi { get; init; }
    /// <summary>Seitentexte.</summary>
    public TextCatalog Texts { get; init; } = new();
    /// <summary>Dateibezogene Definitionen.</summary>
    public FileDefinition Files { get; init; } = new();
    /// <summary>SQL-Skriptdefinitionen.</summary>
    public SqlScriptsDefinition SqlScripts { get; init; } = new();
    /// <summary>Registry-Definitionen.</summary>
    public RegistryDefinition Registry { get; init; } = new();
}

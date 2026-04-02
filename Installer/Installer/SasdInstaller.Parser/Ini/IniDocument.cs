namespace SasdInstaller.Parser.Ini;

/// <summary>
/// Einfaches INI-Dokument mit Abschnittssammlung.
/// </summary>
public sealed class IniDocument
{
    /// <summary>Alle gefundenen Sektionen.</summary>
    public Dictionary<string, IniSection> Sections { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Liefert eine Sektion oder null.</summary>
    public IniSection? GetSection(string name) => Sections.TryGetValue(name, out var section) ? section : null;
}

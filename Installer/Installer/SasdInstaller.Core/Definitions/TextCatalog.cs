namespace SasdInstaller.Core.Definitions;

/// <summary>
/// Verwaltet Seitentexte per Schlüssel.
/// </summary>
public sealed class TextCatalog
{
    // Das Dictionary bleibt intern, damit Aufrufer nur über Add/Get zugreifen.
    private readonly Dictionary<string, PageText> _texts = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Fügt einen Seitentext hinzu oder ersetzt ihn.
    /// </summary>
    public void Add(string key, PageText pageText) => _texts[key] = pageText;

    /// <summary>
    /// Liefert einen Text oder einen leeren Standardwert.
    /// </summary>
    public PageText Get(string key) => _texts.TryGetValue(key, out var value) ? value : new PageText();
}

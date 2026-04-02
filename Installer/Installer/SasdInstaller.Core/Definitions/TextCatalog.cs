namespace SasdInstaller.Core.Definitions;

/// <summary>
/// Verwaltet kulturabhängige Seitentexte mit einfachem Fallback.
/// </summary>
public sealed class TextCatalog
{
    // Erstes Dictionary = Seitenschlüssel, zweites Dictionary = Kulturbezeichner.
    private readonly Dictionary<string, Dictionary<string, PageText>> _texts = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Fügt einen Seitentext für eine bestimmte Kultur hinzu oder ersetzt ihn.
    /// </summary>
    public void Add(string pageKey, string cultureName, PageText pageText)
    {
        if (!_texts.TryGetValue(pageKey, out var cultureMap))
        {
            cultureMap = new Dictionary<string, PageText>(StringComparer.OrdinalIgnoreCase);
            _texts[pageKey] = cultureMap;
        }

        cultureMap[cultureName] = pageText;
    }

    /// <summary>
    /// Liefert den bestpassenden Text für eine Seite und Kultur.
    /// </summary>
    public PageText Get(string pageKey, string? cultureName = null)
    {
        if (!_texts.TryGetValue(pageKey, out var cultureMap))
            return new PageText();

        if (!string.IsNullOrWhiteSpace(cultureName) && cultureMap.TryGetValue(cultureName, out var exact))
            return exact;

        var neutral = TryGetNeutralCulture(cultureName);
        if (neutral is not null && cultureMap.TryGetValue(neutral, out var neutralText))
            return neutralText;

        if (cultureMap.TryGetValue(string.Empty, out var invariant))
            return invariant;

        if (cultureMap.TryGetValue("en-US", out var english))
            return english;

        return cultureMap.Values.FirstOrDefault() ?? new PageText();
    }

    /// <summary>
    /// Liefert alle Sprachen, für die mindestens ein Text hinterlegt ist.
    /// </summary>
    public IReadOnlyCollection<string> GetAvailableCultures()
    {
        return _texts.Values
            .SelectMany(map => map.Keys)
            .Where(key => !string.IsNullOrWhiteSpace(key))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(key => key, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static string? TryGetNeutralCulture(string? cultureName)
    {
        if (string.IsNullOrWhiteSpace(cultureName))
            return null;

        var index = cultureName.IndexOf('-');
        return index > 0 ? cultureName[..index] : null;
    }
}

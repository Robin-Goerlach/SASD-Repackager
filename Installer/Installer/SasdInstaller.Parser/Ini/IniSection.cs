namespace SasdInstaller.Parser.Ini;

/// <summary>
/// Einzelner INI-Abschnitt.
/// </summary>
public sealed class IniSection
{
    /// <summary>Name des Abschnitts.</summary>
    public string Name { get; init; } = string.Empty;
    /// <summary>Werte des Abschnitts.</summary>
    public Dictionary<string, string> Values { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Liest einen Stringwert oder den Default.</summary>
    public string GetString(string key, string defaultValue = "") => Values.TryGetValue(key, out var value) ? value : defaultValue;

    /// <summary>Liest einen booleschen Wert aus 1/0 oder true/false.</summary>
    public bool GetBool(string key, bool defaultValue = false)
    {
        if (!Values.TryGetValue(key, out var value))
            return defaultValue;

        return value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Liest einen Integerwert oder den Default.</summary>
    public int GetInt(string key, int defaultValue = 0)
    {
        if (!Values.TryGetValue(key, out var value))
            return defaultValue;

        return int.TryParse(value, out var result) ? result : defaultValue;
    }
}

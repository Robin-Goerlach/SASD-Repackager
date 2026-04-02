namespace SasdInstaller.UI.Wpf.Localization;

/// <summary>
/// Kleine Beschreibung einer auswählbaren Sprache.
/// </summary>
public sealed class LanguageOption
{
    /// <summary>
    /// Erstellt eine neue Sprachoption.
    /// </summary>
    public LanguageOption(string cultureName, string displayName)
    {
        CultureName = cultureName;
        DisplayName = displayName;
    }

    /// <summary>
    /// Kulturbezeichner.
    /// </summary>
    public string CultureName { get; }

    /// <summary>
    /// Anzeigename für die UI.
    /// </summary>
    public string DisplayName { get; }
}

namespace SasdInstaller.UI.Wpf.Localization;

/// <summary>
/// Liefert lokalisierte UI-Texte für den Installer.
/// </summary>
public interface ILocalizationService
{
    /// <summary>
    /// Wird ausgelöst, wenn die aktive Kultur geändert wurde.
    /// </summary>
    event EventHandler? CultureChanged;

    /// <summary>
    /// Aktive Kultur, z. B. de-DE oder en-US.
    /// </summary>
    string CurrentCultureName { get; }

    /// <summary>
    /// Unterstützte Kulturen.
    /// </summary>
    IReadOnlyList<LanguageOption> SupportedLanguages { get; }

    /// <summary>
    /// Ändert die aktive Kultur.
    /// </summary>
    void SetCulture(string cultureName);

    /// <summary>
    /// Liefert einen lokalisierten Text oder den Schlüssel selbst als Notfall-Fallback.
    /// </summary>
    string GetString(string key);
}

namespace SasdInstaller.Core.Definitions;

/// <summary>
/// Enthält Titel und Beschreibung einer Wizard-Seite.
/// </summary>
public sealed class PageText
{
    /// <summary>Titel der Seite.</summary>
    public string Title { get; init; } = string.Empty;
    /// <summary>Beschreibungstext der Seite.</summary>
    public string Body { get; init; } = string.Empty;
}

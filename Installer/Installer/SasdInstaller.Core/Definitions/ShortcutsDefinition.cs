namespace SasdInstaller.Core.Definitions;

/// <summary>
/// Voreinstellungen für spätere Verknüpfungen.
/// </summary>
public sealed class ShortcutsDefinition
{
    /// <summary>Ob ein Desktop-Shortcut angeboten werden darf.</summary>
    public bool AllowDesktopShortcut { get; init; }
    /// <summary>Ob der Desktop-Shortcut standardmäßig gewählt ist.</summary>
    public bool DefaultDesktopShortcut { get; init; }
    /// <summary>Ob ein Startmenü-Shortcut angeboten werden darf.</summary>
    public bool AllowStartMenuShortcut { get; init; }
    /// <summary>Ob der Startmenü-Shortcut standardmäßig gewählt ist.</summary>
    public bool DefaultStartMenuShortcut { get; init; }
    /// <summary>Zielordner im Startmenü.</summary>
    public string StartMenuFolder { get; init; } = string.Empty;
}

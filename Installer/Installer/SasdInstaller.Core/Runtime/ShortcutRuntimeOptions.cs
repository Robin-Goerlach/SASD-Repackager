namespace SasdInstaller.Core.Runtime;

/// <summary>
/// Laufzeitwerte für spätere Shortcut-Erzeugung.
/// </summary>
public sealed class ShortcutRuntimeOptions
{
    /// <summary>Desktop-Shortcut anlegen.</summary>
    public bool CreateDesktopShortcut { get; set; }
    /// <summary>Startmenü-Shortcut anlegen.</summary>
    public bool CreateStartMenuShortcut { get; set; }
    /// <summary>Startmenü-Zielordner.</summary>
    public string StartMenuFolder { get; set; } = string.Empty;
}

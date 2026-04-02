namespace SasdInstaller.Core.Definitions;

/// <summary>
/// Beschreibt eine auswählbare Installationskomponente.
/// </summary>
public sealed class ComponentDefinition
{
    /// <summary>
    /// Technische, stabile ID der Komponente.
    /// </summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>
    /// Anzeigename der Komponente.
    /// </summary>
    public string DisplayText { get; init; } = string.Empty;

    /// <summary>
    /// Optionale Kurzbeschreibung für die UI.
    /// </summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>
    /// Logische Gruppe, z. B. Application, Documentation oder Shortcuts.
    /// </summary>
    public string GroupName { get; init; } = "General";

    /// <summary>
    /// Geschätzter Speicherbedarf in Megabyte.
    /// </summary>
    public int SizeInMb { get; init; }

    /// <summary>
    /// Symbolischer Icon-Schlüssel für die UI.
    /// </summary>
    public string IconKey { get; init; } = "Package";

    /// <summary>
    /// Gibt an, ob die Komponente in der UI sichtbar ist.
    /// </summary>
    public bool Visible { get; init; } = true;

    /// <summary>
    /// Gibt an, ob die Komponente standardmäßig ausgewählt ist.
    /// </summary>
    public bool SelectedByDefault { get; init; }

    /// <summary>
    /// Gibt an, ob die Komponente zwingend installiert werden muss.
    /// </summary>
    public bool Required { get; init; }
}

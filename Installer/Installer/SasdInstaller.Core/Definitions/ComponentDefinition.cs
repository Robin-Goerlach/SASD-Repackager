namespace SasdInstaller.Core.Definitions;

/// <summary>
/// Beschreibt eine später auswählbare Installationskomponente.
/// </summary>
public sealed class ComponentDefinition
{
    /// <summary>Technische ID der Komponente.</summary>
    public string Id { get; init; } = string.Empty;
    /// <summary>Benutzerfreundliche Bezeichnung.</summary>
    public string DisplayText { get; init; } = string.Empty;
    /// <summary>Ob die Komponente in der UI sichtbar ist.</summary>
    public bool Visible { get; init; } = true;
    /// <summary>Ob die Komponente standardmäßig gewählt ist.</summary>
    public bool SelectedByDefault { get; init; }
    /// <summary>Ob die Komponente zwingend installiert werden muss.</summary>
    public bool Required { get; init; }
}

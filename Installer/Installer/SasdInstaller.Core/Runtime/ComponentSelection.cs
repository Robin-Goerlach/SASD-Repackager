namespace SasdInstaller.Core.Runtime;

/// <summary>
/// Laufzeitauswahl einer Komponente.
/// </summary>
public sealed class ComponentSelection
{
    /// <summary>Technische ID.</summary>
    public string Id { get; init; } = string.Empty;
    /// <summary>Ob die Komponente aktuell gewählt ist.</summary>
    public bool Selected { get; set; }
}

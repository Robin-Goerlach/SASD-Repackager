namespace SasdInstaller.Core.Definitions;

/// <summary>
/// Produktmetadaten aus der setup.ini.
/// </summary>
public sealed class ProductDefinition
{
    /// <summary>Name des Produkts.</summary>
    public string Name { get; init; } = string.Empty;
    /// <summary>Versionsnummer des Produkts.</summary>
    public string Version { get; init; } = string.Empty;
    /// <summary>Hersteller oder Herausgeber.</summary>
    public string Publisher { get; init; } = string.Empty;
    /// <summary>Kurzbeschreibung des Produkts.</summary>
    public string Description { get; init; } = string.Empty;
    /// <summary>Optionale Webadresse.</summary>
    public string? Website { get; init; }
    /// <summary>Optionale Support-E-Mail.</summary>
    public string? SupportEmail { get; init; }
}

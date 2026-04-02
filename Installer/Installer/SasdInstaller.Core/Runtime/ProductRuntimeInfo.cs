namespace SasdInstaller.Core.Runtime;

/// <summary>
/// Produktdaten zur Laufzeit.
/// </summary>
public sealed class ProductRuntimeInfo
{
    /// <summary>Produktname.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Produktversion.</summary>
    public string Version { get; set; } = string.Empty;
    /// <summary>Hersteller.</summary>
    public string Publisher { get; set; } = string.Empty;
}

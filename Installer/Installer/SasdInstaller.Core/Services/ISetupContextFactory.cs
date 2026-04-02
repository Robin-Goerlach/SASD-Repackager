using SasdInstaller.Core.Definitions;
using SasdInstaller.Core.Runtime;

namespace SasdInstaller.Core.Services;

/// <summary>
/// Erzeugt einen initialen Laufzeitkontext aus einer Definition.
/// </summary>
public interface ISetupContextFactory
{
    /// <summary>
    /// Erstellt einen neuen Kontext mit Defaultwerten.
    /// </summary>
    SetupContext CreateDefaultContext(SetupDefinition definition);
}

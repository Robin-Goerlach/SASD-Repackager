using SasdInstaller.Core.Definitions;

namespace SasdInstaller.Core.Services;

/// <summary>
/// Lädt eine Setup-Definition aus einer Datei.
/// </summary>
public interface ISetupDefinitionLoader
{
    /// <summary>
    /// Lädt die Setup-Definition asynchron.
    /// </summary>
    Task<SetupDefinition> LoadAsync(string path, CancellationToken cancellationToken = default);
}

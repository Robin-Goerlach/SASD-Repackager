using SasdInstaller.Core.Enums;

namespace SasdInstaller.Core.Runtime;

/// <summary>
/// Benutzerentscheidungen zur Installation.
/// </summary>
public sealed class InstallRuntimeOptions
{
    /// <summary>Gewählte Installationsart.</summary>
    public InstallMode Mode { get; set; }
    /// <summary>Gewählter Installationskontext.</summary>
    public InstallScope Scope { get; set; }
    /// <summary>Aktuelles Installationsverzeichnis.</summary>
    public string InstallDirectory { get; set; } = string.Empty;
}

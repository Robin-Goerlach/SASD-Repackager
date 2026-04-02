using SasdInstaller.Core.Runtime;

namespace SasdInstaller.Core.Services;

/// <summary>
/// Ersetzt Platzhalter wie {ProductName} anhand des aktuellen Kontextes.
/// </summary>
public interface IVariableResolver
{
    /// <summary>
    /// Ersetzt alle Tokens in einem String.
    /// </summary>
    string ResolveString(string input, SetupContext context);

    /// <summary>
    /// Löst ein einzelnes Token auf.
    /// </summary>
    string ResolveToken(string token, SetupContext context);
}

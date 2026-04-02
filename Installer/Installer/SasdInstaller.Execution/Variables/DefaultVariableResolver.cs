using System.Text.RegularExpressions;
using SasdInstaller.Core.Runtime;
using SasdInstaller.Core.Services;

namespace SasdInstaller.Execution.Variables;

/// <summary>
/// Ersetzt einfache Platzhalter auf Basis des aktuellen <see cref="SetupContext"/>.
/// </summary>
public sealed class DefaultVariableResolver : IVariableResolver
{
    /// <inheritdoc />
    public string ResolveString(string input, SetupContext context)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        return Regex.Replace(input, @"\{([^}]+)\}", match => ResolveToken(match.Groups[1].Value, context));
    }

    /// <inheritdoc />
    public string ResolveToken(string token, SetupContext context)
    {
        return token switch
        {
            "ProductName" => context.Product.Name,
            "ProductVersion" => context.Product.Version,
            "Publisher" => context.Product.Publisher,
            "InstallDir" => context.Install.InstallDirectory,
            "CultureName" => context.PreferredCulture,
            _ => context.Variables.TryGetValue(token, out var value) ? value : string.Empty
        };
    }
}

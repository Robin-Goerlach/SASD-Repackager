using System;
using System.Security.Principal;
using SasdInstaller.Core.Services;

namespace SasdInstaller.UI.Wpf.Services;

/// <summary>
/// Windows-nahe Umgebungsdienste für die UI.
/// </summary>
public sealed class EnvironmentService : IEnvironmentService
{
    /// <inheritdoc />
    public bool IsCurrentProcessElevated()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }

    /// <inheritdoc />
    public string GetCurrentUserName() => Environment.UserName;

    /// <inheritdoc />
    public string ExpandEnvironmentVariables(string input) => Environment.ExpandEnvironmentVariables(input);
}

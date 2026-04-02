using SasdInstaller.Execution.Variables;
using SasdInstaller.Core.Runtime;
using Xunit;

namespace SasdInstaller.Tests;

/// <summary>
/// Sehr kleiner Starttest, damit das Testprojekt korrekt referenziert ist.
/// </summary>
public sealed class BasicTests
{
    /// <summary>
    /// Prüft die einfache Variablenauflösung.
    /// </summary>
    [Fact]
    public void VariableResolver_ShouldResolveProductName()
    {
        var resolver = new DefaultVariableResolver();
        var context = new SetupContext();
        context.Product.Name = "DemoApp";

        var result = resolver.ResolveString("Hallo {ProductName}", context);
        Assert.Equal("Hallo DemoApp", result);
    }
}

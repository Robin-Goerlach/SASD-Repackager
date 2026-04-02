using SasdInstaller.Core.Definitions;
using SasdInstaller.Core.Runtime;

namespace SasdInstaller.UI.Wpf.Navigation;

/// <summary>
/// Bündelt Definition und Laufzeitkontext für alle Wizard-Seiten.
/// </summary>
public sealed class WizardState
{
    /// <summary>Geladene Setup-Definition.</summary>
    public SetupDefinition Definition { get; }
    /// <summary>Gemeinsamer Laufzeitkontext.</summary>
    public SetupContext Context { get; }

    /// <summary>
    /// Erstellt den gemeinsamen Zustand.
    /// </summary>
    public WizardState(SetupDefinition definition, SetupContext context)
    {
        Definition = definition;
        Context = context;
    }
}

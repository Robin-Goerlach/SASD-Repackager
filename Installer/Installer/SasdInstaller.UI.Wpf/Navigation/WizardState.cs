using SasdInstaller.Core.Definitions;
using SasdInstaller.Core.Runtime;
using SasdInstaller.Core.Services;

namespace SasdInstaller.UI.Wpf.Navigation;

/// <summary>
/// Gemeinsamer Laufzeitzustand für alle Wizard-Seiten.
/// </summary>
public sealed class WizardState
{
    private readonly IVariableResolver _variableResolver;

    /// <summary>
    /// Initialisiert den gemeinsamen Zustand.
    /// </summary>
    public WizardState(SetupDefinition definition, SetupContext context, IVariableResolver variableResolver)
    {
        Definition = definition;
        Context = context;
        _variableResolver = variableResolver;
    }

    /// <summary>
    /// Geladene Setup-Definition.
    /// </summary>
    public SetupDefinition Definition { get; }

    /// <summary>
    /// Änderbarer Laufzeitkontext.
    /// </summary>
    public SetupContext Context { get; }

    /// <summary>
    /// Liefert den bestpassenden, bereits variablenaufgelösten Seitentext.
    /// </summary>
    public PageText GetPageText(string pageKey)
    {
        var text = Definition.Texts.Get(pageKey, Context.PreferredCulture);
        return new PageText
        {
            Title = _variableResolver.ResolveString(text.Title, Context),
            Body = _variableResolver.ResolveString(text.Body, Context)
        };
    }
}

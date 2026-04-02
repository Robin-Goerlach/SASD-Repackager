using SasdInstaller.Core.Definitions;
using SasdInstaller.Parser.Ini;

namespace SasdInstaller.Parser.Mapping;

/// <summary>
/// Wandelt ein neutrales INI-Dokument in die fachliche Setup-Definition um.
/// </summary>
public interface ISetupDefinitionMapper
{
    /// <summary>Erzeugt die fachliche Definition.</summary>
    SetupDefinition Map(IniDocument document);
}

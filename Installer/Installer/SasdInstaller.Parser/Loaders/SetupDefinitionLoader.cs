using SasdInstaller.Core.Definitions;
using SasdInstaller.Core.Services;
using SasdInstaller.Parser.Ini;
using SasdInstaller.Parser.Mapping;

namespace SasdInstaller.Parser.Loaders;

/// <summary>
/// Standardimplementierung des Definitions-Laders.
/// </summary>
public sealed class SetupDefinitionLoader : ISetupDefinitionLoader
{
    private readonly IIniReader _iniReader;
    private readonly ISetupDefinitionMapper _mapper;

    /// <summary>
    /// Erstellt den Loader mit Reader und Mapper.
    /// </summary>
    public SetupDefinitionLoader(IIniReader iniReader, ISetupDefinitionMapper mapper)
    {
        _iniReader = iniReader;
        _mapper = mapper;
    }

    /// <inheritdoc />
    public async Task<SetupDefinition> LoadAsync(string path, CancellationToken cancellationToken = default)
    {
        var document = await _iniReader.ReadAsync(path, cancellationToken);
        return _mapper.Map(document);
    }
}

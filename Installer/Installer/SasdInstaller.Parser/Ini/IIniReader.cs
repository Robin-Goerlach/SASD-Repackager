namespace SasdInstaller.Parser.Ini;

/// <summary>
/// Liest eine einfache INI-Datei.
/// </summary>
public interface IIniReader
{
    /// <summary>
    /// Liest das Dokument asynchron.
    /// </summary>
    Task<IniDocument> ReadAsync(string path, CancellationToken cancellationToken = default);
}

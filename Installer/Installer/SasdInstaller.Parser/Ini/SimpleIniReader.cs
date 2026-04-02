using System.Text;

namespace SasdInstaller.Parser.Ini;

/// <summary>
/// Minimaler INI-Reader für die erste Projektstufe.
/// </summary>
public sealed class SimpleIniReader : IIniReader
{
    /// <inheritdoc />
    public async Task<IniDocument> ReadAsync(string path, CancellationToken cancellationToken = default)
    {
        // Der Reader kennt bewusst noch keine fachliche Logik.
        // Er liefert nur ein neutrales INI-Dokument.
        var document = new IniDocument();

        using var reader = new StreamReader(path, Encoding.UTF8);
        IniSection? currentSection = null;

        while (!reader.EndOfStream)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var rawLine = await reader.ReadLineAsync();
            if (rawLine is null)
                continue;

            var line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line))
                continue;
            if (line.StartsWith(';') || line.StartsWith('#'))
                continue;

            if (line.StartsWith('[') && line.EndsWith(']'))
            {
                var sectionName = line[1..^1].Trim();
                currentSection = new IniSection { Name = sectionName };
                document.Sections[sectionName] = currentSection;
                continue;
            }

            var separatorIndex = line.IndexOf('=');
            if (separatorIndex <= 0 || currentSection is null)
                continue;

            var key = line[..separatorIndex].Trim();
            var value = line[(separatorIndex + 1)..].Trim();
            currentSection.Values[key] = value;
        }

        return document;
    }
}

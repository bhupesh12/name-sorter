namespace NameSorter.IO;

/// <summary>Reads and parses non-empty name lines from a file.</summary>
/// <param name="path">Path to the input file.</param>
public sealed class FileNameReader(string path) : INameReader
{
    /// <summary>Returns all non-whitespace lines parsed as person names.</summary>
    /// <remarks>Empty lines are ignored; malformed names report their one-based file line number.</remarks>
    public IReadOnlyList<PersonName> Read() =>
        File.ReadLines(path)
            .Select((text, index) => (text, number: index + 1))
            .Where(line => !string.IsNullOrWhiteSpace(line.text))
            .Select(line => ParseLine(line.text, line.number))
            .ToList();

    // Add the source line to parse errors so invalid input can be located quickly.
    private static PersonName ParseLine(string text, int number)
    {
        try
        {
            return PersonName.Parse(text);
        }
        catch (FormatException ex)
        {
            throw new FormatException($"Line {number}: {ex.Message}", ex);
        }
    }
}

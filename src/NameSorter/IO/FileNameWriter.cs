namespace NameSorter.IO;

/// <summary>Writes names to a file, replacing any existing contents.</summary>
/// <param name="path">Path to the output file.</param>
public sealed class FileNameWriter(string path) : INameWriter
{
    /// <summary>Writes one formatted name per line.</summary>
    /// <param name="names">Names to write, in the order supplied.</param>
    public void Write(IEnumerable<PersonName> names) =>
        File.WriteAllLines(path, names.Select(name => name.ToString()));
}

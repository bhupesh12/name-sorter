namespace NameSorter.IO;

/// <summary>Writes names to a text stream, such as the console.</summary>
/// <param name="output">Destination stream for the formatted names.</param>
public sealed class TextNameWriter(TextWriter output) : INameWriter
{
    /// <summary>Writes one formatted name per line.</summary>
    /// <param name="names">Names to write, in the order supplied.</param>
    public void Write(IEnumerable<PersonName> names)
    {
        foreach (var name in names)
        {
            output.WriteLine(name);
        }
    }
}

namespace NameSorter.IO;

/// <summary>Receives an ordered sequence of person names.</summary>
public interface INameWriter
{
    /// <summary>Writes the supplied names in their existing order.</summary>
    /// <param name="names">Names to write.</param>
    void Write(IEnumerable<PersonName> names);
}

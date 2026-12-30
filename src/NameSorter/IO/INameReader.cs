namespace NameSorter.IO;

/// <summary>Provides person names to the sorting service.</summary>
public interface INameReader
{
    /// <summary>Reads and returns the names available from this source.</summary>
    /// <returns>The names read from the source.</returns>
    IReadOnlyList<PersonName> Read();
}

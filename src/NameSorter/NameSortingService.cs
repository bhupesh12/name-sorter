using NameSorter.IO;

namespace NameSorter;

/// <summary>Reads names, sorts them and sends the result to every writer.</summary>
/// <param name="reader">Supplies the names to sort.</param>
/// <param name="comparer">Defines the ordering of names.</param>
/// <param name="writers">Receives the fully sorted names.</param>
public sealed class NameSortingService(
    INameReader reader,
    IComparer<PersonName> comparer,
    IEnumerable<INameWriter> writers)
{
    /// <summary>Reads and sorts all names, then writes the same ordered list to each writer.</summary>
    public void Run()
    {
        // Materialize once so every writer receives the same completed ordering.
        var sorted = reader.Read().Order(comparer).ToList();

        foreach (var writer in writers)
        {
            writer.Write(sorted);
        }
    }
}

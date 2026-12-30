namespace NameSorter;

/// <summary>Orders by last name, then by each given name in turn, ignoring case.</summary>
public sealed class LastThenGivenNameComparer : IComparer<PersonName>
{
    private static readonly StringComparer Text = StringComparer.InvariantCultureIgnoreCase;

    /// <summary>Compares names by last name, then given names from first to last.</summary>
    /// <param name="x">The first name to compare.</param>
    /// <param name="y">The second name to compare.</param>
    /// <returns>A negative value, zero, or a positive value when <paramref name="x"/> sorts before, equals, or after <paramref name="y"/>.</returns>
    public int Compare(PersonName? x, PersonName? y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null) return -1;
        if (y is null) return 1;

        var result = Text.Compare(x.LastName, y.LastName);

        var sharedCount = Math.Min(x.GivenNames.Count, y.GivenNames.Count);
        for (var i = 0; result == 0 && i < sharedCount; i++)
        {
            result = Text.Compare(x.GivenNames[i], y.GivenNames[i]);
        }

        // When all shared names match, the shorter name comes first.
        return result != 0 ? result : x.GivenNames.Count.CompareTo(y.GivenNames.Count);
    }
}

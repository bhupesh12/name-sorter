namespace NameSorter;

/// <summary>A person's name: one to three given names followed by a last name.</summary>
public sealed class PersonName
{
    /// <summary>The minimum number of given names accepted by <see cref="Parse"/>.</summary>
    public const int MinGivenNames = 1;

    /// <summary>The maximum number of given names accepted by <see cref="Parse"/>.</summary>
    public const int MaxGivenNames = 3;

    private PersonName(IReadOnlyList<string> givenNames, string lastName)
    {
        GivenNames = givenNames;
        LastName = lastName;
    }

    /// <summary>Gets the given names in their original order.</summary>
    public IReadOnlyList<string> GivenNames { get; }

    /// <summary>Gets the final name token, used as the last name.</summary>
    public string LastName { get; }

    /// <summary>Parses a whitespace-separated name containing one to three given names and a last name.</summary>
    /// <param name="text">The complete name to parse.</param>
    /// <returns>The parsed name; the final token is treated as the last name.</returns>
    /// <exception cref="FormatException">The input does not contain the required number of given names and a last name.</exception>
    public static PersonName Parse(string text)
    {
        // Split on any whitespace and discard empty entries, allowing repeated spaces and tabs.
        var parts = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var givenNameCount = parts.Length - 1;

        if (givenNameCount is < MinGivenNames or > MaxGivenNames)
        {
            throw new FormatException(
                $"'{text}' must have {MinGivenNames} to {MaxGivenNames} given names and a last name.");
        }

        var givenNames = parts.Take(parts.Length - 1).ToArray();
        var lastName = parts[parts.Length - 1];

        return new PersonName(givenNames, lastName);
    }

    /// <summary>Returns the name with single spaces between its given names and last name.</summary>
    public override string ToString() => $"{string.Join(' ', GivenNames)} {LastName}";
}

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NameSorter.Tests;

[TestClass]
public class PersonNameTests
{
    [TestMethod]
    [DataRow("Janet Parsons", "Parsons", 1)]
    [DataRow("  Hunter  Uriah Mathew\tClarke ", "Clarke", 3)]
    public void Parse_splits_given_names_from_last_name(string text, string lastName, int givenCount)
    {
        var name = PersonName.Parse(text);

        Assert.AreEqual(lastName, name.LastName);
        Assert.AreEqual(givenCount, name.GivenNames.Count);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("Cher")]
    [DataRow("One Two Three Four Five")]
    public void Parse_rejects_wrong_number_of_names(string text) =>
        Assert.ThrowsExactly<FormatException>(() => PersonName.Parse(text));
}

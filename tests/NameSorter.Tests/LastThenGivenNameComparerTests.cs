using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NameSorter.Tests;

[TestClass]
public class LastThenGivenNameComparerTests
{
    [TestMethod]
    [DataRow("Zoe Adams", "Amy Brown")]           // last name wins
    [DataRow("Amy Brown", "Zoe Brown")]           // then first given name
    [DataRow("Amy Jo Brown", "Amy Kay Brown")]    // then later given names
    [DataRow("Amy Brown", "Amy Jo Brown")]        // shorter first
    [DataRow("amy adams", "Amy Brown")]           // case is ignored
    public void Compare_orders_first_before_second(string first, string second)
    {
        var comparer = new LastThenGivenNameComparer();

        Assert.IsTrue(comparer.Compare(PersonName.Parse(first), PersonName.Parse(second)) < 0);
        Assert.IsTrue(comparer.Compare(PersonName.Parse(second), PersonName.Parse(first)) > 0);
    }
}

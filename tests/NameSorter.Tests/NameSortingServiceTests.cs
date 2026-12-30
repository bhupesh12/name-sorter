using Microsoft.VisualStudio.TestTools.UnitTesting;
using NameSorter.IO;

namespace NameSorter.Tests;

[TestClass]
public sealed class NameSortingServiceTests
{
    private readonly string _folder = Directory.CreateTempSubdirectory().FullName;

    [TestCleanup]
    public void Cleanup() => Directory.Delete(_folder, recursive: true);

    [TestMethod]
    public void Run_sorts_file_prints_names_and_overwrites_output()
    {
        var input = Path.Combine(_folder, "in.txt");
        var output = Path.Combine(_folder, "out.txt");
        File.WriteAllLines(input, ["Janet Parsons", "", "Marin Alvarez"]);
        File.WriteAllText(output, "old content");
        var screen = new StringWriter();

        new NameSortingService(
            new FileNameReader(input),
            new LastThenGivenNameComparer(),
            [new TextNameWriter(screen), new FileNameWriter(output)]).Run();

        string[] expected = ["Marin Alvarez", "Janet Parsons"];
        CollectionAssert.AreEqual(expected, File.ReadAllLines(output));
        CollectionAssert.AreEqual(expected, screen.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
    }

    [TestMethod]
    public void Read_reports_the_line_number_of_an_invalid_name()
    {
        var input = Path.Combine(_folder, "in.txt");
        File.WriteAllLines(input, ["Janet Parsons", "Cher"]);

        var error = Assert.ThrowsExactly<FormatException>(() => new FileNameReader(input).Read());

        StringAssert.StartsWith(error.Message, "Line 2:");
    }
}

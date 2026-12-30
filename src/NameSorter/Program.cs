using NameSorter.IO;

namespace NameSorter
{
    /// <summary>Provides the command-line entry point for sorting names.</summary>
    public static class Program
    {
        /// <summary>Reads, sorts, and writes names from the input file specified on the command line.</summary>
        /// <param name="args">Exactly one argument: the path to the unsorted names file.</param>
        /// <returns>Zero on success; one when usage or supported input/output errors occur.</returns>
        public static int Main(string[] args)
        {
            // The sorted names are written to this file as well as to standard output.
            const string OutputFile = "sorted-names-list.txt";

            if (args.Length != 1)
            {
                Console.Error.WriteLine("Usage: name-sorter <path-to-unsorted-names-file>");
                return 1;
            }

            try
            {
                var service = new NameSortingService(
                    new FileNameReader(args[0]),
                    new LastThenGivenNameComparer(),
                    [new TextNameWriter(Console.Out), new FileNameWriter(OutputFile)]);

                service.Run();
                return 0;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
                return 1;
            }
        }
    }
}

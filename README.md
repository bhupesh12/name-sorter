# Name Sorter

[![Build status](https://ci.appveyor.com/api/projects/status/ej2yaor7990qts65/branch/master?svg=true)](https://ci.appveyor.com/project/bhupesh12/name-sorter/branch/master)

Sorts names by last name, then by given names (1 to 3). Requires the .NET 10 SDK.

## Run

    dotnet run --project src/NameSorter -- ./unsorted-names-list.txt

To get a `name-sorter` executable:

    dotnet publish src/NameSorter -c Release -o publish
    ./publish/name-sorter ./unsorted-names-list.txt

Sorted names are printed and written to `sorted-names-list.txt` in the working directory.

## Test

    dotnet test tests/NameSorter.Tests

## Project layout

- `src/NameSorter` - the console app (`IO/` holds file and screen input/output)
- `tests/NameSorter.Tests` - MSTest unit tests, one file per class tested

## Design

| Type | Responsibility |
|---|---|
| `PersonName` | Parses and validates one name |
| `LastThenGivenNameComparer` | The ordering rule |
| `INameReader` / `INameWriter` | Input and output, so new sources or targets need no change to the service |
| `NameSortingService` | Read, sort, write |
| `Program` | Wires the pieces together and reports errors |

## Assumptions

- The last word on a line is the last name.
- Sorting ignores case. A name whose given names are a prefix of another's comes first.
- Blank lines are skipped.
- An invalid line stops the run with its line number, so no name is silently dropped.

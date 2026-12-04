# Advent of Code in C#

Each year has its own .NET project under `Years/` and an NUnit test project beside it. The 2025 and 2026 projects are already set up. The year projects link the runner in `Shared/`, so the commands stay the same without copying runner code. Open `Aoc.slnx` to see all projects together. Requires the .NET 11 SDK; NuGet restores dependencies on the first build.

Run these commands from the repository root:

```sh
dotnet restore Aoc.slnx -m:1
dotnet run --project Years/Y2025 -- list
dotnet test Aoc.slnx
dotnet test Years/Y2025.Tests --filter FullyQualifiedName~Day01Tests
dotnet run --project Years/Y2025 -- run all
dotnet run --project Years/Y2025 -- run 1
dotnet run -c Release --project Years/Y2025 -- bench 1
dotnet run -c Release --project Years/Y2025 -- bench all
```

`run all` runs both parts of every implemented day in that year's project, in day order. It reports missing inputs or solver errors and exits with a failure status, while continuing to the next day. `dotnet test` runs the NUnit sample tests. Each `[TestCase]` is an independent check, so a day can have any number of samples for either part. `bench all` runs BenchmarkDotNet for both parts of every implemented day and labels each result's Method as `year-day-part` (for example, `2026-01-1`). It requires an input file for every implemented day. Use `-c Release`; a full benchmark run can take several minutes.

## Add a day

1. Add `Years/Y2025/Solutions/Day04.cs` implementing `IPuzzle`. See `Day01.cs` for an example. Puzzle classes are found automatically within their year project.
2. Put your full input in `Years/Y2025/Inputs/day04.txt`.
3. Add `Years/Y2025.Tests/Day04Tests.cs`. See `Day01Tests.cs` for an example. Put sample input and expected output in `[TestCase(input, expected)]` attributes on the relevant part's test method. Add as many attributes as needed; a sample can test just one part. For larger inputs, use a `const` raw string and refer to it from the attributes.
4. Run `dotnet test Years/Y2025.Tests --filter FullyQualifiedName~Day04Tests`, then `dotnet run --project Years/Y2025 -- run all`.

The NUnit tests contain their sample inputs and expected answers. `run` and `bench` read the matching `Inputs/dayXX.txt` file. Run commands from the repository root.

## Add a year

For 2026, add solutions and inputs under `Years/Y2026/`, tests under `Years/Y2026.Tests/`, and use the matching project in the commands above. For later years, copy `Years/Y2026/Aoc.Y2026.csproj` and `Years/Y2026.Tests/Aoc.Y2026.Tests.csproj` into new year directories, update the project reference, and add both projects to `Aoc.slnx`. Each year builds and runs independently. The linked `Shared/Program.cs` contains the common commands and BenchmarkDotNet setup.

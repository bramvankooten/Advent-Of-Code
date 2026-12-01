# Advent of Code in C#

Each year has its own .NET project under `Years/`. The 2025 and 2026 projects are already set up. All projects link the runner in `Shared/`, so the commands stay the same without copying runner code. Open `Aoc.slnx` to see all year projects together. Requires the .NET 10 SDK; NuGet restores BenchmarkDotNet on the first build.

Run these commands from the repository root:

```sh
dotnet restore Aoc.slnx -m:1
dotnet run --project Years/Y2025 -- list
dotnet run --project Years/Y2025 -- test
dotnet run --project Years/Y2025 -- run all
dotnet run --project Years/Y2025 -- run 1 sample
dotnet run -c Release --project Years/Y2025 -- bench 1
dotnet run -c Release --project Years/Y2025 -- bench all
```

`run all` runs both parts of every implemented day in that year's project, in day order. It reports missing inputs or solver errors and exits with a failure status, while continuing to the next day. `test` checks all available sample answers; pass a day number to limit it. Missing expected answers are reported as `SKIP`, and the command fails if nothing was checked or an answer differs. `bench all` runs BenchmarkDotNet for both parts of every implemented day and labels each result's Method as `year-day-part` (for example, `2026-01-1`). It requires an input file for every implemented day. Use `-c Release`; a full benchmark run can take several minutes.

## Add a day

1. Add `Years/Y2025/Solutions/Day04.cs` implementing `IPuzzle`. See `Day01.cs` for an example. Puzzle classes are found automatically within their year project.
2. Put the sample in `Years/Y2025/Inputs/day04/sample.txt` and your full input in `input.txt` beside it.
3. Add `sample.part1.txt` and `sample.part2.txt` beside the sample with expected answers. You may omit one until solved.
4. Run `dotnet run --project Years/Y2025 -- test 4`, then `dotnet run --project Years/Y2025 -- run all`.

For example, `Years/Y2025/Inputs/day01/` contains `sample.txt`, `sample.part1.txt`, `sample.part2.txt`, and `input.txt`. The runner reads only this layout. Run commands from the repository root.

## Add a year

For 2026, add solutions and inputs under `Years/Y2026/` and use `--project Years/Y2026` in the commands above. For later years, copy `Years/Y2026/Aoc.Y2026.csproj` into a new year directory, change its name, and add it to `Aoc.slnx`. Each year builds and runs independently. The linked `Shared/Program.cs` contains the common commands and BenchmarkDotNet setup.

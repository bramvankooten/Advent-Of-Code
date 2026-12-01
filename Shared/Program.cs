using System.Reflection;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;

var puzzles = Assembly.GetExecutingAssembly().GetTypes()
    .Where(type => typeof(IPuzzle).IsAssignableFrom(type) && type is { IsClass: true, IsAbstract: false })
    .Select(type => (IPuzzle)Activator.CreateInstance(type)!)
    .ToDictionary(puzzle => (puzzle.Year, puzzle.Day));

if (args.Length == 0 || args[0] is "help" or "--help")
{
    Console.WriteLine("Usage: dotnet run --project Years/Y2025 -- <list|run|test|bench> [day|all] [sample|input]");
    Console.WriteLine("  list                 Show implemented days in this year");
    Console.WriteLine("  run all [sample]     Run every implemented day (default: input)");
    Console.WriteLine("  run DAY [sample]     Run one day");
    Console.WriteLine("  test [DAY]           Check all sample answers, or one day");
    Console.WriteLine("  bench all [sample]   Benchmark every implemented day in Release mode");
    Console.WriteLine("  bench DAY [sample]   Benchmark one day in Release mode");
    return;
}

if (args[0] == "list")
{
    if (args.Length != 1) { Console.Error.WriteLine("Invalid arguments."); Environment.ExitCode = 1; return; }
    if (puzzles.Count == 0) Console.WriteLine("No implemented days yet.");
    foreach (var puzzle in puzzles.Values.OrderBy(p => p.Year).ThenBy(p => p.Day))
        Console.WriteLine($"{puzzle.Year} day {puzzle.Day:00}");
    return;
}

if (args[0] == "test")
{
    if (args.Length > 2 || (args.Length == 2 && !int.TryParse(args[1], out _)))
    { Console.Error.WriteLine("Invalid day."); Environment.ExitCode = 1; return; }
    var selected = puzzles.Values.Where(p => args.Length == 1 || p.Day == int.Parse(args[1])).ToArray();
    if (selected.Length == 0) { Console.Error.WriteLine("No matching puzzles."); Environment.ExitCode = 1; return; }
    var failed = 0;
    var checkedParts = 0;
    foreach (var puzzle in selected.OrderBy(p => p.Year).ThenBy(p => p.Day))
    {
        var path = InputPath(puzzle.Year, puzzle.Day, true);
        if (!File.Exists(path)) { Console.WriteLine($"SKIP {puzzle.Year} day {puzzle.Day:00}: no sample input"); continue; }
        var input = File.ReadAllText(path);
        foreach (var (part, solve) in new (int, Func<string, string>)[] { (1, puzzle.Part1), (2, puzzle.Part2) })
        {
            var expectedPath = Path.ChangeExtension(path, $"part{part}.txt");
            if (!File.Exists(expectedPath)) { Console.WriteLine($"SKIP {puzzle.Year} day {puzzle.Day:00} part {part}: no expected answer"); continue; }
            checkedParts++;
            try
            {
                var actual = solve(input).Trim();
                var expected = File.ReadAllText(expectedPath).Trim();
                if (actual == expected) Console.WriteLine($"PASS {puzzle.Year} day {puzzle.Day:00} part {part}");
                else { Console.WriteLine($"FAIL {puzzle.Year} day {puzzle.Day:00} part {part}: expected {expected}, got {actual}"); failed++; }
            }
            catch (Exception exception) { Console.WriteLine($"FAIL {puzzle.Year} day {puzzle.Day:00} part {part}: {exception.Message}"); failed++; }
        }
    }
    Console.WriteLine($"{checkedParts - failed}/{checkedParts} checks passed");
    if (failed > 0 || checkedParts == 0) Environment.ExitCode = 1;
    return;
}

if (args[0] is not ("run" or "bench") || args.Length is < 2 or > 3 ||
    (args.Length == 3 && args[2] is not ("sample" or "input")))
{
    Console.Error.WriteLine("Invalid arguments. Run with --help for usage.");
    Environment.ExitCode = 1;
    return;
}
var sample = args.Length == 3 && args[2] == "sample";
if (args[0] == "run" && args[1] == "all")
{
    if (puzzles.Count == 0) { Console.Error.WriteLine("No implemented days."); Environment.ExitCode = 1; return; }
    foreach (var puzzle in puzzles.Values.OrderBy(p => p.Year).ThenBy(p => p.Day))
        RunPuzzle(puzzle, sample);
    return;
}
if (args[0] == "bench" && args[1] == "all")
{
    RunBenchmarks(puzzles.Values.OrderBy(p => p.Day).ToArray(), sample);
    return;
}
if (!int.TryParse(args[1], out var day) || !puzzles.Values.Any(p => p.Day == day))
{
    Console.Error.WriteLine($"No solution for day {args[1]}."); Environment.ExitCode = 1; return;
}
var selectedPuzzle = puzzles.Values.Single(p => p.Day == day);
if (args[0] == "run")
{
    RunPuzzle(selectedPuzzle, sample);
}
else
{
    RunBenchmarks([selectedPuzzle], sample);
}

static void RunBenchmarks(IPuzzle[] selected, bool sample)
{
    if (selected.Length == 0) { Console.Error.WriteLine("No implemented days."); Environment.ExitCode = 1; return; }
    foreach (var puzzle in selected)
    {
        var path = InputPath(puzzle.Year, puzzle.Day, sample);
        if (File.Exists(path)) continue;
        Console.Error.WriteLine($"Input not found: {path}");
        Environment.ExitCode = 1;
        return;
    }
    Environment.SetEnvironmentVariable("AOC_YEAR", selected[0].Year.ToString());
    Environment.SetEnvironmentVariable("AOC_DAYS", string.Join(',', selected.Select(p => p.Day)));
    Environment.SetEnvironmentVariable("AOC_ROOT", Directory.GetCurrentDirectory());
    Environment.SetEnvironmentVariable("AOC_SAMPLE", sample ? "1" : "0");
    var config = ManualConfig.Create(DefaultConfig.Instance)
        .AddColumn(new PuzzleMethodColumn())
        .HideColumns(TargetMethodColumn.Method)
        .HideColumns(nameof(PuzzleBenchmarks.Day));
    var summary = BenchmarkRunner.Run<PuzzleBenchmarks>(config);
    RemoveMarkdownRowEmphasis(Path.Combine(summary.ResultsDirectoryPath, $"{nameof(PuzzleBenchmarks)}-report-github.md"));
    if (summary.Reports.Count() != selected.Length * 2 || summary.Reports.Any(report => report.ResultStatistics is null))
        Environment.ExitCode = 1;
}

static void RemoveMarkdownRowEmphasis(string reportPath)
{
    if (!File.Exists(reportPath)) return;
    var lines = File.ReadAllLines(reportPath);
    for (var index = 0; index < lines.Length; index++)
        if (lines[index].StartsWith('|')) lines[index] = lines[index].Replace("**", "");
    File.WriteAllLines(reportPath, lines);
}

static void RunPuzzle(IPuzzle puzzle, bool sample)
{
    var path = InputPath(puzzle.Year, puzzle.Day, sample);
    if (!File.Exists(path))
    {
        Console.Error.WriteLine($"{puzzle.Year} day {puzzle.Day:00}: input not found: {path}");
        Environment.ExitCode = 1;
        return;
    }
    try
    {
        var input = File.ReadAllText(path);
        Console.WriteLine($"{puzzle.Year} day {puzzle.Day:00}");
        Console.WriteLine($"  Part 1: {puzzle.Part1(input)}");
        Console.WriteLine($"  Part 2: {puzzle.Part2(input)}");
    }
    catch (Exception exception)
    {
        Console.Error.WriteLine($"{puzzle.Year} day {puzzle.Day:00}: {exception.Message}");
        Environment.ExitCode = 1;
    }
}

static string InputPath(int year, int day, bool sample)
{
    return Path.Combine("Years", $"Y{year}", "Inputs", $"day{day:00}", sample ? "sample.txt" : "input.txt");
}

public interface IPuzzle
{
    int Year { get; }
    int Day { get; }
    string Part1(string input);
    string Part2(string input);
}

[MemoryDiagnoser]
public class PuzzleBenchmarks
{
    private IPuzzle _puzzle = null!;
    private string _input = null!;

    [ParamsSource(nameof(Days))]
    public int Day { get; set; }

    public IEnumerable<int> Days => Environment.GetEnvironmentVariable("AOC_DAYS")!
        .Split(',').Select(int.Parse);

    [GlobalSetup]
    public void Setup()
    {
        var year = int.Parse(Environment.GetEnvironmentVariable("AOC_YEAR")!);
        _puzzle = Assembly.GetExecutingAssembly().GetTypes()
            .Where(type => typeof(IPuzzle).IsAssignableFrom(type) && type is { IsClass: true, IsAbstract: false })
            .Select(type => (IPuzzle)Activator.CreateInstance(type)!)
            .Single(puzzle => puzzle.Year == year && puzzle.Day == Day);
        var root = Environment.GetEnvironmentVariable("AOC_ROOT")!;
        var file = Environment.GetEnvironmentVariable("AOC_SAMPLE") == "1" ? "sample.txt" : "input.txt";
        _input = File.ReadAllText(Path.Combine(root, "Years", $"Y{year}", "Inputs", $"day{Day:00}", file));
    }

    [Benchmark] public string Part1() => _puzzle.Part1(_input);
    [Benchmark] public string Part2() => _puzzle.Part2(_input);
}

public sealed class PuzzleMethodColumn : IColumn
{
    public string Id => nameof(PuzzleMethodColumn);
    public string ColumnName => "Method";
    public string Legend => "Year, day, and part";
    public bool AlwaysShow => true;
    public ColumnCategory Category => ColumnCategory.Job;
    public int PriorityInCategory => 0;
    public bool IsNumeric => false;
    public UnitType UnitType => UnitType.Dimensionless;

    public bool IsDefault(Summary summary, BenchmarkCase benchmarkCase) => false;
    public bool IsAvailable(Summary summary) => true;
    public string GetValue(Summary summary, BenchmarkCase benchmarkCase)
    {
        var year = int.Parse(Environment.GetEnvironmentVariable("AOC_YEAR")!);
        var day = (int)benchmarkCase.Parameters[nameof(PuzzleBenchmarks.Day)]!;
        var part = benchmarkCase.Descriptor.WorkloadMethod.Name switch
        {
            nameof(PuzzleBenchmarks.Part1) => 1,
            nameof(PuzzleBenchmarks.Part2) => 2,
            _ => throw new InvalidOperationException("Unknown puzzle part")
        };
        return $"{year}-{day:00}-{part}";
    }
    public string GetValue(Summary summary, BenchmarkCase benchmarkCase, SummaryStyle style) => GetValue(summary, benchmarkCase);
}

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
    Console.WriteLine("Usage: dotnet run --project Years/Y2025 -- <list|run|bench> [day|all]");
    Console.WriteLine("  list                 Show implemented days in this year");
    Console.WriteLine("  run all              Run every implemented day");
    Console.WriteLine("  run DAY              Run one day");
    Console.WriteLine("  bench all            Benchmark every implemented day in Release mode");
    Console.WriteLine("  bench DAY            Benchmark one day in Release mode");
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

if (args[0] is not ("run" or "bench") || args.Length != 2)
{
    Console.Error.WriteLine("Invalid arguments. Run with --help for usage.");
    Environment.ExitCode = 1;
    return;
}
if (args[0] == "run" && args[1] == "all")
{
    if (puzzles.Count == 0) { Console.Error.WriteLine("No implemented days."); Environment.ExitCode = 1; return; }
    foreach (var puzzle in puzzles.Values.OrderBy(p => p.Year).ThenBy(p => p.Day))
        RunPuzzle(puzzle);
    return;
}
if (args[0] == "bench" && args[1] == "all")
{
    RunBenchmarks(puzzles.Values.OrderBy(p => p.Day).ToArray());
    return;
}
if (!int.TryParse(args[1], out var day) || !puzzles.Values.Any(p => p.Day == day))
{
    Console.Error.WriteLine($"No solution for day {args[1]}."); Environment.ExitCode = 1; return;
}
var selectedPuzzle = puzzles.Values.Single(p => p.Day == day);
if (args[0] == "run")
{
    RunPuzzle(selectedPuzzle);
}
else
{
    RunBenchmarks([selectedPuzzle]);
}

static void RunBenchmarks(IPuzzle[] selected)
{
    if (selected.Length == 0) { Console.Error.WriteLine("No implemented days."); Environment.ExitCode = 1; return; }
    foreach (var puzzle in selected)
    {
        var path = InputPath(puzzle.Year, puzzle.Day);
        if (File.Exists(path)) continue;
        Console.Error.WriteLine($"Input not found: {path}");
        Environment.ExitCode = 1;
        return;
    }
    Environment.SetEnvironmentVariable("AOC_YEAR", selected[0].Year.ToString());
    Environment.SetEnvironmentVariable("AOC_DAYS", string.Join(',', selected.Select(p => p.Day)));
    Environment.SetEnvironmentVariable("AOC_ROOT", Directory.GetCurrentDirectory());
    var config = ManualConfig.Create(DefaultConfig.Instance)
        .AddColumn(new PuzzleMethodColumn(),
            new AdaptiveTimeColumn(StatisticColumn.Mean),
            new AdaptiveTimeColumn(StatisticColumn.Error),
            new AdaptiveTimeColumn(StatisticColumn.StdDev),
            new AdaptiveTimeColumn(StatisticColumn.Median))
        .HideColumns(TargetMethodColumn.Method)
        .HideColumns(StatisticColumn.Mean, StatisticColumn.Error, StatisticColumn.StdDev, StatisticColumn.Median)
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

static void RunPuzzle(IPuzzle puzzle)
{
    var path = InputPath(puzzle.Year, puzzle.Day);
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

static string InputPath(int year, int day)
{
    return Path.Combine("Years", $"Y{year}", "Inputs", $"day{day:00}.txt");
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
        _input = File.ReadAllText(Path.Combine(root, "Years", $"Y{year}", "Inputs", $"day{Day:00}.txt"));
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

public sealed class AdaptiveTimeColumn(IColumn statistic) : IColumn
{
    public string Id => $"{nameof(AdaptiveTimeColumn)}.{statistic.ColumnName}";
    public string ColumnName => statistic.ColumnName;
    public string Legend => statistic.Legend;
    public bool AlwaysShow => statistic.AlwaysShow;
    public ColumnCategory Category => statistic.Category;
    public int PriorityInCategory => statistic.PriorityInCategory;
    public bool IsNumeric => statistic.IsNumeric;
    public UnitType UnitType => UnitType.Dimensionless;

    public bool IsDefault(Summary summary, BenchmarkCase benchmarkCase) => statistic.IsDefault(summary, benchmarkCase);
    public bool IsAvailable(Summary summary) => statistic.IsAvailable(summary);
    public string GetValue(Summary summary, BenchmarkCase benchmarkCase) => statistic.GetValue(summary, benchmarkCase);
    public string GetValue(Summary summary, BenchmarkCase benchmarkCase, SummaryStyle style) =>
        statistic.GetValue(summary, benchmarkCase, SummaryStyle.Default.WithCultureInfo(style.CultureInfo));
}

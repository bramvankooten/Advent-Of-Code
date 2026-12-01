namespace Aoc.Solution.Y2026;

public sealed class Day01 : IPuzzle
{
    public int Year => 2026;

    public int Day => 1;

    public string Part1(string input)
    {
        var parsed = Parse(input)
            .GroupBy(n => n)
            .Select(group =>
            (
                group.Key,
                Count: group.Count()
            ))
            .OrderByDescending(n => n.Count)
            .Take(3)
            .Aggregate(1, (result, value) => result * value.Key);
        return $"{parsed}";
    }

    public string Part2(string input)
    {
        var parsed = Parse(input)
            .GroupBy(n => n)
            .Select(group =>
            (
                group.Key,
                Count: group.Count()
            ))
            .OrderBy(n => n.Count)
            .Take(3)
            .Aggregate(1, (result, value) => result * value.Key);
        return $"{parsed}";
    }

    private static IEnumerable<int> Parse(string input)
    {
        return input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(n => Int32.Parse(n));
    }
}
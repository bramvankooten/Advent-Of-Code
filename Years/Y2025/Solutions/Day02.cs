namespace Aoc.Solutions.Y2025;

public sealed class Day02 : IPuzzle
{
    public int Year => 2025;
    public int Day => 2;

    public string Part1(string input) => SumInvalidIds(input, onlyTwoCopies: true).ToString();
    public string Part2(string input) => SumInvalidIds(input, onlyTwoCopies: false).ToString();

    private static long SumInvalidIds(string input, bool onlyTwoCopies)
    {
        var ranges = input.Trim().Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(part => part.Split('-'))
            .Select(bounds => (Start: long.Parse(bounds[0]), End: long.Parse(bounds[1])))
            .ToArray();
        var maximum = ranges.Max(range => range.End);
        var maxDigits = maximum.ToString().Length;
        var invalidIds = new HashSet<long>();

        for (var width = 1; width <= maxDigits / 2; width++)
        {
            var placeValue = PowerOfTen(width);
            for (var seed = placeValue / 10; seed < placeValue; seed++)
            {
                var value = seed;
                for (var copies = 2; copies <= maxDigits / width; copies++)
                {
                    value = checked(value * placeValue + seed);
                    if (value > maximum) break;
                    if (!onlyTwoCopies || copies == 2) invalidIds.Add(value);
                }
            }
        }

        long total = 0;
        foreach (var id in invalidIds)
            foreach (var (start, end) in ranges)
                if (id >= start && id <= end) total += id;
        return total;
    }

    private static long PowerOfTen(int exponent)
    {
        long result = 1;
        for (var i = 0; i < exponent; i++) result *= 10;
        return result;
    }
}

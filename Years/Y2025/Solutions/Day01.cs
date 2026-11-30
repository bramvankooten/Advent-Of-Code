namespace Aoc.Solutions.Y2025;

public sealed class Day01 : IPuzzle
{
    public int Year => 2025;
    public int Day => 1;

    public string Part1(string input)
    {
        var position = 50;
        var zeros = 0;
        foreach (var (direction, distance) in Parse(input))
        {
            position = (position + direction * distance % 100 + 100) % 100;
            if (position == 0) zeros++;
        }
        return zeros.ToString();
    }

    public string Part2(string input)
    {
        var position = 50;
        var zeros = 0;
        foreach (var (direction, distance) in Parse(input))
            for (var step = 0; step < distance; step++)
            {
                position = (position + direction + 100) % 100;
                if (position == 0) zeros++;
            }
        return zeros.ToString();
    }

    private static IEnumerable<(int Direction, int Distance)> Parse(string input)
    {
        foreach (var line in input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            yield return (line[0] == 'R' ? 1 : -1, int.Parse(line[1..]));
    }
}

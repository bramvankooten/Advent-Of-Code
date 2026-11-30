namespace Aoc.Solutions.Y2025;

public sealed class Day03 : IPuzzle
{
    public int Year => 2025;
    public int Day => 3;

    public string Part1(string input) => SumJoltages(input, 2).ToString();
    public string Part2(string input) => SumJoltages(input, 12).ToString();

    private static long SumJoltages(string input, int digitsToKeep)
    {
        long total = 0;
        foreach (var bank in input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (bank.Length < digitsToKeep) throw new FormatException("Battery bank is too short.");
            long joltage = 0;
            var next = 0;
            for (var remaining = digitsToKeep; remaining > 0; remaining--)
            {
                var best = next;
                var lastCandidate = bank.Length - remaining;
                for (var index = next + 1; index <= lastCandidate; index++)
                    if (bank[index] > bank[best]) best = index;
                joltage = checked(joltage * 10 + (bank[best] - '0'));
                next = best + 1;
            }
            total = checked(total + joltage);
        }
        return total;
    }
}

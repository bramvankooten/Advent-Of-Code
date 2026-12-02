namespace Aoc.Solution.Y2026;

public sealed class Day02 : IPuzzle
{
    public int Year => 2026;

    public int Day => 2;

    private Dictionary<char, int> Order = new Dictionary<char, int>()
    {
        { 'o', 1 },
        { 'y', 2 },
        { 'g', 3 },
        { 'b', 4 },
        { 'v', 5 },
        { 'r', 6 },
    };

    public string Part1(string input)
    {
        var instructions = input.ToCharArray().ToList();
        var total = Order[instructions.First()];
        for (int i = 1; i < instructions.Count(); i++)
        {
            var step = (6 - Order[instructions.ElementAt(i-1)] + Order[instructions.ElementAt(i)]) % 6;
            total += step == 0 ? 6 : step;
        }
        return total.ToString();
    }

    public string Part2(string input)
    {
        var instructions = input.ToCharArray().OrderByDescending(c => Order[c]).ToList();
        var total = Order[instructions.First()];
        for (int i = 1; i < instructions.Count(); i++)
        {
            var step = (6 - Order[instructions.ElementAt(i-1)] + Order[instructions.ElementAt(i)]) % 6;
            total += step == 0 ? 6 : step;
        }
        return total.ToString();
    }
}

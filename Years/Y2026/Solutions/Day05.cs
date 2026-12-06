namespace Aoc.Solution.Y2026;

public sealed class Day05 : IPuzzle
{
    public int Year => 2026;

    public int Day => 5;

    public string Part1(string input)
    {
        var parsed = Parse(input);
        var combinations = GetPermutations(parsed.ToList(), 3);

        HashSet<int> results = [];

        foreach (var combination in combinations)
        {
            var total = 0;
            foreach (var step in combination)
            {
                total = PushButton(step, total);
            }
            results.Add(total);
        }

        return results.Sum().ToString();
    }

    private static int PushButton(string button, int number)
    {
        if (button == "[oct]")
        {
            return Octal(number);
        }
        else if (button == "[bksp]")
        {
            return Backspace(number);
        }
        else if (button.Contains('-'))
        {
            return Replace(number, (int)char.GetNumericValue(button[1]), (int)char.GetNumericValue(button[4]));
        }
        else if (button.Contains('*'))
        {
            return Multiply(number, (int)char.GetNumericValue(button[2]));
        }
        else if (button.Contains('/'))
        {
            return Divide(number, (int)char.GetNumericValue(button[2]));
        }
        else
        {
            return Append(number, (int)char.GetNumericValue(button[1]));
        }
    }

    public string Part2(string input)
    {
        var buttons = Parse(input);

        Dictionary<int, Dictionary<string, int>> values = new Dictionary<int, Dictionary<string, int>>();

        Stack<int> check = new([0]);

        while (check.Count > 0)
        {
            var number = check.Pop();
            var results = new Dictionary<string, int>();
            foreach (var button in buttons)
            {
                var result = PushButton(button, number);
                results.Add(button, result < 10000 ? result : number);
            }
            values.TryAdd(number, results);
            foreach (var r in results.Values.Distinct().Where(v => !values.ContainsKey(v)))
            {
                check.Push(r);
            }
        }

        return values.Keys.Sum().ToString();
    }

    private static int Append(int num, int displayValue)
    {
        return num * 10 + displayValue;

    }

    private static int Multiply(int num, int displayValue)
    {
        return num * displayValue;
    }

    private static int Divide(int num, int displayValue)
    {
        return num / displayValue;
    }

    private static int Replace(int num, int oldValue, int newValue)
    {
        return int.Parse(num.ToString().Replace(oldValue.ToString(), newValue.ToString()));
    }

    private static int Octal(int num)
    {
        return int.Parse(Convert.ToString(num, 8));
    }

    private static int Backspace(int num)
    {
        return num / 10;
    }

    private static IEnumerable<string> Parse(string input)
    {
        return input.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    public static IEnumerable<string[]> GetPermutations(IEnumerable<string> input, int maxLength)
    {
        var items = input.ToArray();

        for (int length = 1; length <= maxLength; length++)
        {
            foreach (var permutation in Generate(length))
            {
                yield return permutation;
            }
        }

        IEnumerable<string[]> Generate(int length)
        {
            if (length == 0)
            {
                yield return Array.Empty<string>();
                yield break;
            }

            foreach (var item in items)
            {
                foreach (var remainder in Generate(length - 1))
                {
                    yield return new[] { item }.Concat(remainder).ToArray();
                }
            }
        }
    }
}
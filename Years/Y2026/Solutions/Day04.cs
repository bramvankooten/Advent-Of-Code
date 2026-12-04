using System.Diagnostics.CodeAnalysis;
using Aoc.Helpers;

namespace Aoc.Solution.Y2026;

public sealed class Day04 : IPuzzle
{
    public int Year => 2026;

    public int Day => 4;

    public string Part1(string input)
    {
        var barcodes = Input.StringList(input);

        var total = 0;

        codeLoop: foreach (var code in barcodes)
        {
            outerloop: for (var i = 1; i <= code.Length; i++)
            {
                var sections = SplitByLength(code, i);
                foreach (var s in sections)
                {
                    if (!sections.All(x => SectionEqual(x, s)))
                    {
                        continue outerloop;
                    }
                }
                total += i;
                continue codeLoop;
            }
        }

        return total.ToString();
    }

    public string Part2(string input)
    {
        var barcode = string.Join("", Input.StringList(input));

        outerloop: for (var i = 1; i <= barcode.Length; i++)
        {
            var sections = SplitByLength(barcode, i);
            foreach (var s in sections)
            {
                if (!sections.All(x => SectionEqual(x, s)))
                {
                    continue outerloop;
                }
            }
            return i.ToString();
        }
        return barcode.Length.ToString();
    }

    private static IEnumerable<string> SplitByLength(string str, int maxLength) {
        for (int index = 0; index < str.Length; index += maxLength) 
        {
            yield return str.Substring(index, Math.Min(maxLength, str.Length - index));
        }
    }

    private static bool SectionEqual(string x, string y)
    {
        for (var i = 0; i < Math.Min(x.Length, y.Length); i++)
            {
                if (!(x[i] == '?' || y[i] == '?' || x[i] == y[i]))
                {
                    return false;
                }
            }
            return true;
    }
}
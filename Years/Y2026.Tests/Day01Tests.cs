using Aoc.Solution.Y2026;
using NUnit.Framework;

namespace Aoc.Tests.Y2026;

public sealed class Day01Tests
{
    private const string Sample = """
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
        """;

    [TestCase(Sample, "186276")]
    public void Part1(string input, string expected) =>
        Assert.That(new Day01().Part1(input), Is.EqualTo(expected));

    [TestCase(Sample, "193050")]
    public void Part2(string input, string expected) =>
        Assert.That(new Day01().Part2(input), Is.EqualTo(expected));
}

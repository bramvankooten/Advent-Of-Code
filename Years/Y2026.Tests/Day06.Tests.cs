using Aoc.Solution.Y2026;
using NUnit.Framework;

namespace Aoc.Tests.Y2026;

public sealed class Day06Tests
{
    private const string Sample = """
        7-8
        6-9,8
        1-4,6
        5-7,6,2
        9-2,4
        3-1
        8-3
        """;

    [TestCase(Sample, "6")]
    public void Part1(string input, string expected) =>
        Assert.That(new Day06().Part1(input), Is.EqualTo(expected));

    [TestCase(Sample, "12,22")]
    public void Part2(string input, string expected) =>
        Assert.That(new Day06().Part2(input), Is.EqualTo(expected));
}
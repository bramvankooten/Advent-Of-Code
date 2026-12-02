using Aoc.Solutions.Y2025;
using NUnit.Framework;

namespace Aoc.Tests.Y2025;

public sealed class Day01Tests
{
    private const string Sample = """
        L68
        L30
        R48
        L5
        R60
        L55
        L1
        L99
        R14
        L82
        """;

    [TestCase(Sample, "3")]
    [TestCase("R50", "1")]
    public void Part1(string input, string expected) =>
        Assert.That(new Day01().Part1(input), Is.EqualTo(expected));

    [TestCase(Sample, "6")]
    [TestCase("R150", "2")]
    public void Part2(string input, string expected) =>
        Assert.That(new Day01().Part2(input), Is.EqualTo(expected));
}

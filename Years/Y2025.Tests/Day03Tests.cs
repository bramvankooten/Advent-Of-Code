using Aoc.Solutions.Y2025;
using NUnit.Framework;

namespace Aoc.Tests.Y2025;

public sealed class Day03Tests
{
    private const string Sample = """
        987654321111111
        811111111111119
        234234234234278
        818181911112111
        """;

    [TestCase(Sample, "357")]
    public void Part1(string input, string expected) =>
        Assert.That(new Day03().Part1(input), Is.EqualTo(expected));

    [TestCase(Sample, "3121910778619")]
    public void Part2(string input, string expected) =>
        Assert.That(new Day03().Part2(input), Is.EqualTo(expected));
}

using Aoc.Solution.Y2026;
using NUnit.Framework;

namespace Aoc.Tests.Y2026;

public sealed class Day05Tests
{
    [TestCase("[9] [*9] [/2] [1->9] [oct] [bksp]", "4268")]
    public void Part1(string input, string expected) =>
        Assert.That(new Day05().Part1(input), Is.EqualTo(expected));

    [TestCase("[9] [*9] [/2] [1->9] [oct] [bksp]", "35332647")]
    public void Part2(string input, string expected) =>
        Assert.That(new Day05().Part2(input), Is.EqualTo(expected));
}
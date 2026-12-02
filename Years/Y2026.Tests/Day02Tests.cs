using Aoc.Solution.Y2026;
using NUnit.Framework;

namespace Aoc.Tests.Y2026;

public sealed class Day02Tests
{
    [TestCase("obbvb", "16")]
    [TestCase("roygbv", "11")]
    [TestCase("vbgyor", "30")]
    [TestCase("vvvvvv", "35")]
    public void Part1(string input, string expected)
        => Assert.That(new Day02().Part1(input), Is.EqualTo(expected));

    [TestCase("rybryb", "32")]
    [TestCase("vrvbvg", "33")]
    [TestCase("groovyyoyo", "55")]
    [TestCase("roygbvroygbvroygbv", "103")]
    public void Part2(string input, string expected)
        => Assert.That(new Day02().Part2(input), Is.EqualTo(expected));
}
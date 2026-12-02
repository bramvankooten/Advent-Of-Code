using Aoc.Solutions.Y2025;
using NUnit.Framework;

namespace Aoc.Tests.Y2025;

public sealed class Day02Tests
{
    private const string Sample = "11-22,95-115,998-1012,1188511880-1188511890,222220-222224,1698522-1698528,446443-446449,38593856-38593862,565653-565659,824824821-824824827,2121212118-2121212124";

    [TestCase(Sample, "1227775554")]
    public void Part1(string input, string expected) =>
        Assert.That(new Day02().Part1(input), Is.EqualTo(expected));

    [TestCase(Sample, "4174379265")]
    public void Part2(string input, string expected) =>
        Assert.That(new Day02().Part2(input), Is.EqualTo(expected));
}

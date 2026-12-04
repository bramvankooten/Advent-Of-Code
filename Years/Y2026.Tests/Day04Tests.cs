using Aoc.Solution.Y2026;
using NUnit.Framework;

namespace Aoc.Tests.Y2026;

public sealed class Day04Tests
{
    private const string Sample = """
        rgbrgbrgbr
        ?rv
        o??v???y
        ??bg?v??
        ??b?????
        ???
        """;

    private const string Sample2 = """
        ???g?
        ??????y
        ?r??
        ??y?
        og?y??
        b?rr
        ?????r?
        """;

    [TestCase(Sample, "16")]
    [TestCase(Sample2, "13")]
    public void Part1(string input, string expected) =>
        Assert.That(new Day04().Part1(input), Is.EqualTo(expected));

    private const string Part2Sample = """
        rro??
        ?g
        ?g???
        ??r?????
        ??g?
        ??
        yy?v?o
        ???v
        b?g??
        ?y??v?or
        ????r?o
        ??
        ?????
        ?r??v?r
        """;

    [TestCase(Part2Sample, "16")]
    public void Part2(string input, string expected) =>
        Assert.That(new Day04().Part2(input), Is.EqualTo(expected));
}
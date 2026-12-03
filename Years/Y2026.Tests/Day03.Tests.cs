using Aoc.Solution.Y2026;
using NUnit.Framework;

namespace Aoc.Tests.Y2026;

public sealed class Day03Tests
{
    [TestCase("""
        #...#
        .....
        .....
        .....
        #...#
        """, "1")]
    [TestCase("""
        .#..#
        .....
        .....
        .#..#
        .....
        """, "1")]
    [TestCase("""
        .....
        .....
        .##..
        .##..
        .....
        """, "1")]
    [TestCase("""
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """, "1")]
    [TestCase("""
        #..#
        .##.
        .##.
        #..#
        """, "2")]
    [TestCase("""
        #...#
        .....
        ..#.#
        .....
        #.#.#
        """, "2")]
    [TestCase("""
        #...#..
        .......
        ..#...#
        .......
        #...#..
        .......
        ..#...#
        """, "2")]
    [TestCase("""
        .##..
        .##.#
        .....
        #.##.
        ..##.
        """, "2")]
    [TestCase("""
        #.#.#
        .....
        #.#.#
        .....
        #.#.#
        """, "5")]
    [TestCase("""
        #####
        #####
        #####
        #####
        #####
        """, "30")]
    public void Part1(string input, string expected)
        => Assert.That(new Day03().Part1(input), Is.EqualTo(expected));

    [TestCase("""
        #...#
        .....
        .....
        .....
        #...#
        """, "1")]
    [TestCase("""
        .#...
        ....#
        .....
        #....
        ...#.
        """, "1")]
    [TestCase("""
        ..#..
        .....
        #...#
        .....
        ..#..
        """, "1")]
    [TestCase("""
        ....#..
        .......
        #......
        .......
        ......#
        .......
        ..#....
        """, "1")]
    [TestCase("""
        #..#..#
        .......
        .......
        #..#..#
        .......
        .......
        #..#..#
        """, "6")]
    [TestCase("""
        ..#....
        ....#..
        .#....#
        ...#...
        #....#.
        ..#....
        ....#..
        """, "6")]
    [TestCase("""
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """, "5")]
    [TestCase("""
        #######
        #######
        #######
        #######
        #######
        #######
        #######
        """, "196")]
    public void Part2(string input, string expected)
        => Assert.That(new Day03().Part2(input), Is.EqualTo(expected));
}
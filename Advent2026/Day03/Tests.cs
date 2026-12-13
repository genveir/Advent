using FluentAssertions;
using NUnit.Framework;

namespace Advent2026.Day03;

class Tests
{
    [TestCase(example, 1)]
    [TestCase(example2, 1)]
    [TestCase(example3, 1)]
    [TestCase(example4, 1)]
    [TestCase(example5, 2)]
    [TestCase(example6, 2)]
    [TestCase(example7, 2)]
    [TestCase(example8, 2)]
    [TestCase(example9, 5)]
    [TestCase(example10, 30)]
    public void Test1(string input, object output)
    {
        var sol = new Solution(input);

        sol.GetResult1().Should().Be(output);
    }

    [TestCase(example, 1)]
    [TestCase(example2_1, 1)]
    [TestCase(example2_2, 1)]
    [TestCase(example2_3, 1)]
    [TestCase(example2_4, 6)]
    [TestCase(example2_5, 6)]
    [TestCase(example2_6, 5)]
    [TestCase(example2_7, 196)]
    public void Test2(string input, object output)
    {
        var sol = new Solution(input);

        sol.GetResult2().Should().Be(output);
    }

    public const string example = @"#...#
.....
.....
.....
#...#";
    public const string example2 = @".#..#
.....
.....
.#..#
.....";

    public const string example3 = @".....
.....
.##..
.##..
.....";

    public const string example4 = @"#.###
.##.#
##.##
.#.#.
.##.#";

    public const string example5 = @"#..#
.##.
.##.
#..#";

    public const string example6 = @"#...#
.....
..#.#
.....
#.#.#";

    public const string example7 = @"#...#..
.......
..#...#
.......
#...#..
.......
..#...#";

    public const string example8 = @".##..
.##.#
.....
#.##.
..##.";

    public const string example9 = @"#.#.#
.....
#.#.#
.....
#.#.#";

    public const string example10 = @"#####
#####
#####
#####
#####";

    public const string example2_1 = @".#...
....#
.....
#....
...#.";

    public const string example2_2 = @"..#..
.....
#...#
.....
..#..";

    public const string example2_3 = @"....#..
.......
#......
.......
......#
.......
..#....";

    public const string example2_4 = @"#..#..#
.......
.......
#..#..#
.......
.......
#..#..#";

    public const string example2_5 = @"..#....
....#..
.#....#
...#...
#....#.
..#....
....#..";

    public const string example2_6 = @"#.###
.##.#
##.##
.#.#.
.##.#";

    public const string example2_7 = @"#######
#######
#######
#######
#######
#######
#######";
}
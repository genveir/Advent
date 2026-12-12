using FluentAssertions;
using NUnit.Framework;

namespace Advent2025.AdventActive;

class Tests
{
    [TestCase(example, 50)]
    public void Test1(string input, object output)
    {
        var sol = new Solution(input);

        sol.GetResult1().Should().Be(output);
    }

    [TestCase(example2, 24)]
    public void Test2(string input, object output)
    {
        var sol = new Solution(input);

        sol.GetResult2().Should().Be(output);
    }

    public const string example = @"7,1
11,1
11,7
9,7
9,5
2,5
2,3
7,3";

    public const string example2 = example;
}

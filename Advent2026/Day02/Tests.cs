using FluentAssertions;
using NUnit.Framework;

namespace Advent2026.Day02;

class Tests
{
    [TestCase("obbvb", 16)]
    [TestCase("roygbv", 11)]
    [TestCase("vbgyor", 30)]
    [TestCase("vvvvvv", 35)]
    public void Test1(string input, object output)
    {
        var sol = new Solution(input);

        sol.GetResult1().Should().Be(output);
    }

    [TestCase("rybryb", 32)]
    [TestCase("vrvbvg", 33)]
    [TestCase("groovyyoyo", 55)]
    [TestCase("roygbvroygbvroygbv", 103)]
    public void Test2(string input, object output)
    {
        var sol = new Solution(input);

        sol.GetResult2().Should().Be(output);
    }
}

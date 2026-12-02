using AdventOfCode.Solutions.Year2026;
using FluentAssertions;

namespace AdventOfCode.Tests.Year2026;

public sealed class Day02PuzzleTests
{
    private readonly Day02Puzzle _sut = new();

    [Theory]
    [InlineData("obbvb", "16")]
    [InlineData("roygbv", "11")]
    [InlineData("vbgyor", "30")]
    [InlineData("vvvvvv", "35")]
    public void SolvePart1_WithProvidedInput_ReturnsExpectedResult(string input,  string expected)
    {
        var result = _sut.SolvePart1(input);

        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("rybryb", "32")]
    [InlineData("vrvbvg", "33")]
    [InlineData("groovyyoyo", "55")]
    [InlineData("roygbvroygbvroygbv", "103")]
    public void SolvePart2_WithProvidedInput_ReturnsExpectedResult(string input,  string expected)
    {
        var result = _sut.SolvePart2(input);

        result.Should().Be(expected);
    }

    [Theory]
    [InlineData('r', 'o', 1)]
    [InlineData('o', 'b', 3)]
    [InlineData('b', 'b', 6)]
    [InlineData('b', 'v', 1)]
    [InlineData('v', 'b', 5)]
    public void GetDistanceBetweenTwoWaypoints_ShouldReturnGoodDistance_WhenStardAndEndAreCorrect(char start, char end, int distance)
    {
        var result = _sut.GetDistanceBetweenTwoWaypoints(start, end);
        
        result.Should().Be(distance);
    }
}

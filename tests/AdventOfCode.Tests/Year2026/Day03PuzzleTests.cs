using AdventOfCode.Solutions.Year2026;
using FluentAssertions;

namespace AdventOfCode.Tests.Year2026;

public sealed class Day03PuzzleTests
{
    private static readonly string Input = string.Join(Environment.NewLine,
    [
        "#...#",
        ".....",
        "o??v???y",
        "??bg?v??",
        "??b?????",
        "???",
    ]);

    private readonly Day03Puzzle _sut = new();

    [Theory]
    [InlineData("""
                #...#
                .....
                .....
                .....
                #...#
                """, "1")]
    [InlineData("""
                .#..#
                .....
                .....
                .#..#
                .....
                """, "1")]
    public void SolvePart1_WithProvidedMapContainsOneSquare_ReturnsOneSquare(string input, string expected)
    {
        var result = _sut.SolvePart1(input);

        result.Should().Be(expected);
    }
    
    [Theory]
    [InlineData("""
                #..#
                .##.
                .##.
                #..#
                """, "1")]
    [InlineData("""
                #...#
                .....
                ..#.#
                .....
                #.#.#
                """, "1")]
    [InlineData("""
                #...#..
                .......
                ..#...#
                .......
                #...#..
                .......
                ..#...#
                """, "1")]
    [InlineData("""
                .##..
                .##.#
                .....
                #.##.
                ..##.
                """, "1")]
    public void SolvePart1_WithProvidedMapContainsTwoSquare_ReturnsTwoSquare(string input, string expected)
    {
        var result = _sut.SolvePart1(input);

        result.Should().Be(expected);
    }
    
    [Theory]
    [InlineData("""
                #.#.#
                .....
                #.#.#
                .....
                #.#.#
                """, "1")]
    public void SolvePart1_WithProvidedMapContainsFiveSquare_ReturnsFiveSquare(string input, string expected)
    {
        var result = _sut.SolvePart1(input);

        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("""
                #####
                #####
                #####
                #####
                #####
                """, "1")]
    public void SolvePart1_WithProvidedMapContainsThirtyquare_ReturnsThirtySquare(string input, string expected)
    {
        var result = _sut.SolvePart1(input);

        result.Should().Be(expected);
    }
    
    [Fact]
    public void SolvePart2_WithProvidedInput_ReturnsExpectedResult()
    {
        var result = _sut.SolvePart2(Input);

        result.Should().Be("193050");
    }
}

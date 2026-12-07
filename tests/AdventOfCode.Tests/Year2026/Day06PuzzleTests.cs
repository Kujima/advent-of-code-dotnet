using AdventOfCode.Solutions.Year2026;
using FluentAssertions;

namespace AdventOfCode.Tests.Year2026;

public sealed class Day06PuzzleTests
{
    private readonly Day06Puzzle _sut = new();

    [Fact]
    public void SolvePart1_WithProvidedInput_ReturnsExpectedResult()
    {
        var result = _sut.SolvePart1("test");

        result.Should().Be("16");
    }

    [Fact]
    public void SolvePart2_WithProvidedInput_ReturnsExpectedResult()
    {
        var result = _sut.SolvePart2("test");

        result.Should().Be("193050");
    }
}

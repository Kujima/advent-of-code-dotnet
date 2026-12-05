using AdventOfCode.Solutions.Year2026;
using FluentAssertions;

namespace AdventOfCode.Tests.Year2026;

public sealed class Day04PuzzleTests
{
    private static readonly string Input = string.Join(Environment.NewLine,
        [
            "rgbrgbrgbr",
            "?rv",
            "o??v???y",
            "??bg?v??",
            "??b?????",
            "???",
        ]);

    private readonly Day04Puzzle _sut = new();

    [Fact]
    public void SolvePart1_WithProvidedInput_ReturnsExpectedResult()
    {
        var result = _sut.SolvePart1(Input);

        result.Should().Be("16");
    }

    [Fact]
    public void SolvePart2_WithProvidedInput_ReturnsExpectedResult()
    {
        var result = _sut.SolvePart2(Input);

        result.Should().Be("193050");
    }
}

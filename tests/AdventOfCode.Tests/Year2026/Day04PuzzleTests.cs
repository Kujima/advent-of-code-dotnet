using AdventOfCode.Solutions.Year2026;
using FluentAssertions;

namespace AdventOfCode.Tests.Year2026;

public sealed class Day03PuzzleTests
{
    private static readonly string Input = string.Join(Environment.NewLine,
        [
            "57","57","55","57","76","78","57","45","43","78","43","76","43","78",
            "57","45","57","76","43","43","76"
        ]);

    private readonly Day03Puzzle _sut = new();

    [Fact]
    public void SolvePart1_WithProvidedInput_ReturnsExpectedResult()
    {
        var result = _sut.SolvePart1(Input);

        result.Should().Be("186276");
    }

    [Fact]
    public void SolvePart2_WithProvidedInput_ReturnsExpectedResult()
    {
        var result = _sut.SolvePart2(Input);

        result.Should().Be("193050");
    }
}

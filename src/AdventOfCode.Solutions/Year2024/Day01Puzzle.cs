using AdventOfCode.Core.Puzzles;

namespace AdventOfCode.Solutions.Year2024;

public sealed class Day01Puzzle : IAdventPuzzle
{
    public int Year => 2024;
    public int Day => 1;

    public string SolvePart1(string input)
    {
        var lines = ParseLines(input);      
        return lines.Length.ToString();
    }

    public string SolvePart2(string input)
    {
        var lines = ParseLines(input);
        var totalLength = lines.Sum(line => line.Length);
        return totalLength.ToString();
    }

    private static string[] ParseLines(string input)
    {
        return input
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
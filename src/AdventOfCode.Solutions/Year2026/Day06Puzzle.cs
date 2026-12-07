using AdventOfCode.Core.Puzzles;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode.Solutions.Year2026;

public sealed class Day06Puzzle : IAdventPuzzle
{
    public int Year => 2026;
    public int Day => 6;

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
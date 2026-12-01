using AdventOfCode.Core.Puzzles;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode.Solutions.Year2026;

public sealed class Day02Puzzle : IAdventPuzzle
{
    public int Year => 2026;
    public int Day => 2;

    public string SolvePart1(string input)
    {
        var lines = ParseLines(input);
        return lines.Count().ToString();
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
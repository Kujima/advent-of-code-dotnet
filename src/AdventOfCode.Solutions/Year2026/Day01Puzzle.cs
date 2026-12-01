using AdventOfCode.Core.Puzzles;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode.Solutions.Year2026;

public sealed class Day01Puzzle : IAdventPuzzle
{
    public int Year => 2026;
    public int Day => 1;

    public string SolvePart1(string input)
    {
        var lines = ParseLines(input);
        var countsId = new Dictionary<int, int>();
        lines.ToList().ForEach(line =>
        {
            if (int.TryParse(line, out var id))
            {
                if (!countsId.ContainsKey(id))
                {
                    countsId[id] = 0;
                }
                countsId[id]++;
            }
        });

        var sortedByCountDesc = countsId
            .OrderByDescending(kvp => kvp.Value)
            .ToList();

        var result = sortedByCountDesc
            .Take(3)
            .Select(kvp => kvp.Key)
            .Aggregate(1, (acc, value) => acc * value);

        return result.ToString();
    }
    public string SolvePart2(string input)
    {
        var lines = ParseLines(input);
        var countsId = new Dictionary<int, int>();
        lines.ToList().ForEach(line =>
        {
            if (int.TryParse(line, out var id))
            {
                if (!countsId.ContainsKey(id))
                {
                    countsId[id] = 0;
                }
                countsId[id]++;
            }
        });

        var sortedByCountDesc = countsId
            .OrderByDescending(kvp => kvp.Value)
            .ToList();

        var result = sortedByCountDesc
            .TakeLast(3)
            .Select(kvp => kvp.Key)
            .Aggregate(1, (acc, value) => acc * value);

        return result.ToString();
    }

    private static string[] ParseLines(string input)
    {
        return input
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
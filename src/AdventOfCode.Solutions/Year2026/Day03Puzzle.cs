using AdventOfCode.Core.Puzzles;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode.Solutions.Year2026;

public sealed class Day03Puzzle : IAdventPuzzle
{
    public int Year => 2026;
    public int Day => 3;

    public const char TREE = '#';

    public string SolvePart1(string input)
    {
        var lines = ParseLines(input);

        var totalSquares = 0;
        var distance = 0;

        for (int i = 0; i < lines.Length-1; i++)
        {
            for (int j = 0; j < lines[i].Length -1; j++)
            {
                if (lines[i][j] == TREE)
                {
                    distance = 1; 
                    for (int k = j+1; k < lines[i].Length; k++)
                    {
                        if(lines[i][k] == TREE)
                        {
                            if (i+distance < lines.Length)
                            {
                                if (lines[i + distance][j] == TREE && lines[i + distance][k] == TREE)
                                {
                                    totalSquares++;
                                }
                            }    
                        }
                        distance++;
                    }
                }
            }
        }

        return totalSquares.ToString();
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
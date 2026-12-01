namespace AdventOfCode.Core.Puzzles;

public interface IAdventPuzzle
{
    int Year { get; }
    int Day { get; }

    string SolvePart1(string input);
    string SolvePart2(string input);
}
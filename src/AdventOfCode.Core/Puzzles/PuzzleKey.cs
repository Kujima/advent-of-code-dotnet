namespace AdventOfCode.Core.Puzzles;

public readonly record struct PuzzleKey(int Year, int Day)
{
    public override string ToString() => $"{Year}/Day {Day:00}";
}
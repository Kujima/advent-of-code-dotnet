using AdventOfCode.Core.Puzzles;

namespace AdventOfCode.Solutions;

public sealed class PuzzleCatalog : IPuzzleCatalog
{
    private readonly Dictionary<PuzzleKey, IAdventPuzzle> _puzzles;

    public PuzzleCatalog()
    {
        _puzzles = new Dictionary<PuzzleKey, IAdventPuzzle>();

        Register(new Year2024.Day01Puzzle());
        Register(new Year2026.Day01Puzzle());
        Register(new Year2026.Day02Puzzle());
        Register(new Year2026.Day03Puzzle());
        Register(new Year2026.Day04Puzzle());
        Register(new Year2026.Day05Puzzle());
        Register(new Year2026.Day06Puzzle());
        Register(new Year2026.Day07Puzzle());
        Register(new Year2026.Day08Puzzle());
    }

    public bool TryGetPuzzle(int year, int day, out IAdventPuzzle puzzle)
    {
        return _puzzles.TryGetValue(new PuzzleKey(year, day), out puzzle!);
    }

    public IReadOnlyCollection<IAdventPuzzle> GetAll()
    {
        return _puzzles.Values
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Day)
            .ToArray();
    }

    private void Register(IAdventPuzzle puzzle)
    {
        var key = new PuzzleKey(puzzle.Year, puzzle.Day);
        _puzzles[key] = puzzle;
    }
}
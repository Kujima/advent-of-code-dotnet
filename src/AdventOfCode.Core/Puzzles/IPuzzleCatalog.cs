namespace AdventOfCode.Core.Puzzles;

public interface IPuzzleCatalog
{
    bool TryGetPuzzle(int year, int day, out IAdventPuzzle puzzle);
    IReadOnlyCollection<IAdventPuzzle> GetAll();
}
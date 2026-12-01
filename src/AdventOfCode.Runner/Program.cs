using AdventOfCode.Core.Puzzles;
using AdventOfCode.Solutions;

var catalog = new PuzzleCatalog();

if (args.Contains("--list", StringComparer.OrdinalIgnoreCase))
{
    PrintAvailablePuzzles(catalog);
    return;
}

var parsedArgs = ParseArguments(args);
if (parsedArgs is null)
{
    PrintUsage();
    PrintAvailablePuzzles(catalog);
    return;
}

if (!catalog.TryGetPuzzle(parsedArgs.Year, parsedArgs.Day, out var puzzle))
{
    Console.WriteLine($"No puzzle registered for {parsedArgs.Year} day {parsedArgs.Day:00}.");
    PrintAvailablePuzzles(catalog);
    return;
}

var inputPath = Path.Combine("inputs", parsedArgs.Year.ToString(), $"day{parsedArgs.Day:00}.txt");
if (!File.Exists(inputPath))
{
    Console.WriteLine($"Input file not found: {inputPath}");
    return;
}

var input = File.ReadAllText(inputPath);
var result = ExecutePuzzle(puzzle, parsedArgs.Part, input);

Console.WriteLine($"{result.Key}");
if (result.Part1 is not null)
{
    Console.WriteLine($"Part 1: {result.Part1}");
}

if (result.Part2 is not null)
{
    Console.WriteLine($"Part 2: {result.Part2}");
}

static PuzzleExecutionResult ExecutePuzzle(IAdventPuzzle puzzle, int? part, string input)
{
    var key = new PuzzleKey(puzzle.Year, puzzle.Day);
    return part switch
    {
        1 => new PuzzleExecutionResult(key, puzzle.SolvePart1(input), null),
        2 => new PuzzleExecutionResult(key, null, puzzle.SolvePart2(input)),
        _ => new PuzzleExecutionResult(key, puzzle.SolvePart1(input), puzzle.SolvePart2(input))
    };
}

static void PrintUsage()
{
    Console.WriteLine("Usage:");
    Console.WriteLine("  dotnet run --project src/AdventOfCode.Runner -- --year 2024 --day 1 [--part 1|2]");
    Console.WriteLine("  dotnet run --project src/AdventOfCode.Runner -- --list");
    Console.WriteLine();
    Console.WriteLine("Input files are resolved as inputs/{year}/dayXX.txt from the current directory.");
    Console.WriteLine();
}

static void PrintAvailablePuzzles(IPuzzleCatalog catalog)
{
    var available = catalog.GetAll();
    Console.WriteLine("Available puzzles:");

    if (available.Count == 0)
    {
        Console.WriteLine("  (none)");
        return;
    }

    foreach (var puzzle in available)
    {
        Console.WriteLine($"  - {puzzle.Year} day {puzzle.Day:00}");
    }
}

static ParsedArguments? ParseArguments(string[] args)
{
    int? year = null;
    int? day = null;
    int? part = null;

    for (var i = 0; i < args.Length; i++)
    {
        var current = args[i];
        if (Matches(current, "--year", "-y"))
        {
            if (!TryReadInt(args, i + 1, out var value))
            {
                return null;
            }

            year = value;
            i++;
            continue;
        }

        if (Matches(current, "--day", "-d"))
        {
            if (!TryReadInt(args, i + 1, out var value))
            {
                return null;
            }

            day = value;
            i++;
            continue;
        }

        if (Matches(current, "--part", "-p"))
        {
            if (!TryReadInt(args, i + 1, out var value) || (value is not 1 and not 2))
            {
                return null;
            }

            part = value;
            i++;
            continue;
        }
    }

    if (year is null || day is null)
    {
        return null;
    }

    return new ParsedArguments(year.Value, day.Value, part);
}

static bool Matches(string current, string longName, string shortName)
{
    return string.Equals(current, longName, StringComparison.OrdinalIgnoreCase)
        || string.Equals(current, shortName, StringComparison.OrdinalIgnoreCase);
}

static bool TryReadInt(string[] args, int index, out int value)
{
    value = 0;
    return index < args.Length && int.TryParse(args[index], out value);
}

file sealed record ParsedArguments(int Year, int Day, int? Part);

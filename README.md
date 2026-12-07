# AdventOfCode2

A .NET 10 application to run Advent of Code solutions by year/day.

## Project structure

- `src/AdventOfCode.Core`: shared contracts and models (`IAdventPuzzle`, `IPuzzleCatalog`, etc.)
- `src/AdventOfCode.Solutions`: puzzle implementations (`YearYYYY/DayXXPuzzle.cs`) + `PuzzleCatalog`
- `src/AdventOfCode.Runner`: console executable (argument parsing, input loading, execution)
- `tests/AdventOfCode.Tests`: unit tests (xUnit + FluentAssertions)

## Progress

### 2026
- [x] Day 01
- [x] Day 02
- [ ] Day 03
	- [x] Part 1
	- [ ] Part 2
- [ ] Day 04
- [ ] Day 05
- [ ] Day 06
- [ ] Day 07
- [ ] Day 08


## Prerequisites

- .NET 10 SDK

## Run the application

From the repository root:

- List registered puzzles:

```powershell
dotnet run --project src/AdventOfCode.Runner -- --list
```

- Run a puzzle (part 1 and part 2):

```powershell
dotnet run --project src/AdventOfCode.Runner -- --year 2026 --day 1
```

- Run a specific part:

```powershell
dotnet run --project src/AdventOfCode.Runner -- --year 2026 --day 1 --part 1
```

## Input file convention

Files are loaded using this convention:

`inputs/{year}/dayXX.txt`

Examples:

- `inputs/2026/day01.txt`
- `inputs/2026/day02.txt`

## Add a new puzzle

1. Create a class in `src/AdventOfCode.Solutions/YearYYYY/DayXXPuzzle.cs`
2. Implement `IAdventPuzzle` (`Year`, `Day`, `SolvePart1`, `SolvePart2`)
3. Register the class in the `PuzzleCatalog` constructor
4. Add the matching input file in `inputs/YYYY/dayXX.txt`

## Run tests

```powershell
dotnet test
```

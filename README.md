# AdvantOfCode

My [Advent of Code](https://adventofcode.com) solutions in C# (.NET 10).

## Layout

```
AdvantOfCode/
  Program.cs            entry point -> Core/Runner
  Core/
    Runner.cs           finds a puzzle by year/day and runs it
    Solution.cs         base class + input helpers for 2026 onwards
    PuzzleInput.cs      resolves input files next to a solution's source file
    Utility.cs          shared helpers (LCM, PrintList)
  2023/DayN/            Solutions.cs, input.txt, input_test.txt
  2024/DayN/            Solutions.cs, input.txt
  2025/DayN/            Solutions.cs, input.txt
  2026/DayNN/           DayNN.cs, example.txt, input.txt   <- new structure
scripts/
  New-Day.ps1           scaffolds a new day
```

## Running

```powershell
dotnet run --project AdvantOfCode                     # latest day of the latest year
dotnet run --project AdvantOfCode -- 2026 1           # both parts of 2026 day 1
dotnet run --project AdvantOfCode -- 2026 1 2         # only part 2
dotnet run --project AdvantOfCode -- 2026 1 --example # use example.txt (also used automatically while input.txt is empty)
dotnet run --project AdvantOfCode -- 2024 10          # older years work the same way
```

## Starting a new day (2026+)

```powershell
./scripts/New-Day.ps1                  # today
./scripts/New-Day.ps1 -Year 2026 -Day 2
```

This creates `AdvantOfCode/2026/Day02/Day02.cs` plus `example.txt` and `input.txt`.
Set `AOC_SESSION` to your adventofcode.com session cookie to download the input automatically.

Each day implements `Part1`/`Part2`, receives the input as a string and returns the answer:

```csharp
public class Day02 : Solution
{
    public override object? Part1(string input) => input.Lines().Length;
    public override object? Part2(string input) => null; // null = not solved yet
}
```

Helpers on the input string: `Lines()`, `Blocks()`, `Grid()`, `Ints()`, `Longs()`.

## Older years (2023-2025)

These keep their original `Solutions` class with `First()` / `Secound()` methods that print
their own answers. Inputs are loaded with `PuzzleInput.Path()` (or `PuzzleInput.Path("input_test.txt")`),
which resolves relative to the solution's folder, so they run from any directory.

## Inputs

Advent of Code asks that puzzle inputs are not shared publicly, so `input.txt` is git-ignored
from 2026 on. Inputs already committed for earlier years are still tracked.

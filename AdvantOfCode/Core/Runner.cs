using System.Diagnostics;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AdvantOfCode.Core
{
    /// <summary>
    /// Finds and runs a puzzle by year/day.
    ///   dotnet run                      -> latest day of the latest year
    ///   dotnet run -- 2026              -> latest day of 2026
    ///   dotnet run -- 2026 1            -> both parts of 2026 day 1
    ///   dotnet run -- 2026 1 2          -> only part 2
    ///   dotnet run -- 2026 1 --example  -> use example.txt instead of input.txt (2026+ only)
    /// If input.txt is missing or empty, example.txt is used automatically.
    /// </summary>
    public static class Runner
    {
        private record Puzzle(int Year, int Day, Type Type);

        private static readonly Regex NamespacePattern = new(@"^AdvantOfCode\._(\d{4})\.Day(\d+)$");

        public static int Run(string[] args)
        {
            var example = args.Any(a => a is "--example" or "-e");
            var numbers = args.Where(a => !a.StartsWith('-')).Select(int.Parse).ToArray();
            int? year = numbers.Length > 0 ? numbers[0] : null;
            int? day = numbers.Length > 1 ? numbers[1] : null;
            int? part = numbers.Length > 2 ? numbers[2] : null;

            var puzzles = Discover();
            year ??= puzzles.Max(p => p.Year);
            day ??= puzzles.Where(p => p.Year == year).Select(p => p.Day).DefaultIfEmpty(0).Max();

            var puzzle = puzzles.FirstOrDefault(p => p.Year == year && p.Day == day);
            if (puzzle == null)
            {
                Console.Error.WriteLine($"No solution found for {year} day {day}.");
                return 1;
            }

            Console.WriteLine($"== {puzzle.Year} Day {puzzle.Day} ==");
            return typeof(Solution).IsAssignableFrom(puzzle.Type)
                ? RunModern(puzzle, part, example)
                : RunLegacy(puzzle, part);
        }

        private static List<Puzzle> Discover()
        {
            var result = new List<Puzzle>();
            foreach (var type in Assembly.GetExecutingAssembly().GetTypes())
            {
                var match = NamespacePattern.Match(type.Namespace ?? "");
                if (!match.Success || type.IsAbstract || type.IsNested) continue;
                var isModern = typeof(Solution).IsAssignableFrom(type);
                if (!isModern && type.Name != "Solutions") continue;
                result.Add(new Puzzle(int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value), type));
            }
            return result;
        }

        private static int RunModern(Puzzle puzzle, int? part, bool example)
        {
            var dir = Path.Combine(ProjectDir(), puzzle.Year.ToString(), $"Day{puzzle.Day:00}");
            var file = example ? "example.txt" : "input.txt";
            var path = Path.Combine(dir, file);

            // No real input yet (missing or empty): fall back to the example.
            if (!example && (!File.Exists(path) || string.IsNullOrWhiteSpace(File.ReadAllText(path))))
            {
                var examplePath = Path.Combine(dir, "example.txt");
                if (File.Exists(examplePath))
                {
                    Console.WriteLine("input.txt is empty, using example.txt");
                    file = "example.txt";
                    path = examplePath;
                }
            }

            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Missing {file}: {path}");
                Console.Error.WriteLine($"Paste it there, or run: scripts/New-Day.ps1 -Year {puzzle.Year} -Day {puzzle.Day}");
                return 1;
            }

            var input = File.ReadAllText(path).Replace("\r\n", "\n").TrimEnd('\n');
            var solution = (Solution)Activator.CreateInstance(puzzle.Type)!;

            if (part is null or 1) Time("Part 1", () => solution.Part1(input));
            if (part is null or 2) Time("Part 2", () => solution.Part2(input));
            return 0;
        }

        private static void Time(string label, Func<object?> run)
        {
            var sw = Stopwatch.StartNew();
            var answer = run();
            sw.Stop();
            Console.WriteLine($"{label}: {answer ?? "(not solved)"}  [{sw.Elapsed.TotalMilliseconds:0.0} ms]");
        }

        // 2023-2025 solutions print their own answers from First()/Secound().
        private static int RunLegacy(Puzzle puzzle, int? part)
        {
            try
            {
                var instance = Activator.CreateInstance(puzzle.Type)!;
                if (part is null or 1) Invoke(instance, "First");
                if (part is null or 2) Invoke(instance, "Secound", "Second");
                return 0;
            }
            catch (TargetInvocationException ex) when (ex.InnerException != null)
            {
                Console.Error.WriteLine(ex.InnerException);
                return 1;
            }
        }

        private static void Invoke(object instance, params string[] names)
        {
            var method = names
                .Select(n => instance.GetType().GetMethod(n, BindingFlags.Public | BindingFlags.Instance, Type.EmptyTypes))
                .FirstOrDefault(m => m != null);
            if (method == null)
            {
                Console.WriteLine($"{names[0]}: (no method)");
                return;
            }
            Console.WriteLine($"-- {method.Name} --");
            method.Invoke(instance, null);
        }

        private static string ProjectDir()
            => Assembly.GetExecutingAssembly()
                   .GetCustomAttributes<AssemblyMetadataAttribute>()
                   .FirstOrDefault(a => a.Key == "ProjectDir")?.Value
               ?? AppContext.BaseDirectory;
    }
}

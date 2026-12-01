using System.Text.RegularExpressions;

namespace AdvantOfCode.Core
{
    /// <summary>
    /// Base class for puzzles from 2026 onwards. The runner reads the input file and
    /// passes the text in (line endings normalised to \n, trailing newline removed).
    /// Return the answer, or null while a part is not solved yet.
    /// </summary>
    public abstract class Solution
    {
        public abstract object? Part1(string input);
        public abstract object? Part2(string input);
    }

    public static class InputExtensions
    {
        /// <summary>Input split into lines.</summary>
        public static string[] Lines(this string input) => input.Split('\n');

        /// <summary>Input split into blocks separated by blank lines.</summary>
        public static string[] Blocks(this string input) => input.Split("\n\n");

        /// <summary>Input as a character grid, indexed [row][col].</summary>
        public static char[][] Grid(this string input) => input.Lines().Select(l => l.ToCharArray()).ToArray();

        /// <summary>Every integer in the text, including negatives.</summary>
        public static long[] Longs(this string input)
            => Regex.Matches(input, @"-?\d+").Select(m => long.Parse(m.Value)).ToArray();

        /// <summary>Every integer in the text, including negatives.</summary>
        public static int[] Ints(this string input)
            => Regex.Matches(input, @"-?\d+").Select(m => int.Parse(m.Value)).ToArray();
    }
}

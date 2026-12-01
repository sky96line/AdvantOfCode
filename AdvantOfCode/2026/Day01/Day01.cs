using AdvantOfCode.Core;

namespace AdvantOfCode._2026.Day01
{
    // https://adventofcode.com/2026/day/1
    public class Day01 : Solution
    {
        public override object? Part1(string input)
        {
            var lines = input.Lines();

            Dictionary<int, int> max = new Dictionary<int, int>();

            foreach (var line in lines)
            {
                var int_line = int.Parse(line);
                if (max.ContainsKey(int_line))
                {
                    max[int_line] += 1;
                }
                else
                {
                    max.Add(int_line, 1);
                }
            }

            var max3 = max.OrderByDescending(x => x.Value).Take(3).Select(x => x.Key).ToList();

            var m1 = max3[0];
            var m2 = max3[1];
            var m3 = max3[2];

            Console.WriteLine($"Max 3: {m1}, {m2}, {m3}");

            long result = m1 * m2 * m3;


            return result;
        }

        public override object? Part2(string input)
        {
            var lines = input.Lines();

            Dictionary<int, int> max = new Dictionary<int, int>();

            foreach (var line in lines)
            {
                var int_line = int.Parse(line);
                if (max.ContainsKey(int_line))
                {
                    max[int_line] += 1;
                }
                else
                {
                    max.Add(int_line, 1);
                }
            }

            var max3 = max.OrderBy(x => x.Value).Take(3).Select(x => x.Key).ToList();

            var m1 = max3[0];
            var m2 = max3[1];
            var m3 = max3[2];

            Console.WriteLine($"Max 3: {m1}, {m2}, {m3}");

            long result = m1 * m2 * m3;


            return result;
        }
    }
}

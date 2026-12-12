static partial class Aoc2026
{
    public static void Day11()
    {
        var day = MethodBase.GetCurrentMethod()!.Name;

        ComputeExample(); Compute();

        void ComputeExample()
        {
            var input = 
                """
                acc = acc + 48 if acc < 460
                acc = 1538 - acc
                acc = 2109 - acc if acc > 1055
                acc = acc + 513
                acc = acc + -8 if acc > 1554
                acc = 3937 - acc
                acc = 4773 - acc if acc > 2385
                acc = acc + 1 if acc > 2380
                acc = 4765 - acc if acc < 2382
                acc = acc + -1 if acc < 2384
                acc = 4769 - acc if acc < 2385
                acc = acc + -359
                """.ToLines();
            Part1(input).Should().Be(3545);
            Part2(input).Should().Be(40);
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be(223195049L);
            Part2(input).Should().Be(193748001368218L);
        }

        long Part1(string[] lines)
        {
            var acc = 2026L;

            foreach (var line in lines)
            {
                var parts = line.Split(' ');
                var apply = parts switch
                {
                    [_, _, _, _, _] => true,
                    [_, _, _, _, _, _, _, "<", var condVal] => acc < condVal.ToLong(),
                    [_, _, _, _, _, _, _, ">", var condVal] => acc > condVal.ToLong(),
                    _ => throw new UnreachableException()
                };
                if (!apply) continue;

                acc = parts switch
                {
                    [_, _, var val, "+", "acc", ..] => val.ToLong() + acc,
                    [_, _, var val, "-", "acc", ..] => val.ToLong() - acc,
                    [_, _, "acc", "+", var val, ..] => acc + val.ToLong(),
                    [_, _, "acc", "-", var val, ..] => acc - val.ToLong(),
                    _ => throw new UnreachableException()
                };
            }

            return acc;
        }

        long Part2(string[] lines) => ProcessBackwards(lines, 2026)
                .Aggregate(0L, (count, range) => count + range.end - range.start + 1);

        List<(long start, long end)> ProcessBackwards(string[] lines, long acc)
        {
            List<(long start, long end)> seeds = [(acc, acc)];

            foreach (var line in lines.Reverse())
            {
                var parts = line.Split(' ');

                var (reflect, offset) = parts switch
                {
                    [_, _, "acc", "+", var val, ..] => (false, -val.ToLong()),
                    [_, _, "acc", "-", var val, ..] => (false, val.ToLong()),
                    [_, _, var val, "+", "acc", ..] => (false, -val.ToLong()),
                    [_, _, var val, "-", "acc", ..] => (true, val.ToLong()),
                    _ => throw new UnreachableException()
                };

                var (condition, threshold) = parts switch
                {
                    [.., "if", "acc", "<", var value] => ('<', value.ToLong()),
                    [.., "if", "acc", ">", var value] => ('>', value.ToLong()),
                    [_, _, _, _, _] => ('\0', 0L),
                    _ => throw new UnreachableException()
                };

                List<(long start, long end)> next = [];

                foreach (var (start, end) in seeds)
                {
                    var first = reflect ? offset - end : start + offset;
                    var last = reflect ? offset - start : end + offset;

                    Add(first, last, true);
                    Add(start, end, false);
                }

                next.Sort((a, b) => a.start.CompareTo(b.start));

                seeds = [];
                foreach (var range in next)
                {
                    if (seeds.Count > 0 && range.start <= seeds[^1].end + 1)
                        seeds[^1] = (seeds[^1].start, Math.Max(seeds[^1].end, range.end));
                    else
                        seeds.Add(range);
                }

                void Add(long start, long end, bool transformed)
                {
                    if (condition == '<')
                    {
                        if (transformed) end = Math.Min(end, threshold - 1);
                        else start = Math.Max(start, threshold);
                    }
                    else if (condition == '>')
                    {
                        if (transformed) start = Math.Max(start, threshold + 1);
                        else end = Math.Min(end, threshold);
                    }
                    else if (!transformed) return;

                    if (start <= end) next.Add((start, end));
                }
            }

            return seeds;
        }
    }
}
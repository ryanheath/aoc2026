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
            Part2(input).Should().Be(0);
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be(223195049L);
            Part2(input).Should().Be(0);
        }

        long Part1(string[] lines)
        {
            var acc = 2026L;

            foreach (var line in lines)
            {
                var parts = line.Split(' ');
                acc = line.Split(' ') switch
                {
                    [_, _, var val, "+", "acc", _, _, "<", var condVal] => acc < condVal.ToLong() ? val.ToLong() + acc : acc,
                    [_, _, var val, "+", "acc", _, _, ">", var condVal] => acc > condVal.ToLong() ? val.ToLong() + acc : acc,
                    [_, _, var val, "-", "acc", _, _, "<", var condVal] => acc < condVal.ToLong() ? val.ToLong() - acc : acc,
                    [_, _, var val, "-", "acc", _, _, ">", var condVal] => acc > condVal.ToLong() ? val.ToLong() - acc : acc,
                    [_, _, "acc", "+", var val, _, _, "<", var condVal] => acc < condVal.ToLong() ? acc + val.ToLong() : acc,
                    [_, _, "acc", "+", var val, _, _, ">", var condVal] => acc > condVal.ToLong() ? acc + val.ToLong() : acc,
                    [_, _, "acc", "-", var val, _, _, "<", var condVal] => acc < condVal.ToLong() ? acc - val.ToLong() : acc,
                    [_, _, "acc", "-", var val, _, _, ">", var condVal] => acc > condVal.ToLong() ? acc - val.ToLong() : acc,
                    [_, _, var val, "+", "acc"] => val.ToLong() + acc,
                    [_, _, var val, "-", "acc"] => val.ToLong() - acc,
                    [_, _, "acc", "+", var val] => acc + val.ToLong(),
                    [_, _, "acc", "-", var val] => acc - val.ToLong(),
                    _ => acc
                };
            }

            return acc;
        }
        long Part2(string[] lines) => 0;
    }
}
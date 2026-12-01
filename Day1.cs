static partial class Aoc2026
{
    public static void Day1()
    {
        var day = MethodBase.GetCurrentMethod()!.Name;

        ComputeExample(); Compute();

        void ComputeExample()
        {
            var input = 
                """
                57
                57
                55
                57
                76
                78
                57
                45
                43
                78
                43
                76
                43
                78
                57
                45
                57
                76
                43
                43
                76
                """.ToLines();
            Part1(input).Should().Be(186276);
            Part2(input).Should().Be(0);
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be(66505852);
            Part2(input).Should().Be(0);
        }

        int Part1(string[] lines) => lines
                .ToInts()
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count())
                .Take(3)
                .Aggregate(1, (mul, g) => mul * g.Key);

        int Part2(string[] lines) => 0;
    }
}
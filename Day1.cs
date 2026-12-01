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
            Part2(input).Should().Be(193050);
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be(66505852);
            Part2(input).Should().Be(192262290);
        }

        int Part1(string[] lines) => Aggregate(lines, ascending: false);

        int Part2(string[] lines) => Aggregate(lines, ascending: true);

        int Aggregate(string[] lines, bool ascending) =>
            lines
                .ToInts()
                .GroupBy(x => x)
                .OrderBy(g => ascending ? g.Count() : -g.Count())
                .Take(3)
                .Aggregate(1, (mul, g) => mul * g.Key);
    }
}
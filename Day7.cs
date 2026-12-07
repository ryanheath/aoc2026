static partial class Aoc2026
{
    public static void Day7()
    {
        var day = MethodBase.GetCurrentMethod()!.Name;

        ComputeExample(); Compute();

        void ComputeExample()
        {
            var input = 
                """
                A is at 10606,13707
                B is +17,-161 from A
                C is -91,+60 from D
                E is at 10379,13888
                G is +0,-0 from H
                SHOVEL is between F and C
                F is at 9960,13817
                D is between E and B
                """.ToLines();
            Part1(input).Should().Be((10185, 13797));
            Part2(input).Should().Be(0);
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be((14770, 18422));
            Part2(input).Should().Be(0);
        }

        (int, int) Part1(string[] rules) => FindCoordinates(rules, "SHOVEL");
        int Part2(string[] lines) => 0;

        static (int x, int y) FindCoordinates(string[] rules, string id)
        {
            var rule = rules.First(r => r.StartsWith($"{id} "));

            return rule.Split(' ', ',') switch
            {
                [_, "is", "at", var x, var y] => (x.ToInt(), y.ToInt()),

                [_, "is", var dx, var dy, "from", var origin] => IsFrom(dx.ToInt(), dy.ToInt(), origin),

                [_, "is", "between", var left, "and", var right] => IsBetween(left, right),

                _ => throw new UnreachableException()
            };

            (int , int) IsFrom(int dx, int dy, string origin)
            {
                var (x, y) = FindCoordinates(rules, origin);
                return (x + dx, y + dy);
            }

            (int , int) IsBetween(string left, string right)
            {
                var (lx, ly) = FindCoordinates(rules, left);
                var (rx, ry) = FindCoordinates(rules, right);
                return ((lx + rx) / 2, (ly + ry) / 2);
            }
        }
    }
}
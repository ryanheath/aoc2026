static partial class Aoc2026
{
    public static void Day2()
    {
        var day = MethodBase.GetCurrentMethod()!.Name;

        ComputeExample(); Compute();

        void ComputeExample()
        {
            Part1("obbvb").Should().Be(16);
            Part1("roygbv").Should().Be(11);
            Part1("vbgyor").Should().Be(30);
            Part1("vvvvvv").Should().Be(35);
            Part2("").Should().Be(0);
        }

        void Compute()
        {
            var input = File.ReadAllText($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be(3604);
            Part2(input).Should().Be(0);
        }

        int Part1(string instructions)
        {
            // roygbv
            var distances = new Dictionary<char, int>()
            {
                ['r'] = 0, ['o'] = 1, ['y'] = 2, ['g'] = 3, ['b'] = 4, ['v'] = 5
            };

            var total = 0;
            var current = 'r';

            foreach (var i in instructions)
            {
                var currentPos = distances[current];
                var nextPos = distances[i];
                if (nextPos <= currentPos)
                {
                    nextPos += 6;
                }
                total += nextPos - currentPos;
                current = i;
            }

            return total;
        }
        int Part2(string instructions) => 0;
    }
}
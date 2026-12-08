static partial class Aoc2026
{
    public static void Day8()
    {
        var day = MethodBase.GetCurrentMethod()!.Name;

        ComputeExample(); Compute();

        void ComputeExample()
        {
            var input = 
                """
                Seed: abcde
                Password start: 60
                Password length: 8
                """.ToLines();
            Part1(input).Should().Be("dceacbed");
            Part2(input).Should().Be(0);
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be("mhsvkpmhfdvksdpm");
            Part2(input).Should().Be(0);
        }

        string Part1(string[] lines)
        {
            var seed = lines[0]["Seed: ".Length..];
            var start = lines[1]["Password start: ".Length..].ToInt();
            var length = lines[2]["Password length: ".Length..].ToInt();

            var buffer = new List<char>(2 * (start + length));
            buffer.AddRange(seed);

            for (var n = 1; buffer.Count < start + length; n++)
            {
                for (var i = n - 1; i >= 0; i--)
                {
                    buffer.Add(buffer[i + n - 1]);
                }
            }

            return new string([.. buffer.Skip(start - 1).Take(length)]);
        }
        int Part2(string[] lines) => 0;
    }
}
static partial class Aoc2026
{
    public static void Day5()
    {
        var day = MethodBase.GetCurrentMethod()!.Name;

        ComputeExample(); Compute();

        void ComputeExample()
        {
            var input = "[9] [*9] [/2] [1->9] [oct] [bksp]";
            Part1(input).Should().Be(4268);
            Part2(input).Should().Be(35332647);
        }

        void Compute()
        {
            var input = File.ReadAllText($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be(26802);
            Part2(input).Should().Be(38501760);
        }

        int Part1(string line)
        {
            var buttons = ParseButtons(line);
            var results = new HashSet<int>();

            foreach (var button in buttons)
            {
                results.Add(button.Push(0));
            }

            for (var i = 0; i < 2; i++)
            {
                foreach (var input in results.ToArray())
                {
                    foreach (var button in buttons)
                    {
                        results.Add(button.Push(input));
                    }
                }
            }

            return results.Sum();
        }

        int Part2(string line)
        {
            var buttons = ParseButtons(line);
            var results = new HashSet<int>();

            foreach (var button in buttons)
            {
                results.Add(button.Push(0));
            }

            while (true)
            {
                var countBefore = results.Count;

                foreach (var input in results.ToArray())
                {
                    foreach (var button in buttons)
                    {
                        var result = button.Push(input);
                        if (result < 10000) results.Add(result);
                    }
                }

                if (results.Count == countBefore) break;
            }

            return results.Sum();
        }
    }

    static IButton[] ParseButtons(string input) => 
        [..
            input
                .Split(' ')
                .Select<string, IButton>(part => part switch
                {
                    var p when p.StartsWith("[*") => new MultiplyButton(p[2..^1].ToInt()),
                    var p when p.StartsWith("[/") => new DivideButton(p[2..^1].ToInt()),
                    "[oct]" => new OctalButton(),
                    "[bksp]" => new BackspaceButton(),
                    var p when p.Contains("->", StringComparison.Ordinal) => new ReplaceButton(p[1], p[p.IndexOf("->") + 2]),
                    var p when p.StartsWith('[') => new AppendButton(p[1..^1].ToInt()),
                    _ => throw new UnreachableException()
                })
        ];

    interface IButton { int Push(int input); }
    class AppendButton(int value) : IButton { public int Push(int input) => input * 10 + value; }
    class MultiplyButton(int value) : IButton { public int Push(int input) => input * value; }
    class DivideButton(int value) : IButton { public int Push(int input) => input / value; }
    class ReplaceButton(char from, char to) : IButton { public int Push(int input) => $"{input}".Replace(from, to).ToInt(); }
    class OctalButton : IButton { public int Push(int input) => Convert.ToString(input, 8).ToInt(); }
    class BackspaceButton : IButton { public int Push(int input) => input / 10; }
}
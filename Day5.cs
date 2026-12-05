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
            var results = new BitArray(10000);

            var queue = new Queue<int>();
            queue.Enqueue(0);

            while (queue.Count > 0)
            {
                var input = queue.Dequeue();
                foreach (var button in buttons)
                {
                    var result = button.Push(input);
                    if (result < 10000 && !results[result])
                    {
                        results[result] = true;
                        queue.Enqueue(result);
                    }
                }
            }

            var sum = 0;
            for (var i = 0; i < results.Length; i++)
                if (results[i]) sum += i;
            return sum;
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
    class ReplaceButton(char from, char to) : IButton
    {
        public int Push(int input)
        {
            if (input == 0) return (from == '0' ? to : '0') - '0';

            var digits = 1;
            for (var value = input / 10; value > 0; value /= 10) digits++;

            var factor = 1;
            for (var i = 1; i < digits; i++) factor *= 10;

            var result = 0;
            for (var value = input; factor > 0; factor /= 10)
            {
                var digit = value / factor;
                result = result * 10 + ((digit + '0') == from ? to - '0' : digit);
                value %= factor;
            }
            return result;
        }
    }
    class OctalButton : IButton
    {
        public int Push(int input)
        {
            var result = 0;
            var place = 1;

            while (input > 0)
            {
                result += (input & 7) * place;
                place *= 10;
                input >>= 3;
            }

            return result;
        }
    }
    class BackspaceButton : IButton { public int Push(int input) => input / 10; }
}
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
            //Part2(input, "C").Should().Be((10410, 13777));
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be((14770, 18422));
            //Part2(input, "X").Should().Be((0, 0));
        }

        (int, int) Part1(string[] rules) => FindCoordinates(rules, "SHOVEL");
        //int, int) Part2(string[] rules, string id) => (0, 0); //FindCoordinates1(rules, id);

        // static (int x, int y) FindCoordinates1(string[] r, string id)
        // {
        //     var rules = r.ToList();

        //     // replace all is at rules with explicit coordinates
        //     for (var i = rules.Count - 1; i >= 0; i--)
        //     {
        //         //Console.WriteLine($"Processing rule: {rules[i]} [{i}]");
        //         var restart = false;
        //         var parts = rules[i].Split(' ');
        //         if (parts[1] == "is" && parts[2] == "at")
        //         {
        //             if (parts[0] == id)
        //                 return (parts[3].Split(',')[0].ToInt(), parts[3].Split(',')[1].ToInt());

        //             //Console.WriteLine($"Replacing rule: {parts[0]} -> ({parts[3]})");
        //             for (int i1 = 0; i1 < rules.Count; i1++)
        //             {
        //                 var rule = rules[i1];
        //                 if (rule.EndsWith($"from {parts[0]}"))
        //                 {
        //                     //Console.WriteLine($"Updating rule: {rule}");
        //                     var ruleParts = rule.Split(' ', ',');
        //                     var xyparts = parts[3].Split(',');
        //                     var x = ruleParts[2].ToInt() + xyparts[0].ToInt();
        //                     var y = ruleParts[3].ToInt() + xyparts[1].ToInt();
        //                     rule = $"{ruleParts[0]} is at {x},{y}";
        //                     rules[i1] = rule;
        //                     //Console.WriteLine($"Updated rule: {rule}");
        //                     restart = true;
        //                 }
        //                 else if (rule.StartsWith($"{parts[0]} is +") || rule.StartsWith($"{parts[0]} is -"))
        //                 {
        //                     //Console.WriteLine($"XXXX Updating rule: {rule}");
        //                     var ruleParts = rule.Split(' ', ',');
        //                     var xyparts = parts[3].Split(',');
        //                     var x = ruleParts[2].ToInt() + xyparts[0].ToInt();
        //                     var y = ruleParts[3].ToInt() + xyparts[1].ToInt();
        //                     rule = $"{ruleParts[0]} is at {x},{y}";
        //                     rules[i1] = rule;
        //                     //Console.WriteLine($"Updated rule: {rule}");
        //                     restart = true;
        //                 }
        //                 else if (rule.Contains($"between {parts[0]} "))
        //                 {
        //                     //Console.WriteLine($"Updating rule: {rule}");
        //                     var ruleParts = rule.Split(' ');

        //                     if (ruleParts[5].StartsWith('(') && ruleParts[5].EndsWith(')'))
        //                     {
        //                         var xyRight = ruleParts[5][1..^1].Split(',');
        //                         var xr = xyRight[0].ToInt();
        //                         var yr = xyRight[1].ToInt();
        //                         var xyLeft = parts[3].Split(',');
        //                         var xl = xyLeft[0].ToInt();
        //                         var yl = xyLeft[1].ToInt();

        //                         rule = $"{ruleParts[0]} is at {(xl + xr)/2},{(yl + yr)/2}";
        //                         restart = true;
        //                     }
        //                     else
        //                     {
        //                         rule = $"{ruleParts[0]} is between ({parts[3]}) and {ruleParts[^1]}";
        //                     }

        //                     rules[i1] = rule;
        //                     //Console.WriteLine($"Updated rule: {rule}");
        //                 }
        //                 else if (rule.EndsWith($"and {parts[0]}"))
        //                 {
        //                     //Console.WriteLine($"Updating rule: {rule}");
        //                     var ruleParts = rule.Split(' ');
        //                     if (ruleParts[3].StartsWith('(') && ruleParts[3].EndsWith(')'))
        //                     {
        //                         var xyleft = ruleParts[3][1..^1].Split(',');
        //                         var xl = xyleft[0].ToInt();
        //                         var yl = xyleft[1].ToInt();
        //                         var xyRight = parts[3].Split(',');
        //                         var xr = xyRight[0].ToInt();
        //                         var yr = xyRight[1].ToInt();

        //                         rule = $"{ruleParts[0]} is at {(xl + xr)/2},{(yl + yr)/2}";
        //                         restart = true;
        //                     }
        //                     else
        //                     {
        //                         rule = $"{ruleParts[0]} is between {ruleParts[3]} and ({parts[3]})";
        //                     }

        //                     rules[i1] = rule;
        //                     //Console.WriteLine($"Updated rule: {rule}");
        //                 }
        //             }
        //             rules.RemoveAt(i);
        //             if (restart)
        //             {
        //                 //Console.WriteLine("Restarting loop due to rule modification.");
        //                 i = rules.Count; // Restart the loop from the end after modification
        //             }
        //         }
        //     }

        //     return (0, 0);
        // }

        static (int x, int y) FindCoordinates(string[] rules, string id)
        {
            var rule = rules.First(r => r.StartsWith(id + " "));
            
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
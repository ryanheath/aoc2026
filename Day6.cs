static partial class Aoc2026
{
    public static void Day6()
    {
        var day = MethodBase.GetCurrentMethod()!.Name;

        ComputeExample(); Compute();

        void ComputeExample()
        {
            var input = 
                """
                7-8
                6-9,8
                1-4,6
                5-7,6,2
                9-2,4
                3-1
                8-3
                """.ToLines();
            Part1(input).Should().Be(6);
            Part2(input).Should().Be(0);
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be(1009);
            Part2(input).Should().Be(0);
        }

        int Part1(string[] lines)
        {
            var grid = ParseGrid(lines);
            var seen = new HashSet<int>();
            var tempSeen = new HashSet<int>();

            // find the four corners
            var cornerIds = grid.Where(kv => kv.Value.Count == 2).Select(kv => kv.Key).ToList();

            while (true)
            {
                // process the last four corners added to the list
                // move per corner towards the center
                var start = cornerIds.Count - 4;
                var end = cornerIds.Count;
                for (var i = start; i < end; i++)
                {
                    int cornerId = cornerIds[i];
                    var corner = grid[cornerId];

                    // get the sides that have not been seen yet
                    var sides = corner.Where(side => !seen.Contains(side));
                    var corner1 = grid[sides.First()];
                    var corner2 = grid[sides.Last()];

                    tempSeen.UnionWith(sides);

                    // find the common neighbor between the two sides
                    // which we have not seen yet
                    var common = corner1.First(neighbor => neighbor != cornerId && corner2.Contains(neighbor));

                    if (cornerIds.Contains(common))
                    {
                        // found the center
                        return common;
                    }
                    cornerIds.Add(common);
                }
                seen.UnionWith(tempSeen);
                tempSeen.Clear();
            }
        }
        int Part2(string[] lines) => 0;

        static Dictionary<int, HashSet<int>> ParseGrid(string[] lines)
        {
            var dict = new Dictionary<int, HashSet<int>>();
            foreach (var line in lines)
            {
                var parts = line.Split('-', ',');
                var id = parts[0].ToInt();

                var sides = GetSides(id);
                for (var i = 1; i < parts.Length; i++)
                {
                    var otherId = parts[i].ToInt();
                    sides.Add(otherId);
                    GetSides(otherId).Add(id);
                }
            }
            return dict;

            HashSet<int> GetSides(int id)
            {
                if (!dict.TryGetValue(id, out HashSet<int>? sides))
                {
                    dict[id] = sides = [];
                }

                return sides;
            }
        }
    }
}
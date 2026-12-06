static partial class Aoc2026
{
    public static void Day6()
    {
        var day = MethodBase.GetCurrentMethod()!.Name;

        ComputeExample(); Compute();

        void ComputeExample()
        {
            var input = ParseGrid(
                """
                7-8
                6-9,8
                1-4,6
                5-7,6,2
                9-2,4
                3-1
                8-3
                """.ToLines());
            Part1(input).Should().Be(6);
            Part2(input, 7, (11, 20), (10, 22), (12, 20)).Should().Be((12, 22));
        }

        void Compute()
        {
            var input = ParseGrid(File.ReadAllLines($"{day.ToLowerInvariant()}.txt"));
            Part1(input).Should().Be(1009);
            Part2(input, 2026, (47, 30), (29, 59), (56, 35)).Should().Be((32, 40));
        }

        int Part1(Dictionary<int, HashSet<int>> grid)
        {
            return FindTheCenterId(grid);
        }

        (int, int) Part2(Dictionary<int, HashSet<int>> grid, int targetId, (int x, int y) p1, (int x, int y) p2, (int x, int y) p3)
        {
            var centerId = FindTheCenterId(grid);

            Dictionary<int, (int x, int y)> positions = [];
            Dictionary<(int x, int y), int> positionIds = [];
            Queue<int> queue = new();

            // build the tree from the center outwards
            positions[centerId] = (0, 0); // place the center at the origin

            var centerNode = grid[centerId];

            // left and up nodes would be placed relative to the center
            var l = centerNode.First(); // just first
            var leftNode = grid[l];
            var t = 0;
            var lt = 0;
            // left and top share a corner
            foreach (var id in centerNode.Where(id => id != l))
            {
                var neighborNode = grid[id];
                lt = neighborNode.FirstOrDefault(x => x != centerId && leftNode.Contains(x), -1);
                if (lt != -1)
                {
                    t = id;
                    break;
                }
            }
            var topNode = grid[t];

            // right shares a corner with the top node
            var r = 0;
            var rt = 0;
            foreach (var id in centerNode.Where(id => id != l && id != t))
            {
                var neighborNode = grid[id];
                rt = neighborNode.FirstOrDefault(x => x != centerId && topNode.Contains(x), -1);
                if (rt != -1)
                {
                    r = id;
                    break;
                }
            }
            var rightNode = grid[r];

            // bottom shares a corner with the right
            var b = 0;
            var rb = 0;
            foreach (var id in centerNode.Where(id => id != l && id != t && id != r))
            {
                var neighborNode = grid[id];
                rb = neighborNode.FirstOrDefault(x => x != centerId && rightNode.Contains(x), -1);
                if (rb != -1)
                {
                    b = id;
                    break;
                }
            }
            var bottomNode = grid[b];

            // bottom shares a corner with the left node
            var lb = bottomNode.First(x => x != centerId && leftNode.Contains(x));

            var (x, y) = positions[centerId] = (0, 0);
            positions[l]  = (x - 1, y    );
            positions[lt] = (x - 1, y + 1);
            positions[t]  = (x    , y + 1);
            positions[rt] = (x + 1, y + 1);
            positions[r]  = (x + 1, y    );
            positions[rb] = (x + 1, y - 1);
            positions[b]  = (x    , y - 1);
            positions[lb] = (x - 1, y - 1);

            queue.Enqueue(l);
            queue.Enqueue(t);
            queue.Enqueue(r);
            queue.Enqueue(b);
            queue.Enqueue(lt);
            queue.Enqueue(rt);
            queue.Enqueue(rb);
            queue.Enqueue(lb);

            while (queue.TryDequeue(out var id))
            {
                if (positions.ContainsKey(targetId)
                    && positions.ContainsKey(1)
                    && positions.ContainsKey(2)
                    && positions.ContainsKey(3))
                {
                    break;
                }

                var (cx, cy) = positions[id];
                var neighbors = grid[id];
                l = t = r = b = -2;
                var unpositioned = false;

                foreach (var neighbor in neighbors)
                {
                    if (positions.TryGetValue(neighbor, out (int x, int y) value))
                    {
                        var (nx, ny) = value;
                        if (nx == cx - 1 && ny == cy    ) l = neighbor;
                        if (nx == cx     && ny == cy + 1) t = neighbor;
                        if (nx == cx + 1 && ny == cy    ) r = neighbor;
                        if (nx == cx     && ny == cy - 1) b = neighbor;
                    }
                    else
                    {
                        unpositioned = true;
                    }
                }

                if (unpositioned)
                {
                    foreach (var neighbor in neighbors)
                    {
                        if (!positions.ContainsKey(neighbor))
                        {
                            if (l == -2)
                            {
                                if (t != -2)
                                {
                                    var neighborNode = grid[neighbor];
                                    topNode = grid[t];
                                    lt = neighborNode.FirstOrDefault(x => x != id && topNode.Contains(x), -1);
                                    if (lt != -1)
                                    {
                                        positions[neighbor] = (cx - 1, cy);
                                        l = neighbor;
                                        positions[lt] = (cx - 1, cy + 1);
                                        queue.Enqueue(neighbor);
                                        queue.Enqueue(lt);
                                        continue;
                                    }
                                }
                                if (b != -2)
                                {
                                    var neighborNode = grid[neighbor];
                                    bottomNode = grid[b];
                                    lb = neighborNode.FirstOrDefault(x => x != id && bottomNode.Contains(x), -1);
                                    if (lb != -1)
                                    {
                                        positions[neighbor] = (cx - 1, cy);
                                        l = neighbor;
                                        positions[lb] = (cx - 1, cy - 1);
                                        queue.Enqueue(neighbor);
                                        queue.Enqueue(lb);
                                        continue;
                                    }
                                }
                            }
                            if (t == -2)
                            {
                                if (l != -2)
                                {
                                    var neighborNode = grid[neighbor];
                                    leftNode = grid[l];
                                    lt = neighborNode.FirstOrDefault(x => x != id && leftNode.Contains(x), -1);
                                    if (lt != -1)
                                    {
                                        positions[neighbor] = (cx, cy + 1);
                                        t = neighbor;
                                        positions[lt] = (cx - 1, cy + 1);
                                        queue.Enqueue(neighbor);
                                        queue.Enqueue(lt);
                                        continue;
                                    }
                                }
                                if (r != -2)
                                {
                                    var neighborNode = grid[neighbor];
                                    rightNode = grid[r];
                                    rt = neighborNode.FirstOrDefault(x => x != id && rightNode.Contains(x), -1);
                                    if (rt != -1)
                                    {
                                        positions[neighbor] = (cx, cy + 1);
                                        t = neighbor;
                                        positions[rt] = (cx + 1, cy + 1);
                                        queue.Enqueue(neighbor);
                                        queue.Enqueue(rt);
                                        continue;
                                    }
                                }
                            }
                            if (r == -2)
                            {
                                if (t != -2)
                                {
                                    var neighborNode = grid[neighbor];
                                    topNode = grid[t];
                                    rt = neighborNode.FirstOrDefault(x => x != id && topNode.Contains(x), -1);
                                    if (rt != -1)
                                    {
                                        positions[neighbor] = (cx + 1, cy);
                                        r = neighbor;
                                        positions[rt] = (cx + 1, cy + 1);
                                        queue.Enqueue(neighbor);
                                        queue.Enqueue(rt);
                                        continue;
                                    }
                                }
                                if (b != -2)
                                {
                                    var neighborNode = grid[neighbor];
                                    bottomNode = grid[b];
                                    rb = neighborNode.FirstOrDefault(x => x != id && bottomNode.Contains(x), -1);
                                    if (rb != -1)
                                    {
                                        positions[neighbor] = (cx + 1, cy);
                                        r = neighbor;
                                        positions[rb] = (cx + 1, cy - 1);
                                        queue.Enqueue(neighbor);
                                        queue.Enqueue(rb);
                                        continue;
                                    }
                                }
                            }
                            if (b == -2)
                            {
                                if (l != -2)
                                {
                                    var neighborNode = grid[neighbor];
                                    leftNode = grid[l];
                                    lb = neighborNode.FirstOrDefault(x => x != id && leftNode.Contains(x), -1);
                                    if (lb != -1)
                                    {
                                        positions[neighbor] = (cx, cy - 1);
                                        b = neighbor;
                                        positions[lb] = (cx - 1, cy - 1);
                                        queue.Enqueue(neighbor);
                                        queue.Enqueue(lb);
                                        continue;
                                    }
                                }
                                if (r != -2)
                                {
                                    var neighborNode = grid[neighbor];
                                    rightNode = grid[r];
                                    rb = neighborNode.FirstOrDefault(x => x != id && rightNode.Contains(x), -1);
                                    if (rb != -1)
                                    {
                                        positions[neighbor] = (cx, cy - 1);
                                        b = neighbor;
                                        positions[rb] = (cx + 1, cy - 1);
                                        queue.Enqueue(neighbor);
                                        queue.Enqueue(rb);
                                        continue;
                                    }
                                }
                            }
                            throw new UnreachableException("Unable to place neighbor");
                        }
                    }
                }
            }

            var (r1, r2, r3) = (positions[1], positions[2], positions[3]);

            var pos = positions[targetId];
            var rpos = FindPosition();

            (int x, int y) FindPosition()
            {
                for (var swap = 0; swap < 2; swap++)
                {
                    for (var signX = -1; signX <= 1; signX += 2)
                    {
                        for (var signY = -1; signY <= 1; signY += 2)
                        {
                            (int x, int y) Transform((int x, int y) point)
                            {
                                var dx = point.x - r1.x;
                                var dy = point.y - r1.y;
                                if (swap == 0) (dx, dy) = (dy, dx);
                                return (p1.x + signX * dx, p1.y + signY * dy);
                            }

                            if (Transform(r2) == p2 && Transform(r3) == p3)
                                return Transform(pos);
                        }
                    }
                }
                throw new UnreachableException("Known positions do not match the grid.");
            }

            return rpos;
        }

        static int FindTheCenterId(Dictionary<int, HashSet<int>> grid)
        {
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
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

            var positions = new Dictionary<int, (int x, int y)>();
            var queue = new Queue<int>();

            var centerNode = grid[centerId];

            var l = centerNode.First(); // just first
            centerNode.Remove(l);

            GetDirectionalNeighbor(l, out var lt, out var t);
            GetDirectionalNeighbor(t, out var rt, out var r);
            GetDirectionalNeighbor(r, out var rb, out var b);

            // bottom shares a corner with the left node
            var leftNode = grid[l];
            var lb = grid[b].First(x => x != centerId && leftNode.Contains(x));

            var (x, y) = positions[centerId] = (0, 0);
            positions[l]  = (x - 1, y    );
            positions[lt] = (x - 1, y + 1);
            positions[t]  = (x    , y + 1);
            positions[rt] = (x + 1, y + 1);
            positions[r]  = (x + 1, y    );
            positions[rb] = (x + 1, y - 1);
            positions[b]  = (x    , y - 1);
            positions[lb] = (x - 1, y - 1);

            queue.Enqueue(l); queue.Enqueue(t); queue.Enqueue(r); queue.Enqueue(b);
            queue.Enqueue(lt); queue.Enqueue(rt); queue.Enqueue(rb); queue.Enqueue(lb);

            while (queue.TryDequeue(out var id))
            {
                if (positions.ContainsKey(targetId)
                    && positions.ContainsKey(1)
                    && positions.ContainsKey(2)
                    && positions.ContainsKey(3))
                    break;

                var (cx, cy) = positions[id];
                var neighbors = grid[id];
                l = t = r = b = -2;
                var unpositioned = false;

                // determine l t r b
                foreach (var neighbor in neighbors)
                {
                    if (positions.TryGetValue(neighbor, out (int x, int y) value))
                    {
                        var (nx, ny) = value;
                        if (nx == cx - 1 && ny == cy) l = neighbor;
                        if (nx == cx && ny == cy + 1) t = neighbor;
                        if (nx == cx + 1 && ny == cy) r = neighbor;
                        if (nx == cx && ny == cy - 1) b = neighbor;
                    }
                    else
                    {
                        unpositioned = true;
                    }
                }

                if (!unpositioned) continue;

                foreach (var neighbor in neighbors)
                {
                    if (!positions.ContainsKey(neighbor))
                    {
                        if (FindNeighborPositions(neighbor, id, ref l, t, b, cx - 1, cy)) continue;
                        if (FindNeighborPositions(neighbor, id, ref t, l, r, cx, cy + 1)) continue;
                        if (FindNeighborPositions(neighbor, id, ref r, t, b, cx + 1, cy)) continue;
                        if (FindNeighborPositions(neighbor, id, ref b, r, l, cx, cy - 1)) continue;
                        throw new UnreachableException();
                    }
                }
            }

            return FindPosition(positions[targetId]);

            void GetDirectionalNeighbor(int l, out int lt, out int t)
            {
                var leftNode = grid[l];
                // left and top share a corner
                foreach (var id in centerNode)
                {
                    var neighborNode = grid[id];
                    lt = neighborNode.FirstOrDefault(x => x != centerId && leftNode.Contains(x), -1);
                    if (lt != -1)
                    {
                        t = id;
                        centerNode.Remove(t);
                        return;
                    }
                }
                lt = -1;
                t = -1;
            }

            bool FindNeighborPositions(int neighbor, int id, ref int lId, int tId, int bId, int cx, int cy)
            {
                if (lId == -2 && tId != -2 && FindNeighborPosition(tId, ref lId)) return true;
                if (lId == -2 && bId != -2 && FindNeighborPosition(bId, ref lId)) return true;
                return false;

                bool FindNeighborPosition(int tId, ref int lId)
                {
                    var neighborNode = grid[neighbor];
                    var topNode = grid[tId];
                    var lt = neighborNode.FirstOrDefault(x => x != id && topNode.Contains(x), -1);
                    if (lt != -1)
                    {
                        positions[neighbor] = (cx, cy);
                        lId = neighbor;
                        queue.Enqueue(neighbor);
                        return true;
                    }

                    return false;
                }
            }

            (int x, int y) FindPosition((int x, int y) pos)
            {
                var (r1, r2, r3) = (positions[1], positions[2], positions[3]);

                for (var swap = 0; swap < 2; swap++)
                for (var signX = -1; signX <= 1; signX += 2)
                for (var signY = -1; signY <= 1; signY += 2)
                    if (Transform(r2, swap, signX, signY) == p2 
                        && Transform(r3, swap, signX, signY) == p3)
                        return Transform(pos, swap, signX, signY);

                throw new UnreachableException();

                (int x, int y) Transform((int x, int y) point, int swap, int signX, int signY)
                {
                    var dx = point.x - r1.x;
                    var dy = point.y - r1.y;
                    if (swap == 0) (dx, dy) = (dy, dx);
                    return (p1.x + signX * dx, p1.y + signY * dy);
                }
            }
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
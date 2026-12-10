static partial class Aoc2026
{
    public static void Day10()
    {
        var day = MethodBase.GetCurrentMethod()!.Name;

        ComputeExample(); Compute();

        void ComputeExample()
        {
            var input = 
                """
                ###################
                #@#...#@....#@....#
                #.#.#.#.###.#.#####
                #...#.#.#.#.#.#...#
                #.#####.#.#.#.#.#.#
                #....S#...#S#...#S#
                ###################

                #########################
                #@..#.#@....#@..#.#@....#
                #.###.#.#####.#.#.#####.#
                #.....#.#...#.#.#.#.#...#
                #####.#.#.###.###.#.#.###
                #....S#....S#....S#....S#
                #########################

                #########################
                #@..#...#@....#.#@......#
                #.#.#.#.#.#####.#.#.#####
                #.#...#.#.#.....#.#.....#
                #.#######.#.###.#.#####.#
                #...#...#.#...#.#.#...#.#
                #.#.#.###.###.#.#.###.#.#
                #.#....S#.....#S#...#..S#
                #########################
                """.ToLines();
            Part1(input).Should().Be(48384);
            Part2(input).Should().Be(11424);
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be(45237104640L);
            Part2(input).Should().Be(949939200L);
        }

        long Part1(string[] lines)
        {
            var grids = ParseGrids(lines);

            var score = 1L;

            foreach (var grid in grids)
            {
                var y = 1;
                var gridy = grid[y];

                var x = gridy.IndexOf('@');
                var sum = 0L;
                while (x != -1)
                {
                    sum += FindShortestPath((y, x), grid);
                    var x1 = gridy.AsSpan(x + 1).IndexOf('@');
                    if (x1 == -1) break;
                    x = x1 + x + 1;
                }

                score *= sum;
            }
            
            return score;

            long FindShortestPath((int y, int x) robot, char[][] grid)
            {
                Queue<((int y, int x) pos, long dist)> queue = new();
                HashSet<(int y, int x)> visited = [];

                queue.Enqueue((robot, 0));
                visited.Add(robot);

                while (queue.TryDequeue(out var item))
                {
                    var (current, dist) = item;
                    var (cy, cx) = current;

                    if (grid[cy][cx] == 'S')
                        return dist;

                    Enqueue(cy - 1, cx, dist);
                    Enqueue(cy, cx + 1, dist);
                    Enqueue(cy + 1, cx, dist);
                    Enqueue(cy, cx - 1, dist);
                }

                throw new UnreachableException();

                void Enqueue(int ny, int nx, long dist)
                {
                    if (grid[ny][nx] != '#' && !visited.Contains((ny, nx)))
                    {
                        queue.Enqueue(((ny, nx), dist + 1));
                        visited.Add((ny, nx));
                    }
                }
            }
        }
        long Part2(string[] lines)
        {
            var grids = ParseGrids(lines);

            var score = 1L;

            foreach (var grid in grids)
            {
                var y = 1;
                var gridy = grid[y];

                var robots = new List<(int y, int x)>();
                var x = gridy.IndexOf('@');
                while (x != -1)
                {
                    robots.Add((y, x));
                    var x1 = gridy.AsSpan(x + 1).IndexOf('@');
                    if (x1 == -1) break;
                    x = x1 + x + 1;
                }

                score *= FindShortestPath(robots, grid);
            }
            
            return score;

            long FindShortestPath(List<(int y, int x)> robots, char[][] grid)
            {
                var bitsPerIndex = BitOperations.Log2((uint)(grid.Length * grid[0].Length - 1)) + 1;
                var stateBits = (long)bitsPerIndex * robots.Count;
                if (stateBits > 128)
                    throw new NotSupportedException($"Robot state requires {stateBits} bits; at most 128 are supported.");

                return stateBits <= 64
                    ? Search<ulong>(robots, grid)
                    : Search<UInt128>(robots, grid);
            }

            long Search<T>(List<(int y, int x)> robots, char[][] grid)
                where T : IBinaryInteger<T>
            {
                var nr = robots.Count;
                var stride = grid[0].Length;
                var gz = grid.Length * stride;
                var bitsPerIndex = BitOperations.Log2((uint)(gz - 1)) + 1;
                var indexMask = (T.One << bitsPerIndex) - T.One;
                var distanceToTarget = Enumerable.Repeat(int.MaxValue, gz).ToArray();
                var moves = new int[gz * 4];
                Queue<int> targetQueue = new();

                for (var index = 0; index < gz; index++)
                {
                    if (grid[index / stride][index % stride] == '#') continue;
                    SetMove(index, 0, index - 1);
                    SetMove(index, 1, index + stride);
                    SetMove(index, 2, index - stride);
                    SetMove(index, 3, index + 1);
                    if (grid[index / stride][index % stride] != 'S') continue;
                    distanceToTarget[index] = 0;
                    targetQueue.Enqueue(index);
                }

                while (targetQueue.TryDequeue(out var index))
                {
                    var nextDistance = distanceToTarget[index] + 1;
                    VisitTarget(index - stride, nextDistance);
                    VisitTarget(index + 1, nextDistance);
                    VisitTarget(index + stride, nextDistance);
                    VisitTarget(index - 1, nextDistance);
                }

                PriorityQueue<(T indices, long dist), (long estimate, long tieBreaker)> queue = new();
                Dictionary<T, long> bestDistances = [];
                var positions = new int[nr];
                var newPositions = new int[nr];

                var initialPositions = robots.Select(Index).ToArray();
                var initialIndices = EncodeState(initialPositions);
                var initialEstimate = Estimate(initialPositions);
                queue.Enqueue((initialIndices, 0), (initialEstimate, 0));
                bestDistances.Add(initialIndices, 0);

                while (queue.TryDequeue(out var items, out _))
                {
                    var (current, dist) = items;
                    if (bestDistances[current] != dist) continue;

                    DecodeState(current, positions);

                    if (Estimate(positions) == 0)
                        return dist;

                    for (var direction = 0; direction < 4; direction++)
                        Enqueue(positions, direction, dist);
                }

                throw new UnreachableException();

                T EncodeState(int[] indices)
                {
                    Array.Sort(indices);
                    var result = T.Zero;
                    foreach (var index in indices)
                    {
                        result = (result << bitsPerIndex) | T.CreateChecked(index);
                    }

                    return result;
                }
                void DecodeState(T indices, int[] positions)
                {
                    for (var i = nr - 1; i >= 0; i--)
                    {
                        positions[i] = int.CreateChecked(indices & indexMask);
                        indices >>= bitsPerIndex;
                    }
                }
                int Index((int y, int x) pos) => pos.y * stride + pos.x;

                long Estimate(int[] positions)
                {
                    long maxDistance = 0;
                    foreach (var pos in positions)
                    {
                        var distance = distanceToTarget[pos];
                        if (distance == int.MaxValue) return long.MaxValue;
                        maxDistance = Math.Max(maxDistance, distance);
                    }

                    return maxDistance;
                }

                void SetMove(int index, int direction, int next)
                {
                    moves[index * 4 + direction] = grid[next / stride][next % stride] == '#'
                        ? index
                        : next;
                }

                void VisitTarget(int index, int distance)
                {
                    if (grid[index / stride][index % stride] != '#' &&
                        distanceToTarget[index] == int.MaxValue)
                    {
                        distanceToTarget[index] = distance;
                        targetQueue.Enqueue(index);
                    }
                }

                void Enqueue(int[] positions, int direction, long dist)
                {
                    for (var i = 0; i < nr; i++)
                    {
                        newPositions[i] = moves[positions[i] * 4 + direction];
                    }

                    var newIndices = EncodeState(newPositions);
                    var newDistance = dist + 1;
                    if (bestDistances.TryGetValue(newIndices, out var previousDistance) &&
                        previousDistance <= newDistance)
                        return;

                    var estimate = Estimate(newPositions);
                    if (estimate == long.MaxValue) return;

                    bestDistances[newIndices] = newDistance;
                    queue.Enqueue(
                        (newIndices, newDistance),
                        (newDistance + estimate, -newDistance));
                }
            }
        }

        static List<char[][]> ParseGrids(string[] lines)
        {
            var grids = new List<char[][]>();

            foreach (var group in lines.GroupLines())
                grids.Add([.. group.Select(l => l.ToCharArray())]);

            return grids;
        }
    }
}
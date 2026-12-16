static partial class Aoc2026
{
    public static void Day12()
    {
        var day = MethodBase.GetCurrentMethod()!.Name;

        ComputeExample(); Compute();

        void ComputeExample()
        {
            var input = 
                """
                Room "T":

                92tt9
                2929t
                TTt2T
                ttt29
                99t9t

                ##.##
                ##..#
                ..#..
                #...#
                ##.##

                Room "t":

                t9tt9
                9t2tt
                t9t9t
                tt22t
                9tt29

                ##.##
                ##..#
                ..#..
                #..##
                ##.##

                Room "9":

                92229
                ttt9t
                t2ttt
                t9t29
                9tt9t

                ##.##
                ###.#
                ..#..
                #.###
                ##.##

                Room "2":

                92299
                222t2
                222t2
                9t222
                29229

                ##.##
                #..##
                ..#..
                ##..#
                ##.##
                """.ToLines();
            Part1(input).Should().Be(19472200);
            Part2(input).Should().Be(0);
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be(902990780103374L);
            Part2(input).Should().Be(0);
        }

        long Part1(string[] lines)
        {
            var rooms = ParseRooms(lines);
            var distances = rooms.ToDictionary(
                pair => pair.Key,
                pair => SummarizeMundane(pair.Value.mundane));
            var maxSize = rooms.Values.Max(room => room.recursive.Length);
            var stateDistances = new long[maxSize * maxSize * 4];
            PriorityQueue<int, long> queue = new();

            for (var expansion = 0; expansion < 9; expansion++)
            {
                distances = rooms.ToDictionary(
                    pair => pair.Key,
                    pair => Compose(pair.Value.recursive, distances, stateDistances, queue));
            }

            return distances['T'][2, 3];
        }

        long[,] SummarizeMundane(string[] grid)
        {
            var size = grid.Length;
            var result = new long[4, 4];

            for (var startSide = 0; startSide < 4; startSide++)
            {
                var cellDistances = Enumerable.Repeat(-1, size * size).ToArray();
                Queue<int> queue = [];

                for (var offset = 0; offset < size; offset++)
                {
                    var (y, x) = BoundaryCell(startSide, offset, size);
                    if (grid[y][x] != '.') continue;
                    var index = y * size + x;
                    cellDistances[index] = 0;
                    queue.Enqueue(index);
                }

                while (queue.TryDequeue(out var index))
                {
                    var y = index / size;
                    var x = index % size;
                    Visit(y - 1, x);
                    Visit(y + 1, x);
                    Visit(y, x - 1);
                    Visit(y, x + 1);

                    void Visit(int nextY, int nextX)
                    {
                        if (nextY < 0 || nextY >= size ||
                            nextX < 0 || nextX >= size ||
                            grid[nextY][nextX] != '.')
                            return;

                        var nextIndex = nextY * size + nextX;
                        if (cellDistances[nextIndex] != -1) return;
                        cellDistances[nextIndex] = cellDistances[index] + 1;
                        queue.Enqueue(nextIndex);
                    }
                }

                for (var endSide = 0; endSide < 4; endSide++)
                {
                    var shortest = long.MaxValue;
                    for (var offset = 0; offset < size; offset++)
                    {
                        var (y, x) = BoundaryCell(endSide, offset, size);
                        var distance = cellDistances[y * size + x];
                        if (distance >= 0) shortest = Math.Min(shortest, distance);
                    }
                    result[startSide, endSide] = shortest;
                }
            }

            return result;
        }

        long[,] Compose(
            string[] layout,
            Dictionary<char, long[,]> roomDistances,
            long[] stateDistances,
            PriorityQueue<int, long> queue)
        {
            var size = layout.Length;
            var result = new long[4, 4];
            for (var startSide = 0; startSide < 4; startSide++)
            for (var endSide = 0; endSide < 4; endSide++)
                result[startSide, endSide] = long.MaxValue;

            ReadOnlySpan<int> dy = [-1, 1, 0, 0];
            ReadOnlySpan<int> dx = [0, 0, -1, 1];
            ReadOnlySpan<int> opposite = [1, 0, 3, 2];

            for (var startSide = 0; startSide < 4; startSide++)
            {
                Array.Fill(stateDistances, long.MaxValue, 0, size * size * 4);
                queue.Clear();

                for (var offset = 0; offset < size; offset++)
                {
                    var (y, x) = BoundaryCell(startSide, offset, size);
                    var state = (y * size + x) * 4 + startSide;
                    stateDistances[state] = 0;
                    queue.Enqueue(state, 0);
                }

                while (queue.TryDequeue(out var state, out var distance))
                {
                    if (stateDistances[state] != distance) continue;
                    var cell = state / 4;
                    var entrySide = state % 4;
                    var y = cell / size;
                    var x = cell % size;
                    var childDistances = roomDistances[layout[y][x]];

                    for (var exitSide = 0; exitSide < 4; exitSide++)
                    {
                        var childDistance = childDistances[entrySide, exitSide];
                        if (childDistance == long.MaxValue) continue;

                        var nextY = y + dy[exitSide];
                        var nextX = x + dx[exitSide];
                        var nextDistance = distance + childDistance;

                        if (nextY < 0 || nextY >= size || nextX < 0 || nextX >= size)
                        {
                            result[startSide, exitSide] =
                                Math.Min(result[startSide, exitSide], nextDistance);
                            continue;
                        }

                        var nextState = (nextY * size + nextX) * 4 + opposite[exitSide];
                        nextDistance++;
                        if (stateDistances[nextState] <= nextDistance)
                            continue;
                        stateDistances[nextState] = nextDistance;
                        queue.Enqueue(nextState, nextDistance);
                    }
                }
            }

            return result;
        }

        long Part2(string[] lines) => 0;

        static Dictionary<char, (string[] recursive, string[] mundane)> ParseRooms(string[] groups)
        {
            var rooms = new Dictionary<char, (string[] recursive, string[] mundane)>();
            char? roomName = null;
            var recursive = new List<string>();
            var mundane = new List<string>();

            foreach (var lines in groups.GroupLines())
            {
                foreach (var line in lines)
                {
                    if (line.StartsWith("Room \"", StringComparison.Ordinal))
                    {
                        SaveRoom();
                        roomName = line[6];
                        recursive = [];
                        mundane = [];
                    }
                    else if (line.All(character => character is '#' or '.'))
                    {
                        mundane.Add(line);
                    }
                    else
                    {
                        recursive.Add(line);
                    }
                }
            }

            SaveRoom();
            return rooms;

            void SaveRoom()
            {
                if (roomName is not char name) return;
                if (recursive.Count == 0 || recursive.Count != mundane.Count ||
                    recursive.Any(row => row.Length != recursive.Count) ||
                    mundane.Any(row => row.Length != mundane.Count))
                    throw new FormatException($"Room '{name}' does not have matching square maps.");
                rooms.Add(name, ([.. recursive], [.. mundane]));
            }
        }

        static (int y, int x) BoundaryCell(int side, int offset, int size) => side switch
        {
            0 => (0, offset),
            1 => (size - 1, offset),
            2 => (offset, 0),
            3 => (offset, size - 1),
            _ => throw new ArgumentOutOfRangeException(nameof(side))
        };
    }
}

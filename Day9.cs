static partial class Aoc2026
{
    public static void Day9()
    {
        var day = MethodBase.GetCurrentMethod()!.Name;

        ComputeExample(); Compute();

        void ComputeExample()
        {
            var input = 
                """
                F-7
                |#|
                L-J
                """.ToLines();
            Part1(input).Should().Be(50104);
            input = 
                """
                ...#..
                ......
                F...F.
                L..7..
                ......
                ...#..
                """.ToLines();
            Part1(input).Should().Be(290521);
            input = 
                """
                ..........
                .|.F..|...
                ..|....-..
                ...L.F-..J
                L...#...-.
                .....-...|
                ..7#L..|..
                |.........
                ..||..-.-.
                ..........
                """.ToLines();
            Part1(input).Should().Be(1853455);
            Part2(input).Should().Be(2663193);
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be(8055225925L);
            Part2(input).Should().Be(8748049684L);
        }

        long Part1(string[] lines)
        {
            var grid = CreateGrid(lines);
            var h = grid.Length - 2;
            var w = grid[0].Length - 2;

            var stride = w + 2;
            var pending = new Queue<int>((h + 2) * stride);
            var queued = new bool[(h + 2) * stride];

            for (var y = 1; y <= h; y++)
                for (var x = 1; x <= w; x++)
                    Enqueue(y, x);

            while (pending.TryDequeue(out var i))
            {
                var y = i / stride;
                var x = i % stride;
                queued[i] = false;

                var c = grid[y][x];
                if (c != '.') continue;
                var l = grid[y][x - 1];
                var t = grid[y - 1][x];
                var r = grid[y][x + 1];
                var b = grid[y + 1][x];

                grid[y][x] = (l, t, r, b) switch
                {
                    ('J' or '7' or '|' or '#' or '.',
                     'J' or 'L' or '-' or '#' or '.',
                     'J' or '7' or '-',
                     'J' or 'L' or '|') => 'F',

                    ('J' or '7' or '|' or '#',
                     'J' or 'L' or '-' or '#',
                     'J' or '7' or '-' or '.',
                     'J' or 'L' or '|' or '.') => 'F',

                    ('F' or 'L' or '-',
                     'L' or 'J' or '-' or '#' or '.',
                     'F' or 'L' or '|' or '#' or '.',
                     'J' or 'L' or '|') => '7',

                    ('F' or 'L' or '-' or '.',
                     'L' or 'J' or '-' or '#',
                     'F' or 'L' or '|' or '#',
                     'J' or 'L' or '|' or '.') => '7',

                    ('7' or 'J' or '|' or '#' or '.',
                     'F' or '7' or '|',
                     '7' or 'J' or '-',
                     'F' or '7' or '-' or '#' or '.') => 'L',

                    ('7' or 'J' or '|' or '#',
                     'F' or '7' or '|' or '.',
                     '7' or 'J' or '-' or '.',
                     'F' or '7' or '-' or '#') => 'L',

                    ('F' or 'L' or '-',
                     '7' or 'F' or '|',
                     'F' or 'L' or '|' or '#' or '.',
                     'F' or '7' or '-' or '#' or '.') => 'J',

                    ('F' or 'L' or '-' or '.',
                     '7' or 'F' or '|' or '.',
                     'F' or 'L' or '|' or '#',
                     'F' or '7' or '-' or '#') => 'J',

                    ('#' or '7' or 'J' or '|' or '.',
                     '7' or 'F' or '|',
                     '#' or 'F' or 'L' or '|' or '.',
                     'L' or 'J' or '|') => '|',

                    ('#' or '7' or 'J' or '|',
                     '7' or 'F' or '|' or '.',
                     '#' or 'F' or 'L' or '|',
                     'L' or 'J' or '|' or '.') => '|',

                    ('F' or 'L' or '-',
                     '#' or 'L' or 'J' or '-' or '.',
                     '7' or 'J' or '-',
                     '#' or 'F' or '7' or '-' or '.') => '-',

                    ('F' or 'L' or '-' or '.',
                     '#' or 'L' or 'J' or '-',
                     '7' or 'J' or '-' or '.',
                     '#' or 'F' or '7' or '-') => '-',

                    _ => grid[y][x]
                };

                if (grid[y][x] != c)
                {
                    Enqueue(y, x - 1);
                    Enqueue(y - 1, x);
                    Enqueue(y, x + 1);
                    Enqueue(y + 1, x);
                }
            }

            return GetMicroseconds(grid);

            void Enqueue(int y, int x)
            {
                var i = y * stride + x;
                if (grid[y][x] == '.' && !queued[i])
                {
                    queued[i] = true;
                    pending.Enqueue(i);
                }
            }
        }

        long Part2(string[] lines)
        {
            var grid = CreateGrid(lines);
            var stride = grid[0].Length;
            var length = grid.Length * stride;
            // Shape lookup indexed by the north, east, south, and west edge bits.
            int[] offsets = [-stride, 1, stride, -1];
            const string shapes = "   L |F  J- 7";
            var possible = new int[length];
            var required = new int[length];
            var parent = new int[length];
            var size = new int[length];
            var cells = new List<int>();
            var pending = new Queue<int>();
            var changes = new List<(int Cell, int Direction, bool Connected, int MergedRoot)>();

            for (var y = 1; y < grid.Length - 1; y++)
                for (var x = 1; x < stride - 1; x++)
                {
                    if (grid[y][x] == '#') continue;
                    var i = y * stride + x;
                    cells.Add(i);
                    parent[i] = i;
                    size[i] = 1;
                    for (var d = 0; d < 4; d++)
                    {
                        var j = i + offsets[d];
                        if (grid[j / stride][j % stride] != '#') possible[i] |= 1 << d;
                    }
                    pending.Enqueue(i);
                }

            if (cells.Count == 0 || !ApplyClues() || !Search())
                throw new InvalidOperationException("The board cannot be repaired as a single circuit.");

            foreach (var i in cells)
                grid[i / stride][i % stride] = shapes[required[i]];
            return GetMicroseconds(grid);

            bool ApplyClues()
            {
                foreach (var i in cells)
                {
                    var c = grid[i / stride][i % stride];
                    if (c == '.') continue;
                    var mask = shapes.IndexOf(c);
                    if (mask < 0 || (possible[i] & mask) != mask) return false;
                    for (var d = 0; d < 4; d++)
                        if (!SetEdge(i, d, (mask & (1 << d)) != 0)) return false;
                }
                return true;
            }

            bool Search()
            {
                while (pending.TryDequeue(out var i))
                {
                    var used = System.Numerics.BitOperations.PopCount((uint)required[i]);
                    var available = System.Numerics.BitOperations.PopCount((uint)possible[i]);
                    if (used > 2 || available < 2) return false;
                    if (used != 2 && available != 2) continue;
                    var undecided = possible[i] ^ required[i];
                    for (var d = 0; d < 4; d++)
                        if ((undecided & (1 << d)) != 0 && !SetEdge(i, d, available == 2)) return false;
                }

                var cell = -1;
                var best = 5;
                foreach (var i in cells)
                {
                    var count = System.Numerics.BitOperations.PopCount((uint)(possible[i] ^ required[i]));
                    if (count == 0 || count >= best) continue;
                    cell = i;
                    best = count;
                    if (best == 2) break;
                }
                if (cell == -1) return true;

                var direction = System.Numerics.BitOperations.TrailingZeroCount(possible[cell] ^ required[cell]);
                var checkpoint = changes.Count;
                if (SetEdge(cell, direction, true) && Search()) return true;
                RollBack(checkpoint);
                return SetEdge(cell, direction, false) && Search();
            }

            bool SetEdge(int i, int d, bool connect)
            {
                var bit = 1 << d;
                if ((required[i] & bit) != 0) return connect;
                if ((possible[i] & bit) == 0) return !connect;

                var j = i + offsets[d];
                var oppositeBit = 1 << (d ^ 2);
                var mergedRoot = -1;
                if (connect)
                {
                    var a = Root(i);
                    var b = Root(j);
                    // Joining two ends of the same path is only valid for the final edge.
                    if (a == b && size[a] != cells.Count) return false;
                    if (a != b)
                    {
                        if (size[a] < size[b]) (a, b) = (b, a);
                        parent[b] = a;
                        size[a] += size[b];
                        mergedRoot = b;
                    }
                    required[i] |= bit;
                    required[j] |= oppositeBit;
                }
                else
                {
                    possible[i] ^= bit;
                    possible[j] ^= oppositeBit;
                }
                changes.Add((i, d, connect, mergedRoot));
                pending.Enqueue(i);
                pending.Enqueue(j);
                return true;
            }

            int Root(int i)
            {
                while (parent[i] != i) i = parent[i];
                return i;
            }

            void RollBack(int checkpoint)
            {
                pending.Clear();
                for (var k = changes.Count - 1; k >= checkpoint; k--)
                {
                    var (i, d, connected, mergedRoot) = changes[k];
                    var j = i + offsets[d];
                    if (connected)
                    {
                        required[i] ^= 1 << d;
                        required[j] ^= 1 << (d ^ 2);
                        if (mergedRoot >= 0)
                        {
                            size[parent[mergedRoot]] -= size[mergedRoot];
                            parent[mergedRoot] = mergedRoot;
                        }
                    }
                    else
                    {
                        possible[i] |= 1 << d;
                        possible[j] |= 1 << (d ^ 2);
                    }
                }
                changes.RemoveRange(checkpoint, changes.Count - checkpoint);
            }
        }

        static char[][] CreateGrid(string[] lines)
        {
            // enlarge grid with rectangle of #
            var h = lines.Length;
            var w = lines[0].Length;
            var grid = new char[h + 2][];
            for (var i = 0; i < h; i++)
            {
                grid[i + 1] = new char[w + 2];
                grid[i + 1][0] = '#';
                Array.Copy(lines[i].ToCharArray(), 0, grid[i + 1], 1, w);
                grid[i + 1][^1] = '#';
            }
            grid[0] = new string('#', grid[1].Length).ToCharArray();
            grid[^1] = new string('#', grid[1].Length).ToCharArray();

            return grid;
        }

        static long GetMicroseconds(char[][] grid)
        {
            var h = grid.Length - 2;
            var w = grid[0].Length - 2;

            var total = 0L;
            for (var y = 1; y <= h; y++)
                for (var x = 1; x <= w; x++)
                {
                    total += grid[y][x] switch
                    {
                        '|' => 2,
                        '-' => 3,
                        'F' => 5,
                        '7' => 7,
                        'L' => 11,
                        'J' => 13,
                        _ => 0
                    } * (1 + (y - 1) + (x - 1) * 1000L);
                }

            return total;
        }
    }
}
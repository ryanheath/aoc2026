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
            Part2(input).Should().Be(0);
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be(8055225925L);
            Part2(input).Should().Be(0);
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

            return GetMilliseconds(grid);

            void Enqueue(int y, int x)
            {
                var i = y * stride + x;
                if (grid[y][x] == '.' && !queued[i])
                {
                    queued[i] = true;
                    pending.Enqueue(i);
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

            static long GetMilliseconds(char[][] grid)
            {
                var h = grid.Length - 2;
                var w = grid[0].Length - 2;

                var ms = 0L;
                for (var y = 1; y <= h; y++)
                    for (var x = 1; x <= w; x++)
                    {
                        ms += grid[y][x] switch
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

                return ms;
            }
        }
        int Part2(string[] lines) => 0;
    }
}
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
            Part2(input).Should().Be(0);
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be(45237104640L);
            Part2(input).Should().Be(0);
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
        long Part2(string[] lines) => 0;

        static List<char[][]> ParseGrids(string[] lines)
        {
            var grids = new List<char[][]>();

            foreach (var group in lines.GroupLines())
                grids.Add([.. group.Select(l => l.ToCharArray())]);

            return grids;
        }
    }
}
static partial class Aoc2026
{
    public static void Day3()
    {
        var day = MethodBase.GetCurrentMethod()!.Name;

        ComputeExample(); Compute();

        void ComputeExample()
        {
            var input = 
                """
                #...#
                .....
                .....
                .....
                #...#
                """.ToLines();
            Part1(input).Should().Be(1);
            input = 
                """
                .#..#
                .....
                .....
                .#..#
                .....
                """.ToLines();
            Part1(input).Should().Be(1);
            input = 
                """
                .....
                .....
                .##..
                .##..
                .....
                """.ToLines();
            Part1(input).Should().Be(1);
            input = 
                """
                #.###
                .##.#
                ##.##
                .#.#.
                .##.#
                """.ToLines();
            Part1(input).Should().Be(1);
            input = 
                """
                #..#
                .##.
                .##.
                #..#
                """.ToLines();
            Part1(input).Should().Be(2);
            input = 
                """
                #...#
                .....
                ..#.#
                .....
                #.#.#
                """.ToLines();
            Part1(input).Should().Be(2);
            input = 
                """
                #...#..
                .......
                ..#...#
                .......
                #...#..
                .......
                ..#...#
                """.ToLines();
            Part1(input).Should().Be(2);
            input = 
                """
                .##..
                .##.#
                .....
                #.##.
                ..##.
                """.ToLines();
            Part1(input).Should().Be(2);
            input = 
                """
                #.#.#
                .....
                #.#.#
                .....
                #.#.#
                """.ToLines();
            Part1(input).Should().Be(5);
            input = 
                """
                #####
                #####
                #####
                #####
                #####
                """.ToLines();
            Part1(input).Should().Be(30);
            Part2(input).Should().Be(0);
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be(294);
            Part2(input).Should().Be(0);
        }

        int Part1(string[] grid)
        {
            var squares = 0;

            var w = grid[0].Length;
            var h = grid.Length;
            var maxD = Math.Min(w, h);

            for (var y = 0; y < h - 1; y++)
            {
                var ymaxD = h - y;
                for (var x = 0; x < w - 1; x++)
                {
                    if (grid[y][x] != '#') continue;
                    var xmaxD = w - x;
                    var dmaxD = Math.Min(Math.Min(ymaxD, xmaxD), maxD);
                    for (var d = 1; d < dmaxD; d++)
                    {
                        if (grid[y    ][x + d] == '#' &&
                            grid[y + d][x    ] == '#' &&
                            grid[y + d][x + d] == '#')
                        {
                            squares++;
                        }
                    }
                }
            }

            return squares;
        }
        int Part2(string[] lines) => 0;
    }
}
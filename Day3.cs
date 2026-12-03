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

            input = 
                """
                #...#
                .....
                .....
                .....
                #...#
                """.ToLines();
            Part2(input).Should().Be(1);
            input = 
                """
                .#...
                ....#
                .....
                #....
                ...#.
                """.ToLines();
            Part2(input).Should().Be(1);
            input = 
                """
                ..#..
                .....
                #...#
                .....
                ..#..
                """.ToLines();
            Part2(input).Should().Be(1);
            input = 
                """
                ....#..
                .......
                #......
                .......
                ......#
                .......
                ..#....
                """.ToLines();
            Part2(input).Should().Be(1);
            input = 
                """
                #..#..#
                .......
                .......
                #..#..#
                .......
                .......
                #..#..#
                """.ToLines();
            Part2(input).Should().Be(6);
            input = 
                """
                ..#....
                ....#..
                .#....#
                ...#...
                #....#.
                ..#....
                ....#..
                """.ToLines();
            Part2(input).Should().Be(6);
            input = 
                """
                #.###
                .##.#
                ##.##
                .#.#.
                .##.#
                """.ToLines();
            Part2(input).Should().Be(5);
            input = 
                """
                #######
                #######
                #######
                #######
                #######
                #######
                #######
                """.ToLines();
            Part2(input).Should().Be(196);
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be(294);
            Part2(input).Should().Be(1317);
        }

        int Part1(string[] grid)
        {
            var squares = 0;

            var w = grid[0].Length;
            var h = grid.Length;

            for (var y = 0; y < h - 1; y++)
            {
                var ymaxD = h - y;
                for (var x = 0; x < w - 1; x++)
                {
                    if (grid[y][x] != '#') continue;
                    var xmaxD = w - x;
                    var dmaxD = Math.Min(ymaxD, xmaxD);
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
        int Part2(string[] grid)
        {
            var squares = 0;

            var w = grid[0].Length;
            var h = grid.Length;

            for (var y = 0; y < h - 1; y++)
            {
                var ymaxD = h - y - 1;
                for (var x = 0; x < w - 1; x++)
                {
                    if (grid[y][x] != '#') continue;
                    var xmaxD = w - x - 1;
                    // Maximum vertical distance for the current starting point
                    var dymaxD = Math.Min(x, ymaxD - 1);
                    for (var dy = 0; dy <= dymaxD; dy++)
                    {
                        // Maximum horizontal distance for the current starting point
                        var dxmaxD = Math.Min(xmaxD, ymaxD - dy);
                        for (var dx = 1; dx <= dxmaxD; dx++)
                        {
                            if (grid[y + dy][x + dx] == '#' &&
                                grid[y + dy + dx][x + dx - dy] == '#' &&
                                grid[y + dx][x - dy] == '#')
                            {
                                squares++;
                            }
                        }
                    }
                }
            }

            return squares;
        }
    }
}
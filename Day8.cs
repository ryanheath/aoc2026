static partial class Aoc2026
{
    public static void Day8()
    {
        var day = MethodBase.GetCurrentMethod()!.Name;

        ComputeExample(); Compute();

        void ComputeExample()
        {
            var input = 
                """
                Seed: abcde
                Password start: 60
                Password length: 8
                """.ToLines();
            Part1(input).Should().Be("dceacbed");
            Part2(input).Should().Be("edebcaac");
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be("mhsvkpmhfdvksdpm");
            Part2(input).Should().Be("vkpmshfdvkppdshf");
        }

        string Part1(string[] lines)
        {
            var seed = lines[0]["Seed: ".Length..];
            var start = lines[1]["Password start: ".Length..].ToInt();
            var length = lines[2]["Password length: ".Length..].ToInt();

            var buffer = new List<char>(2 * (start + length));
            buffer.AddRange(seed);

            for (var n = 1; buffer.Count < start + length; n++)
            {
                for (var i = n - 1; i >= 0; i--)
                {
                    buffer.Add(buffer[i + n - 1]);
                }
            }

            return new string([.. buffer.Skip(start - 1).Take(length)]);
        }

        string Part2(string[] lines)
        {
            var seed = lines[0]["Seed: ".Length..];
            var start = 100000000000000L + lines[1]["Password start: ".Length..].ToInt();
            var length = lines[2]["Password length: ".Length..].ToInt();

            var password = new char[length];
            for (var i = 0; i < length; i++)
            {
                password[i] = CharAt(start - 1 + i);
            }

            return new string(password);

            char CharAt(long index)
            {
                // calculate the index in the seed
                // for the given index in the expanded sequence
                // backtrack through the expansion to find the original seed index
                while (index >= seed.Length)
                {
                    var offset = index - seed.Length;
                    var target = offset + 1;
                    var (block, blockEnd) = BinarySearch(target);
                    var blockStart = blockEnd - block;
                    var blockOffset = offset - blockStart;
                    index = 2 * block - 2 - blockOffset;
                }

                return seed[(int)index];
            }

            (long Block, long BlockEnd) BinarySearch(long target)
            {
                long low = 1;
                long high = 1;
                var highTriangular = SumOfN(high);

                while (highTriangular < target)
                {
                    high *= 2;
                    highTriangular = SumOfN(high);
                }

                while (low < high)
                {
                    var middle = low + (high - low) / 2;
                    var middleTriangular = SumOfN(middle);
                    if (middleTriangular >= target)
                    {
                        high = middle;
                        highTriangular = middleTriangular;
                    }
                    else
                    {
                        low = middle + 1;
                    }
                }

                return (low, highTriangular);
            }
        }
    }
}
static partial class Aoc2026
{
    public static void Day4()
    {
        var day = MethodBase.GetCurrentMethod()!.Name;

        ComputeExample(); Compute();

        void ComputeExample()
        {
            var input = 
                """
                rgbrgbrgbr
                """.ToLines();
            Part1(input).Should().Be(3);
            input = 
                """
                ?rv
                """.ToLines();
            Part1(input).Should().Be(2);
            input = 
                """
                o??v???y
                """.ToLines();
            Part1(input).Should().Be(5);
            input = 
                """
                ??bg?v??
                """.ToLines();
            Part1(input).Should().Be(4);
            input = 
                """
                ??b?????
                """.ToLines();
            Part1(input).Should().Be(1);
            input = 
                """
                ???
                """.ToLines();
            Part1(input).Should().Be(1);

            input = 
                """
                rro??
                ?g
                ?g???
                ??r?????
                ??g?
                ??
                yy?v?o
                ???v
                b?g??
                ?y??v?or
                ????r?o
                ??
                ?????
                ?r??v?r
                """.ToLines();
            Part2(input).Should().Be(16);
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be(7918);
            Part2(input).Should().Be(1738);
        }

        int Part1(string[] barcodes) => barcodes.Sum(GetInstructions);
        int Part2(string[] lines) => GetInstructions(string.Join("", lines));

        static int GetInstructions(string barcode)
        {
            NextLength: for (var length = 1; length <= barcode.Length; length++)
            {
                for (var j = 0; j < length; j++)
                {
                    var expected = barcode[j];
                    for (var i = j + length; i < barcode.Length; i += length)
                    {
                        var current = barcode[i];
                        if (current == '?') continue;
                        if (expected == '?')
                        {
                            expected = current;
                            continue;
                        }

                        if (expected != current)
                        {
                            // not a match, try next length
                            continue NextLength;
                        }
                    }
                }

                return length;
            }

            throw new UnreachableException();
        }
    }
}
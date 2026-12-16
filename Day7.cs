static partial class Aoc2026
{
    public static void Day7()
    {
        var day = MethodBase.GetCurrentMethod()!.Name;

        ComputeExample(); Compute();

        void ComputeExample()
        {
            var input = 
                """
                A is at 10606,13707
                B is +17,-161 from A
                C is -91,+60 from D
                E is at 10379,13888
                G is +0,-0 from H
                SHOVEL is between F and C
                F is at 9960,13817
                D is between E and B
                """.ToLines();
            Part1(input).Should().Be((10185, 13797));
            Part2(input, "C").Should().Be((10410, 13777));
        }

        void Compute()
        {
            var input = File.ReadAllLines($"{day.ToLowerInvariant()}.txt");
            Part1(input).Should().Be((14770, 18422));
            Part2(input, "X").Should().Be((10783, 16349));
        }

        (int, int) Part1(string[] rules) => FindCoordinates(rules, "SHOVEL");
        (int, int) Part2(string[] rules, string id) => FindCoordinates1(rules, id);

        static (int x, int y) FindCoordinates1(string[] r, string id)
        {
            var rules = r;
            var ids = new HashSet<string>(StringComparer.Ordinal);
            var parsed = new List<string[]>();

            foreach (var rule in rules)
            {
                var parts = rule.Split(' ', ',');
                parsed.Add(parts);
                ids.Add(parts[0]);
                if (rule.Contains("between"))
                {
                    ids.Add(parts[3]);
                    ids.Add(parts[5]);
                }
                else if (rule.Contains("from"))
                {
                    ids.Add(parts[5]);
                }
            }

            if (!ids.Contains(id))
                throw new InvalidOperationException($"No coordinate rules found for {id}.");

            var indices = ids.Select((name, index) => (name, index))
                .ToDictionary(item => item.name, item => item.index, StringComparer.Ordinal);
            var matrix = new double[parsed.Count][];

            for (var i = 0; i < parsed.Count; i++)
            {
                var parts = parsed[i];
                var row = new double[ids.Count + 2];

                if (parts[2] == "at")
                {
                    row[indices[parts[0]]] = 1;
                    row[ids.Count] = parts[3].ToInt();
                    row[ids.Count + 1] = parts[4].ToInt();
                }
                else if (parts[4] == "from")
                {
                    row[indices[parts[0]]] += 1;
                    row[indices[parts[5]]] -= 1;
                    row[ids.Count] = parts[2].ToInt();
                    row[ids.Count + 1] = parts[3].ToInt();
                }
                else
                {
                    row[indices[parts[0]]] += 2;
                    row[indices[parts[3]]] -= 1;
                    row[indices[parts[5]]] -= 1;
                }

                matrix[i] = row;
            }

            return SolveCoordinates(matrix, ids.Count, indices[id]);

            static (int x, int y) SolveCoordinates(
                double[][] matrix,
                int variableCount,
                int targetIndex)
            {
                var pivotColumns = Enumerable.Repeat(-1, variableCount).ToArray();
                var pivotRow = 0;
                const double epsilon = 1e-9;

                for (var column = 0; column < variableCount && pivotRow < matrix.Length; column++)
                {
                    var selectedRow = pivotRow;
                    for (var row = pivotRow + 1; row < matrix.Length; row++)
                    {
                        if (Math.Abs(matrix[row][column]) > Math.Abs(matrix[selectedRow][column]))
                            selectedRow = row;
                    }

                    if (Math.Abs(matrix[selectedRow][column]) < epsilon) continue;

                    (matrix[pivotRow], matrix[selectedRow]) = (matrix[selectedRow], matrix[pivotRow]);
                    var pivot = matrix[pivotRow][column];
                    for (var c = column; c < variableCount + 2; c++)
                        matrix[pivotRow][c] /= pivot;

                    for (var row = 0; row < matrix.Length; row++)
                    {
                        if (row == pivotRow) continue;
                        var factor = matrix[row][column];
                        if (Math.Abs(factor) < epsilon) continue;
                        for (var c = column; c < variableCount + 2; c++)
                            matrix[row][c] -= factor * matrix[pivotRow][c];
                    }

                    pivotColumns[pivotRow] = column;
                    pivotRow++;
                }

                for (var row = pivotRow; row < matrix.Length; row++)
                {
                    if (matrix[row].Take(variableCount).All(value => Math.Abs(value) < epsilon)
                        && (Math.Abs(matrix[row][variableCount]) >= epsilon
                            || Math.Abs(matrix[row][variableCount + 1]) >= epsilon))
                        throw new InvalidOperationException("The coordinate rules are inconsistent.");
                }

                var targetRow = Array.IndexOf(pivotColumns, targetIndex);
                if (targetRow < 0)
                    throw new InvalidOperationException("The target coordinate is underdetermined.");

                var pivotSet = pivotColumns.Take(pivotRow).ToHashSet();
                for (var column = 0; column < variableCount; column++)
                {
                    if (!pivotSet.Contains(column) && Math.Abs(matrix[targetRow][column]) >= epsilon)
                        throw new InvalidOperationException("The target coordinate is underdetermined.");
                }

                return (ToCoordinate(matrix[targetRow][variableCount]),
                    ToCoordinate(matrix[targetRow][variableCount + 1]));

                static int ToCoordinate(double coordinate)
                {
                    var rounded = Math.Round(coordinate);
                    if (Math.Abs(coordinate - rounded) >= epsilon || rounded < int.MinValue || rounded > int.MaxValue)
                        throw new InvalidOperationException("The target coordinate is not an integer.");

                    return (int)rounded;
                }
            }
        }

        static (int x, int y) FindCoordinates(string[] rules, string id)
        {
            var rule = rules.First(r => r.StartsWith(id + " "));
            
            return rule.Split(' ', ',') switch
            {
                [_, "is", "at", var x, var y] => (x.ToInt(), y.ToInt()),

                [_, "is", var dx, var dy, "from", var origin] => IsFrom(dx.ToInt(), dy.ToInt(), origin),

                [_, "is", "between", var left, "and", var right] => IsBetween(left, right),

                _ => throw new UnreachableException()
            };

            (int , int) IsFrom(int dx, int dy, string origin)
            {
                var (x, y) = FindCoordinates(rules, origin);
                 return (x + dx, y + dy);
            }

            (int , int) IsBetween(string left, string right)
            {
                var (lx, ly) = FindCoordinates(rules, left);
                var (rx, ry) = FindCoordinates(rules, right);
                return ((lx + rx) / 2, (ly + ry) / 2);
            }
        }
    }
}
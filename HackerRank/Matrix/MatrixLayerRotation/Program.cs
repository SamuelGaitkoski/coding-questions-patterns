namespace CodingPatterns.HackerRank.Matrix.MatrixLayerRotation;

// The three HackerRank samples, a full-turn rotation (identity), a huge r,
// and a cross-check of both approaches on random matrices.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        int[][] M(params int[][] rows) => rows;
        int[][] fourByFour = M(new[] { 1, 2, 3, 4 }, new[] { 5, 6, 7, 8 }, new[] { 9, 10, 11, 12 }, new[] { 13, 14, 15, 16 });

        var cases = new (int[][] Matrix, int R, int[][] Expected)[]
        {
            (fourByFour, 2,
             M(new[] { 3, 4, 8, 12 }, new[] { 2, 11, 10, 16 }, new[] { 1, 7, 6, 15 }, new[] { 5, 9, 13, 14 })),
            (M(new[] { 1, 2, 3, 4 }, new[] { 7, 8, 9, 10 }, new[] { 13, 14, 15, 16 }, new[] { 19, 20, 21, 22 }, new[] { 25, 26, 27, 28 }), 7,
             M(new[] { 28, 27, 26, 25 }, new[] { 22, 9, 15, 19 }, new[] { 16, 8, 21, 13 }, new[] { 10, 14, 20, 7 }, new[] { 4, 3, 2, 1 })),
            (M(new[] { 1, 1 }, new[] { 1, 1 }), 3, M(new[] { 1, 1 }, new[] { 1, 1 })),
            (fourByFour, 12, fourByFour),                    // outer ring has 12 cells, inner 4: full turn
            (fourByFour, 1_000_000_010,                      // ≡ 2 (mod 12) and ≡ 2 (mod 4)
             M(new[] { 3, 4, 8, 12 }, new[] { 2, 11, 10, 16 }, new[] { 1, 7, 6, 15 }, new[] { 5, 9, 13, 14 })),
        };

        bool allPassed = true;
        foreach (var (matrix, r, expected) in cases)
        {
            int[][] shifted = solution.MatrixRotationIndexShift(matrix, r);
            int[][] stepped = solution.MatrixRotationStepByStep(matrix, r);
            bool pass = Same(shifted, expected) && Same(stepped, expected);
            allPassed &= pass;
            Console.WriteLine($"{matrix.Length}x{matrix[0].Length}, r={r}: {Show(shifted)} {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(23);
        bool randomPassed = true;
        for (int t = 0; t < 300; t++)
        {
            int half = rng.Next(1, 4);
            int m = 2 * half + rng.Next(0, 4), n = 2 * half + rng.Next(0, 4);
            if (System.Math.Min(m, n) % 2 != 0) continue;    // HackerRank guarantees min(m, n) is even
            int[][] matrix = Enumerable.Range(0, m).Select(_ => Enumerable.Range(0, n).Select(_ => rng.Next(100)).ToArray()).ToArray();
            int r = rng.Next(1, 1000);
            randomPassed &= Same(solution.MatrixRotationIndexShift(matrix, r), solution.MatrixRotationStepByStep(matrix, r));
        }
        allPassed &= randomPassed;
        Console.WriteLine($"Random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }

    private static bool Same(int[][] a, int[][] b) =>
        a.Length == b.Length && a.Zip(b).All(p => p.First.SequenceEqual(p.Second));

    private static string Show(int[][] m) => string.Join(" / ", m.Select(row => string.Join(" ", row)));
}

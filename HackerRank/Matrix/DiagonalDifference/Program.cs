namespace CodingPatterns.HackerRank.Matrix.DiagonalDifference;

// HackerRank sample, 1x1, an even-sized matrix, and a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[][] Arr, int Expected)[]
        {
            (new[] { new[] { 11, 2, 4 }, new[] { 4, 5, 6 }, new[] { 10, 8, -12 } }, 15),
            (new[] { new[] { 1, 2, 3 }, new[] { 4, 5, 6 }, new[] { 9, 8, 9 } }, 2),
            (new[] { new[] { 7 } }, 0),
            (new[] { new[] { 1, 2 }, new[] { 3, 4 } }, 0),          // (1+4) - (2+3)
        };

        bool allPassed = true;
        foreach (var (arr, expected) in cases)
        {
            int all = solution.DiagonalDifferenceAllCells(arr);
            int direct = solution.DiagonalDifferenceDirect(arr);
            bool pass = all == expected && direct == expected;
            allPassed &= pass;
            string label = string.Join(" / ", arr.Select(r => string.Join(" ", r)));
            Console.WriteLine($"[{label}] allCells={all} direct={direct} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(173);
        bool randomPassed = true;
        for (int t = 0; t < 500; t++)
        {
            int n = rng.Next(1, 10);
            int[][] arr = Enumerable.Range(0, n).Select(_ => Enumerable.Range(0, n).Select(_ => rng.Next(-100, 101)).ToArray()).ToArray();
            randomPassed &= solution.DiagonalDifferenceAllCells(arr) == solution.DiagonalDifferenceDirect(arr);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"500 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

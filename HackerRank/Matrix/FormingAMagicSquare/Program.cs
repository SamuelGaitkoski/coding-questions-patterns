namespace CodingPatterns.HackerRank.Matrix.FormingAMagicSquare;

// Both HackerRank samples, the statement's example, and an already-magic square.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[][] Input, int Expected)[]
        {
            (new[] { new[] { 4, 9, 2 }, new[] { 3, 5, 7 }, new[] { 8, 1, 5 } }, 1), // sample 0
            (new[] { new[] { 4, 8, 2 }, new[] { 4, 5, 7 }, new[] { 6, 1, 6 } }, 4), // sample 1
            (new[] { new[] { 5, 3, 4 }, new[] { 1, 5, 8 }, new[] { 6, 4, 2 } }, 7), // statement example
            (new[] { new[] { 8, 1, 6 }, new[] { 3, 5, 7 }, new[] { 4, 9, 2 } }, 0), // already magic
        };

        bool allPassed = true;
        foreach (var (input, expected) in cases)
        {
            string label = string.Join(" / ", input.Select(row => string.Join(" ", row)));

            int brute = solution.FormingMagicSquareBruteForce(input);
            int loShu = solution.FormingMagicSquareLoShu(input);
            bool pass = brute == expected && loShu == expected;
            allPassed &= pass;

            Console.WriteLine($"[{label}] brute={brute} loShu={loShu} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

namespace CodingPatterns.HackerRank.Math.PlusMinus;

// HackerRank samples, all zeros, and a repeating-decimal case (rounding).
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] Arr, string[] Expected)[]
        {
            (new[] { -4, 3, -9, 0, 4, 1 }, new[] { "0.500000", "0.333333", "0.166667" }),
            (new[] { 1, 1, 0, -1, -1 }, new[] { "0.400000", "0.400000", "0.200000" }),
            (new[] { 0, 0 }, new[] { "0.000000", "0.000000", "1.000000" }),
            (new[] { 5, 5, -5 }, new[] { "0.666667", "0.333333", "0.000000" }),    // 2/3 rounds up
        };

        bool allPassed = true;
        foreach (var (arr, expected) in cases)
        {
            string[] actual = solution.PlusMinus(arr);
            bool pass = actual.SequenceEqual(expected);
            allPassed &= pass;
            Console.WriteLine($"[{string.Join(",", arr)}] -> {string.Join(" ", actual)} {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

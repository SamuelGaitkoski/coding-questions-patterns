namespace CodingPatterns.HackerRank.Math.MiniMaxSum;

// HackerRank sample, all-equal values, values that overflow int, and a
// randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] Arr, long[] Expected)[]
        {
            (new[] { 1, 2, 3, 4, 5 }, new[] { 10L, 14L }),
            (new[] { 7, 69, 2, 221, 8974 }, new[] { 299L, 9271L }),
            (new[] { 5, 5, 5, 5, 5 }, new[] { 20L, 20L }),
            (new[] { 1_000_000_000, 1_000_000_000, 1_000_000_000, 1_000_000_000, 1 },
             new[] { 3_000_000_001L, 4_000_000_000L }),         // > int.MaxValue
        };

        bool allPassed = true;
        foreach (var (arr, expected) in cases)
        {
            long[] sorted = solution.MiniMaxSumSort(arr);
            long[] onePass = solution.MiniMaxSumOnePass(arr);
            bool pass = sorted.SequenceEqual(expected) && onePass.SequenceEqual(expected);
            allPassed &= pass;
            Console.WriteLine($"[{string.Join(",", arr)}] -> {onePass[0]} {onePass[1]} (expected {expected[0]} {expected[1]}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(103);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int[] arr = Enumerable.Range(0, rng.Next(2, 10)).Select(_ => rng.Next(1, int.MaxValue)).ToArray();
            randomPassed &= solution.MiniMaxSumSort(arr).SequenceEqual(solution.MiniMaxSumOnePass(arr));
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

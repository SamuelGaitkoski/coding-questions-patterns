namespace CodingPatterns.HackerRank.Sorting.BirthdayCakeCandles;

// HackerRank sample, all equal, the tallest first/last, and a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] Candles, int Expected)[]
        {
            (new[] { 3, 2, 1, 3 }, 2),
            (new[] { 4, 4, 1, 3 }, 2),
            (new[] { 7, 7, 7 }, 3),
            (new[] { 1, 2, 3, 9 }, 1),
            (new[] { 5 }, 1),
        };

        bool allPassed = true;
        foreach (var (candles, expected) in cases)
        {
            int sorted = solution.BirthdayCakeCandlesSort(candles);
            int onePass = solution.BirthdayCakeCandlesOnePass(candles);
            bool pass = sorted == expected && onePass == expected;
            allPassed &= pass;
            Console.WriteLine($"[{string.Join(",", candles)}] sort={sorted} onePass={onePass} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(151);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int[] candles = Enumerable.Range(0, rng.Next(1, 20)).Select(_ => rng.Next(1, 6)).ToArray();
            randomPassed &= solution.BirthdayCakeCandlesSort(candles) == solution.BirthdayCakeCandlesOnePass(candles);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

namespace CodingPatterns.HackerRank.Greedy.FairRations;

// HackerRank samples, already even, far-apart odd people, and a randomized
// cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] B, string Expected)[]
        {
            (new[] { 2, 3, 4, 5, 6 }, "4"),
            (new[] { 1, 2 }, "NO"),
            (new[] { 4, 2, 6 }, "0"),
            (new[] { 1, 2, 2, 2, 1 }, "8"),          // pair at distance 4
            (new[] { 1, 1, 1, 1 }, "4"),             // (0,1) and (2,3)
            (new[] { 3 }, "NO"),
        };

        bool allPassed = true;
        foreach (var (b, expected) in cases)
        {
            string sim = solution.FairRationsSimulate(b);
            string pairs = solution.FairRationsParityPairs(b);
            bool pass = sim == expected && pairs == expected;
            allPassed &= pass;
            Console.WriteLine($"[{string.Join(",", b)}] simulate={sim} parityPairs={pairs} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(191);
        bool randomPassed = true;
        for (int t = 0; t < 2000; t++)
        {
            int[] b = Enumerable.Range(0, rng.Next(1, 20)).Select(_ => rng.Next(1, 10)).ToArray();
            randomPassed &= solution.FairRationsSimulate(b) == solution.FairRationsParityPairs(b);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"2000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

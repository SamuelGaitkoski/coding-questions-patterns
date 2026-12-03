namespace CodingPatterns.HackerRank.HashMap.DivisibleSumPairs;

// HackerRank sample, remainder-0 pairs, k = 1, and a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int K, int[] Ar, int Expected)[]
        {
            (3, new[] { 1, 3, 2, 6, 1, 2 }, 5),
            (5, new[] { 1, 2, 3, 4, 5, 6 }, 3),      // 1+4, 2+3, 4+6
            (2, new[] { 2, 4, 6 }, 3),               // all remainder 0
            (1, new[] { 7, 8, 9, 10 }, 6),           // every pair
            (4, new[] { 5 }, 0),
        };

        bool allPassed = true;
        foreach (var (k, ar, expected) in cases)
        {
            int brute = solution.DivisibleSumPairsBruteForce(k, ar);
            int fast = solution.DivisibleSumPairsRemainders(k, ar);
            bool pass = brute == expected && fast == expected;
            allPassed &= pass;
            Console.WriteLine($"k={k} ar=[{string.Join(",", ar)}] brute={brute} remainders={fast} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(59);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int k = rng.Next(1, 12);
            int[] ar = Enumerable.Range(0, rng.Next(1, 25)).Select(_ => rng.Next(1, 100)).ToArray();
            randomPassed &= solution.DivisibleSumPairsBruteForce(k, ar) == solution.DivisibleSumPairsRemainders(k, ar);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

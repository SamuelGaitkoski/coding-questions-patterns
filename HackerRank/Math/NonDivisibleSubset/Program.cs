namespace CodingPatterns.HackerRank.Math.NonDivisibleSubset;

// HackerRank samples, k = 1 and an even-k self-pair case, plus a randomized
// cross-check of the remainder method against the brute force.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int K, int[] S, int Expected)[]
        {
            (3, new[] { 1, 7, 2, 4 }, 3),                                    // statement sample
            (4, new[] { 19, 10, 12, 10, 24, 25, 22 }, 3),                    // sample 0
            (7, new[] { 278, 576, 496, 727, 410, 124, 338, 149, 209, 702, 282, 718, 771, 575, 436 }, 11),
            (1, new[] { 1, 2, 3 }, 1),                                       // every sum divisible by 1
            (2, new[] { 1, 3, 5, 2 }, 2),                                    // r = k/2 bucket: keep one
        };

        bool allPassed = true;
        foreach (var (k, s, expected) in cases)
        {
            int brute = solution.NonDivisibleSubsetBruteForce(k, s);
            int fast = solution.NonDivisibleSubsetRemainders(k, s);
            bool pass = brute == expected && fast == expected;
            allPassed &= pass;
            Console.WriteLine($"k={k} s=[{string.Join(",", s)}] brute={brute} remainders={fast} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(7);
        bool randomPassed = true;
        for (int t = 0; t < 300; t++)
        {
            int k = rng.Next(1, 10);
            int[] s = Enumerable.Range(1, 40).OrderBy(_ => rng.Next()).Take(rng.Next(1, 13)).ToArray(); // distinct
            randomPassed &= solution.NonDivisibleSubsetBruteForce(k, s) == solution.NonDivisibleSubsetRemainders(k, s);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"300 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

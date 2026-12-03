namespace CodingPatterns.HackerRank.HashMap.PickingNumbers;

// HackerRank samples, a single value, all equal, and a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] A, int Expected)[]
        {
            (new[] { 4, 6, 5, 3, 3, 1 }, 3),
            (new[] { 1, 2, 2, 3, 1, 2 }, 5),
            (new[] { 1, 1, 1 }, 3),
            (new[] { 1, 3, 5, 7 }, 1),
            (new[] { 99, 98 }, 2),
        };

        bool allPassed = true;
        foreach (var (a, expected) in cases)
        {
            int brute = solution.PickingNumbersBruteForce(a);
            int fast = solution.PickingNumbersFrequency(a);
            bool pass = brute == expected && fast == expected;
            allPassed &= pass;
            Console.WriteLine($"[{string.Join(",", a)}] brute={brute} frequency={fast} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(67);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int[] a = Enumerable.Range(0, rng.Next(2, 30)).Select(_ => rng.Next(1, 100)).ToArray();
            randomPassed &= solution.PickingNumbersBruteForce(a) == solution.PickingNumbersFrequency(a);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

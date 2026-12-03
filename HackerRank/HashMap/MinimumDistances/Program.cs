namespace CodingPatterns.HackerRank.HashMap.MinimumDistances;

// HackerRank samples, no repeats, adjacent repeat, a value repeated three
// times, and a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] A, int Expected)[]
        {
            (new[] { 7, 1, 3, 4, 1, 7 }, 3),
            (new[] { 3, 2, 1, 2, 3 }, 2),
            (new[] { 1, 2, 3, 4, 10 }, -1),
            (new[] { 5, 5 }, 1),
            (new[] { 9, 1, 1, 9, 2, 3, 9 }, 1),
            (new[] { 4, 0, 0, 0, 4 }, 1),
            (new[] { 5, 0, 5, 5 }, 1),               // needs the LAST index, not the first
        };

        bool allPassed = true;
        foreach (var (a, expected) in cases)
        {
            int brute = solution.MinimumDistancesBruteForce(a);
            int fast = solution.MinimumDistancesLastSeen(a);
            bool pass = brute == expected && fast == expected;
            allPassed &= pass;
            Console.WriteLine($"[{string.Join(",", a)}] brute={brute} lastSeen={fast} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(73);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int[] a = Enumerable.Range(0, rng.Next(1, 25)).Select(_ => rng.Next(0, 15)).ToArray();
            randomPassed &= solution.MinimumDistancesBruteForce(a) == solution.MinimumDistancesLastSeen(a);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

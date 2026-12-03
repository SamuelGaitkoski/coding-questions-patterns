namespace CodingPatterns.HackerRank.Math.CircularArrayRotation;

// HackerRank sample, k = 0, k a multiple of n, a huge k, and a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] A, int K, int[] Queries, int[] Expected)[]
        {
            (new[] { 1, 2, 3 }, 2, new[] { 0, 1, 2 }, new[] { 2, 3, 1 }),
            (new[] { 3, 4, 5 }, 2, new[] { 1, 2 }, new[] { 5, 3 }),
            (new[] { 1, 2, 3 }, 0, new[] { 0, 2 }, new[] { 1, 3 }),
            (new[] { 1, 2, 3 }, 3, new[] { 0, 1, 2 }, new[] { 1, 2, 3 }),     // full lap
            (new[] { 1, 2, 3, 4 }, 100_001, new[] { 0, 3 }, new[] { 4, 3 }),  // 100001 % 4 = 1
        };

        bool allPassed = true;
        foreach (var (a, k, queries, expected) in cases)
        {
            int[] sim = solution.CircularArrayRotationSimulate(a, k, queries);
            int[] fast = solution.CircularArrayRotationIndex(a, k, queries);
            bool pass = sim.SequenceEqual(expected) && fast.SequenceEqual(expected);
            allPassed &= pass;
            Console.WriteLine($"a=[{string.Join(",", a)}] k={k} -> [{string.Join(",", fast)}] (expected [{string.Join(",", expected)}]) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(43);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int n = rng.Next(1, 10);
            int[] a = Enumerable.Range(0, n).Select(_ => rng.Next(100)).ToArray();
            int k = rng.Next(0, 50);
            int[] queries = Enumerable.Range(0, n).ToArray();
            randomPassed &= solution.CircularArrayRotationSimulate(a, k, queries).SequenceEqual(solution.CircularArrayRotationIndex(a, k, queries));
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

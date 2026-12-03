namespace CodingPatterns.HackerRank.Math.LarrysArray;

// HackerRank samples, already-sorted and reversed arrays, plus a randomized
// cross-check of parity against the rotation simulation.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] A, string Expected)[]
        {
            (new[] { 3, 1, 2 }, "YES"),
            (new[] { 1, 3, 4, 2 }, "YES"),
            (new[] { 1, 2, 3, 5, 4 }, "NO"),
            (new[] { 1, 6, 5, 2, 4, 3 }, "YES"),
            (new[] { 1, 2, 3, 4 }, "YES"),       // already sorted
            (new[] { 4, 3, 2, 1 }, "YES"),       // reversal of 4 = 2 swaps: even
            (new[] { 3, 2, 1 }, "NO"),           // reversal of 3 = 1 swap: odd
        };

        bool allPassed = true;
        foreach (var (a, expected) in cases)
        {
            string simulate = solution.LarrysArraySimulate(a);
            string parity = solution.LarrysArrayParity(a);
            bool pass = simulate == expected && parity == expected;
            allPassed &= pass;
            Console.WriteLine($"[{string.Join(" ", a)}] simulate={simulate} parity={parity} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(17);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int n = rng.Next(3, 12);
            int[] a = Enumerable.Range(1, n).OrderBy(_ => rng.Next()).ToArray();
            randomPassed &= solution.LarrysArraySimulate(a) == solution.LarrysArrayParity(a);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

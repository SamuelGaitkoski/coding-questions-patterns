namespace CodingPatterns.HackerRank.Math.BetweenTwoSets;

// HackerRank sample, a few hand-checked cases, and a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] A, int[] B, int Expected)[]
        {
            (new[] { 2, 4 }, new[] { 16, 32, 96 }, 3),     // 4, 8, 16
            (new[] { 2, 6 }, new[] { 24, 36 }, 2),         // 6, 12
            (new[] { 3, 4 }, new[] { 24, 48 }, 2),         // 12, 24
            (new[] { 1 }, new[] { 100 }, 9),               // all divisors of 100
            (new[] { 3 }, new[] { 5 }, 0),                 // max(a) > min(b)
            (new[] { 2, 3 }, new[] { 10 }, 0),             // lcm 6 doesn't divide 10
        };

        bool allPassed = true;
        foreach (var (a, b, expected) in cases)
        {
            int brute = solution.GetTotalXBruteForce(a, b);
            int fast = solution.GetTotalXGcdLcm(a, b);
            bool pass = brute == expected && fast == expected;
            allPassed &= pass;
            Console.WriteLine($"a=[{string.Join(",", a)}] b=[{string.Join(",", b)}] brute={brute} gcdLcm={fast} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(29);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int[] a = Enumerable.Range(0, rng.Next(1, 4)).Select(_ => rng.Next(1, 13)).ToArray();
            int[] b = Enumerable.Range(0, rng.Next(1, 4)).Select(_ => rng.Next(1, 101)).ToArray();
            randomPassed &= solution.GetTotalXBruteForce(a, b) == solution.GetTotalXGcdLcm(a, b);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

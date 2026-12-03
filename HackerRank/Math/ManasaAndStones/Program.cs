namespace CodingPatterns.HackerRank.Math.ManasaAndStones;

// HackerRank samples, a == b, a single stone, a > b, and a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int N, int A, int B, int[] Expected)[]
        {
            (3, 1, 2, new[] { 2, 3, 4 }),
            (4, 10, 100, new[] { 30, 120, 210, 300 }),
            (4, 5, 5, new[] { 15 }),
            (1, 3, 7, new[] { 0 }),
            (3, 7, 2, new[] { 4, 9, 14 }),       // a > b still ascending
        };

        bool allPassed = true;
        foreach (var (n, a, b, expected) in cases)
        {
            int[] sets = solution.StonesReachableSets(n, a, b);
            int[] fast = solution.StonesCountBigSteps(n, a, b);
            bool pass = sets.SequenceEqual(expected) && fast.SequenceEqual(expected);
            allPassed &= pass;
            Console.WriteLine($"n={n} a={a} b={b} -> [{string.Join(" ", fast)}] {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(53);
        bool randomPassed = true;
        for (int t = 0; t < 500; t++)
        {
            int n = rng.Next(1, 30), a = rng.Next(0, 20), b = rng.Next(0, 20);
            randomPassed &= solution.StonesReachableSets(n, a, b).SequenceEqual(solution.StonesCountBigSteps(n, a, b));
        }
        allPassed &= randomPassed;
        Console.WriteLine($"500 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

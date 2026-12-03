namespace CodingPatterns.HackerRank.Math.UtopianTree;

// HackerRank samples plus every n from 0 to 60 (the full constraint range).
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int N, long Expected)[]
        {
            (0, 1), (1, 2), (4, 7), (5, 14), (60, 2_147_483_647),
        };

        bool allPassed = true;
        foreach (var (n, expected) in cases)
        {
            long sim = solution.UtopianTreeSimulate(n);
            long bits = solution.UtopianTreeBits(n);
            bool pass = sim == expected && bits == expected;
            allPassed &= pass;
            Console.WriteLine($"n={n} simulate={sim} bits={bits} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        bool sweepPassed = Enumerable.Range(0, 61).All(n => solution.UtopianTreeSimulate(n) == solution.UtopianTreeBits(n));
        allPassed &= sweepPassed;
        Console.WriteLine($"n = 0..60 cross-check {(sweepPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

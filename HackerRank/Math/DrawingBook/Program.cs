namespace CodingPatterns.HackerRank.Math.DrawingBook;

// HackerRank samples, first/last page, odd vs even page counts, and an
// exhaustive cross-check for n <= 60.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int N, int P, int Expected)[]
        {
            (6, 2, 1),
            (5, 4, 0),
            (6, 5, 1),      // even n: page 6 is alone on the last spread
            (1, 1, 0),
            (10, 10, 0),
            (7, 4, 1),
        };

        bool allPassed = true;
        foreach (var (n, p, expected) in cases)
        {
            int sim = solution.PageCountSimulate(n, p);
            int formula = solution.PageCountFormula(n, p);
            bool pass = sim == expected && formula == expected;
            allPassed &= pass;
            Console.WriteLine($"n={n} p={p} simulate={sim} formula={formula} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        bool sweepPassed = true;
        for (int n = 1; n <= 60; n++)
            for (int p = 1; p <= n; p++)
                sweepPassed &= solution.PageCountSimulate(n, p) == solution.PageCountFormula(n, p);
        allPassed &= sweepPassed;
        Console.WriteLine($"Exhaustive n<=60 cross-check {(sweepPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

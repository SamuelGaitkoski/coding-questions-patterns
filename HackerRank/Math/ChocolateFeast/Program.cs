namespace CodingPatterns.HackerRank.Math.ChocolateFeast;

// HackerRank samples, can't afford anything, chain of trades, and an
// exhaustive cross-check over small inputs.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int N, int C, int M, int Expected)[]
        {
            (10, 2, 5, 6),
            (12, 4, 4, 3),
            (6, 2, 2, 5),
            (15, 3, 2, 9),     // 5 bars -> trades 2+1+1 = 4 more
            (1, 2, 2, 0),      // can't afford one bar
        };

        bool allPassed = true;
        foreach (var (n, c, m, expected) in cases)
        {
            int sim = solution.ChocolateFeastSimulate(n, c, m);
            int formula = solution.ChocolateFeastFormula(n, c, m);
            bool pass = sim == expected && formula == expected;
            allPassed &= pass;
            Console.WriteLine($"n={n} c={c} m={m} simulate={sim} formula={formula} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        bool sweepPassed = true;
        for (int n = 0; n <= 60; n++)
            for (int c = 1; c <= 10; c++)
                for (int m = 2; m <= 10; m++)
                    sweepPassed &= solution.ChocolateFeastSimulate(n, c, m) == solution.ChocolateFeastFormula(n, c, m);
        allPassed &= sweepPassed;
        Console.WriteLine($"Exhaustive small-input cross-check {(sweepPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

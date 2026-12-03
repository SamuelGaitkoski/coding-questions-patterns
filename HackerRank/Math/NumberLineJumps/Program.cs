namespace CodingPatterns.HackerRank.Math.NumberLineJumps;

// HackerRank samples, equal speeds, overshooting, and an exhaustive cross-check
// over a small grid of inputs.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int X1, int V1, int X2, int V2, string Expected)[]
        {
            (0, 3, 4, 2, "YES"),
            (0, 2, 5, 3, "NO"),
            (0, 2, 4, 2, "NO"),            // same speed: gap never closes
            (0, 5, 3, 1, "NO"),            // gap 3, closes 4 per jump: overshoots
            (21, 6, 47, 3, "NO"),
            (43, 2, 70, 2, "NO"),
            (1, 4, 10, 1, "YES"),          // gap 9, closes 3 per jump
        };

        bool allPassed = true;
        foreach (var (x1, v1, x2, v2, expected) in cases)
        {
            string sim = solution.KangarooSimulate(x1, v1, x2, v2);
            string formula = solution.KangarooFormula(x1, v1, x2, v2);
            bool pass = sim == expected && formula == expected;
            allPassed &= pass;
            Console.WriteLine($"x1={x1} v1={v1} x2={x2} v2={v2} simulate={sim} formula={formula} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        bool sweepPassed = true;
        for (int x1 = 0; x1 < 15; x1++)
            for (int x2 = x1 + 1; x2 < 20; x2++)
                for (int v1 = 1; v1 < 10; v1++)
                    for (int v2 = 1; v2 < 10; v2++)
                        sweepPassed &= solution.KangarooSimulate(x1, v1, x2, v2) == solution.KangarooFormula(x1, v1, x2, v2);
        allPassed &= sweepPassed;
        Console.WriteLine($"Exhaustive small-input cross-check {(sweepPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

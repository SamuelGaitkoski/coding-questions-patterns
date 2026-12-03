namespace CodingPatterns.HackerRank.Math.HalloweenSale;

// HackerRank samples, p == m (no discount phase), can't afford the first game,
// and a randomized cross-check against the simulation.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int P, int D, int M, int S, int Expected)[]
        {
            (20, 3, 6, 80, 6),
            (20, 3, 6, 85, 7),
            (100, 19, 1, 180, 1),
            (16, 2, 1, 9981, 9917),
            (5, 2, 5, 23, 4),          // p == m: every game costs 5
            (20, 3, 6, 19, 0),         // can't afford the first game
        };

        bool allPassed = true;
        foreach (var (p, d, m, s, expected) in cases)
        {
            int sim = solution.HowManyGamesSimulate(p, d, m, s);
            int series = solution.HowManyGamesSeries(p, d, m, s);
            bool pass = sim == expected && series == expected;
            allPassed &= pass;
            Console.WriteLine($"p={p} d={d} m={m} s={s} simulate={sim} series={series} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(47);
        bool randomPassed = true;
        for (int t = 0; t < 3000; t++)
        {
            int m = rng.Next(1, 20), p = m + rng.Next(0, 80), d = rng.Next(1, 20), s = rng.Next(1, 2000);
            randomPassed &= solution.HowManyGamesSimulate(p, d, m, s) == solution.HowManyGamesSeries(p, d, m, s);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"3000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

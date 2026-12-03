namespace CodingPatterns.HackerRank.Math.SaveThePrisoner;

// HackerRank samples, multiple laps, the last seat (no "prisoner 0"), the max
// constraint values (modulo only), and a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int N, int M, int S, int Expected)[]
        {
            (5, 2, 1, 2),
            (5, 2, 2, 3),
            (7, 19, 2, 6),
            (3, 7, 3, 3),
            (4, 4, 1, 4),                                    // ends exactly on seat n
            (1_000_000_000, 1_000_000_000, 1_000_000_000, 999_999_999),
        };

        bool allPassed = true;
        foreach (var (n, m, s, expected) in cases)
        {
            int fast = solution.SaveThePrisonerModulo(n, m, s);
            bool pass = fast == expected;
            string sim = "skipped";
            if (m <= 10_000_000)
            {
                int v = solution.SaveThePrisonerSimulate(n, m, s);
                sim = v.ToString();
                pass &= v == expected;
            }
            allPassed &= pass;
            Console.WriteLine($"n={n} m={m} s={s} modulo={fast} simulate={sim} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(41);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int n = rng.Next(1, 20), m = rng.Next(1, 100), s = rng.Next(1, n + 1);
            randomPassed &= solution.SaveThePrisonerSimulate(n, m, s) == solution.SaveThePrisonerModulo(n, m, s);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

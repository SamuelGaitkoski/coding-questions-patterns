namespace CodingPatterns.HackerRank.Math.BeautifulDaysAtTheMovies;

// HackerRank sample, trailing zeros, k = 1, and a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int I, int J, int K, int Expected)[]
        {
            (20, 23, 6, 2),          // 20 and 22
            (1, 9, 5, 9),            // single digits reverse to themselves
            (100, 100, 99, 1),       // reverse(100) = 1, |100 - 1| = 99
            (10, 13, 1, 4),          // k = 1: every day
        };

        bool allPassed = true;
        foreach (var (i, j, k, expected) in cases)
        {
            int strings = solution.BeautifulDaysStrings(i, j, k);
            int arithmetic = solution.BeautifulDaysArithmetic(i, j, k);
            bool pass = strings == expected && arithmetic == expected;
            allPassed &= pass;
            Console.WriteLine($"[{i}, {j}] k={k} strings={strings} arithmetic={arithmetic} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(113);
        bool randomPassed = true;
        for (int t = 0; t < 500; t++)
        {
            int i = rng.Next(1, 2_000_000), j = i + rng.Next(0, 500), k = rng.Next(1, 50);
            randomPassed &= solution.BeautifulDaysStrings(i, j, k) == solution.BeautifulDaysArithmetic(i, j, k);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"500 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

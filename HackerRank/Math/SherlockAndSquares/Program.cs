namespace CodingPatterns.HackerRank.Math.SherlockAndSquares;

// HackerRank samples, single-number ranges, boundaries on exact squares, the
// full constraint range (roots method only), and a cross-check on small ranges.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int A, int B, int Expected)[]
        {
            (3, 9, 2),                    // 4, 9
            (17, 24, 0),
            (1, 1, 1),
            (24, 49, 3),                  // 25, 36, 49
            (35, 70, 3),                  // 36, 49, 64
            (1, 1_000_000_000, 31622),    // floor(sqrt 1e9)
        };

        bool allPassed = true;
        foreach (var (a, b, expected) in cases)
        {
            int fast = solution.SquaresByRoots(a, b);
            bool pass = fast == expected;
            string brute = "skipped";
            if (b - a <= 1_000_000)
            {
                int bruteValue = solution.SquaresBruteForce(a, b);
                brute = bruteValue.ToString();
                pass &= bruteValue == expected;
            }
            allPassed &= pass;
            Console.WriteLine($"[{a}, {b}] roots={fast} brute={brute} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(31);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int a = rng.Next(1, 5000), b = a + rng.Next(0, 3000);
            randomPassed &= solution.SquaresBruteForce(a, b) == solution.SquaresByRoots(a, b);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

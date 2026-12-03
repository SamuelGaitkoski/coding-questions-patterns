namespace CodingPatterns.HackerRank.SlidingWindow.SubarrayDivision;

// HackerRank samples, window longer than the array, window = whole array, and
// a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] S, int D, int M, int Expected)[]
        {
            (new[] { 1, 2, 1, 3, 2 }, 3, 2, 2),
            (new[] { 1, 1, 1, 1, 1, 1 }, 3, 2, 0),
            (new[] { 4 }, 4, 1, 1),
            (new[] { 2, 2 }, 4, 3, 0),             // m > n
            (new[] { 1, 2, 3 }, 6, 3, 1),          // the whole array
        };

        bool allPassed = true;
        foreach (var (s, d, m, expected) in cases)
        {
            int brute = solution.BirthdayBruteForce(s, d, m);
            int window = solution.BirthdaySlidingWindow(s, d, m);
            bool pass = brute == expected && window == expected;
            allPassed &= pass;
            Console.WriteLine($"s=[{string.Join(",", s)}] d={d} m={m} brute={brute} window={window} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(83);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int[] s = Enumerable.Range(0, rng.Next(1, 20)).Select(_ => rng.Next(1, 6)).ToArray();
            int m = rng.Next(1, 8), d = rng.Next(1, 20);
            randomPassed &= solution.BirthdayBruteForce(s, d, m) == solution.BirthdaySlidingWindow(s, d, m);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

namespace CodingPatterns.HackerRank.Math.RepeatedString;

// HackerRank samples (including n = 10^12), n shorter than s, no 'a' at all,
// and a randomized cross-check with small n.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (string S, long N, long Expected)[]
        {
            ("aba", 10, 7),
            ("a", 1_000_000_000_000, 1_000_000_000_000),
            ("abcac", 10, 4),
            ("aab", 2, 2),                 // n shorter than s
            ("b", 5, 0),
        };

        bool allPassed = true;
        foreach (var (s, n, expected) in cases)
        {
            long fast = solution.RepeatedStringCount(s, n);
            bool pass = fast == expected;
            string walk = "skipped";
            if (n <= 10_000_000)
            {
                long w = solution.RepeatedStringWalk(s, n);
                walk = w.ToString();
                pass &= w == expected;
            }
            allPassed &= pass;
            Console.WriteLine($"s=\"{s}\" n={n} count={fast} walk={walk} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(37);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            string s = new string(Enumerable.Range(0, rng.Next(1, 8)).Select(_ => "ab"[rng.Next(2)]).ToArray());
            long n = rng.Next(1, 100);
            randomPassed &= solution.RepeatedStringWalk(s, n) == solution.RepeatedStringCount(s, n);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

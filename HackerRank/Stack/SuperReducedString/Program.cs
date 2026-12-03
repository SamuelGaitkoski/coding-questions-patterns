namespace CodingPatterns.HackerRank.Stack.SuperReducedString;

// HackerRank samples, cascading deletions, nothing to delete, and a randomized
// cross-check on a two-letter alphabet (lots of pairs).
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (string S, string Expected)[]
        {
            ("aaabccddd", "abd"),
            ("aa", "Empty String"),
            ("baab", "Empty String"),      // removing "aa" exposes "bb"
            ("abba", "Empty String"),
            ("abc", "abc"),
            ("a", "a"),
        };

        bool allPassed = true;
        foreach (var (s, expected) in cases)
        {
            string rescan = solution.SuperReducedStringRescan(s);
            string stack = solution.SuperReducedStringStack(s);
            bool pass = rescan == expected && stack == expected;
            allPassed &= pass;
            Console.WriteLine($"\"{s}\" -> \"{stack}\" (rescan \"{rescan}\") {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(101);
        bool randomPassed = true;
        for (int t = 0; t < 2000; t++)
        {
            string s = new string(Enumerable.Range(0, rng.Next(1, 20)).Select(_ => "ab"[rng.Next(2)]).ToArray());
            randomPassed &= solution.SuperReducedStringRescan(s) == solution.SuperReducedStringStack(s);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"2000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

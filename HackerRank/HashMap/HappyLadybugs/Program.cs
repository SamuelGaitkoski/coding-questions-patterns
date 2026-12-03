namespace CodingPatterns.HackerRank.HashMap.HappyLadybugs;

// Both HackerRank sample sets (nine boards) plus a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (string B, string Expected)[]
        {
            ("RBY_YBR", "YES"), ("X_Y__X", "NO"), ("__", "YES"), ("B_RRBR", "YES"),
            ("AABBC", "NO"), ("AABBC_C", "YES"), ("_", "YES"), ("DD__FQ_QQF", "YES"), ("AABCBC", "NO"),
        };

        bool allPassed = true;
        foreach (var (b, expected) in cases)
        {
            string rescan = solution.HappyLadybugsRescan(b);
            string count = solution.HappyLadybugsCount(b);
            bool pass = rescan == expected && count == expected;
            allPassed &= pass;
            Console.WriteLine($"{b,-12} rescan={rescan} count={count} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(137);
        bool randomPassed = true;
        for (int t = 0; t < 2000; t++)
        {
            string b = new string(Enumerable.Range(0, rng.Next(1, 12)).Select(_ => "ABC_"[rng.Next(4)]).ToArray());
            randomPassed &= solution.HappyLadybugsRescan(b) == solution.HappyLadybugsCount(b);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"2000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

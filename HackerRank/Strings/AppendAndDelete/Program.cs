namespace CodingPatterns.HackerRank.Strings.AppendAndDelete;

using System.Collections.Generic;

// HackerRank samples, parity and empty-string edge cases, and a randomized
// check of BOTH approaches against an exhaustive search over actual strings.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (string S, string T, int K, string Expected)[]
        {
            ("hackerhappy", "hackerrank", 9, "Yes"),
            ("aba", "aba", 7, "Yes"),            // wipe 3, 1 no-op delete, rebuild 3
            ("ashley", "ash", 2, "No"),
            ("abc", "abd", 3, "No"),             // minimum 2, surplus 1 is odd
            ("abc", "abd", 4, "Yes"),            // surplus 2: one append+delete pair
            ("y", "yu", 2, "No"),                // minimum 1; k=2 is too small to wipe (needs 3)
            ("a", "b", 2, "Yes"),
        };

        bool allPassed = true;
        foreach (var (s, t, k, expected) in cases)
        {
            string keeps = solution.AppendAndDeleteTryKeeps(s, t, k);
            string formula = solution.AppendAndDeleteFormula(s, t, k);
            bool pass = keeps == expected && formula == expected;
            allPassed &= pass;
            Console.WriteLine($"s=\"{s}\" t=\"{t}\" k={k} tryKeeps={keeps} formula={formula} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(179);
        bool oraclePassed = true;
        for (int trial = 0; trial < 400; trial++)
        {
            string s = RandomWord(rng), t = RandomWord(rng);
            int k = rng.Next(0, 9);
            string truth = Reachable(s, t, k) ? "Yes" : "No";
            oraclePassed &= solution.AppendAndDeleteTryKeeps(s, t, k) == truth
                         && solution.AppendAndDeleteFormula(s, t, k) == truth;
        }
        allPassed &= oraclePassed;
        Console.WriteLine($"400 random checks vs exhaustive search {(oraclePassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }

    private static string RandomWord(Random rng) =>
        new string(Enumerable.Range(0, rng.Next(0, 4)).Select(_ => "ab"[rng.Next(2)]).ToArray());

    // Ground truth: apply every possible sequence of exactly k operations.
    private static bool Reachable(string s, string t, int k)
    {
        var states = new HashSet<string> { s };
        for (int step = 0; step < k; step++)
        {
            var next = new HashSet<string>();
            foreach (string cur in states)
            {
                next.Add(cur.Length == 0 ? cur : cur[..^1]);     // delete (no-op on empty)
                foreach (char ch in "ab")
                    if (cur.Length < 8) next.Add(cur + ch);       // append (cap keeps it finite)
            }
            states = next;
        }
        return states.Contains(t);
    }
}

namespace CodingPatterns.HackerRank.Matrix.TheGridSearch;

// Both HackerRank sample cases, a pattern that only matches across two
// separated rows, edge cases, and a randomized cross-check on binary grids
// (lots of near-matches, the brute force's worst case).
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (string[] G, string[] P, string Expected)[]
        {
            (new[] { "7283455864", "6731158619", "8988242643", "3830589324", "2229505813",
                     "5633845374", "6473530293", "7053106601", "0834282956", "4607924137" },
             new[] { "9505", "3845", "3530" }, "YES"),
            (new[] { "400453592126560", "114213133098692", "474386082879648", "522356951189169",
                     "887109450487496", "252802633388782", "502771484966748", "075975207693780",
                     "511799789562806", "404007454272504", "549043809916080", "962410809534811",
                     "445893523733475", "768705303214174", "650629270887160" },
             new[] { "99", "99" }, "NO"),
            (new[] { "123412", "561212", "123634", "781288" }, new[] { "12", "34" }, "YES"),
            (new[] { "1212", "0000", "3434" }, new[] { "12", "34" }, "NO"),   // rows exist, not adjacent
            (new[] { "000", "000" }, new[] { "000", "000" }, "YES"),          // pattern == grid
            (new[] { "12" }, new[] { "12", "12" }, "NO"),                    // pattern taller than grid
        };

        bool allPassed = true;
        foreach (var (g, p, expected) in cases)
        {
            string brute = solution.GridSearchBruteForce(g, p);
            string hash = solution.GridSearchRollingHash(g, p);
            bool pass = brute == expected && hash == expected;
            allPassed &= pass;
            Console.WriteLine($"{g.Length}x{g[0].Length} grid, {p.Length}x{p[0].Length} pattern: brute={brute} hash={hash} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(5);
        bool randomPassed = true;
        int yes = 0;
        for (int t = 0; t < 2000; t++)
        {
            int R = rng.Next(1, 7), C = rng.Next(1, 7), r = rng.Next(1, R + 1), c = rng.Next(1, C + 1);
            string Row(int len) => new string(Enumerable.Range(0, len).Select(_ => (char)('0' + rng.Next(0, 2))).ToArray());
            string[] g = Enumerable.Range(0, R).Select(_ => Row(C)).ToArray();
            string[] p = Enumerable.Range(0, r).Select(_ => Row(c)).ToArray();

            string brute = solution.GridSearchBruteForce(g, p);
            randomPassed &= brute == solution.GridSearchRollingHash(g, p);
            if (brute == "YES") yes++;
        }
        allPassed &= randomPassed;
        Console.WriteLine($"2000 random cross-checks ({yes} YES) {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

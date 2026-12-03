namespace CodingPatterns.HackerRank.Sorting.FlatlandSpaceStations;

// HackerRank samples, edge-only stations, unsorted input, and a randomized
// cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int N, int[] C, int Expected)[]
        {
            (5, new[] { 0, 4 }, 2),
            (6, new[] { 0, 1, 2, 4, 3, 5 }, 0),
            (20, new[] { 13, 1, 15, 7, 11 }, 4),       // unsorted; tail 15..19 gives 4
            (1, new[] { 0 }, 0),
            (10, new[] { 9 }, 9),                      // only station at the far end
        };

        bool allPassed = true;
        foreach (var (n, c, expected) in cases)
        {
            int brute = solution.FlatlandSpaceStationsBruteForce(n, c);
            int gaps = solution.FlatlandSpaceStationsGaps(n, c);
            bool pass = brute == expected && gaps == expected;
            allPassed &= pass;
            Console.WriteLine($"n={n} c=[{string.Join(",", c)}] brute={brute} gaps={gaps} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(149);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int n = rng.Next(1, 40);
            int[] c = Enumerable.Range(0, n).OrderBy(_ => rng.Next()).Take(rng.Next(1, n + 1)).ToArray();
            randomPassed &= solution.FlatlandSpaceStationsBruteForce(n, c) == solution.FlatlandSpaceStationsGaps(n, c);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

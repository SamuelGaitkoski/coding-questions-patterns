namespace CodingPatterns.HackerRank.Matrix.CavityMap;

// HackerRank samples, tiny grids (no interior), equal neighbours, and a
// randomized cross-check between the two approaches.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (string[] Grid, string[] Expected)[]
        {
            (new[] { "1112", "1912", "1892", "1234" }, new[] { "1112", "1X12", "18X2", "1234" }),
            (new[] { "989", "191", "111" }, new[] { "989", "1X1", "111" }),
            (new[] { "9" }, new[] { "9" }),                                  // no interior
            (new[] { "99", "99" }, new[] { "99", "99" }),
            (new[] { "111", "151", "115" }, new[] { "111", "1X1", "115" }),
            (new[] { "111", "155", "111" }, new[] { "111", "155", "111" }),  // equal neighbour: not a cavity
        };

        bool allPassed = true;
        foreach (var (grid, expected) in cases)
        {
            string[] inPlace = solution.CavityMapInPlace(grid);
            string[] readOnly = solution.CavityMapReadOnly(grid);
            bool pass = inPlace.SequenceEqual(expected) && readOnly.SequenceEqual(expected);
            allPassed &= pass;
            Console.WriteLine($"[{string.Join(" ", grid)}] -> [{string.Join(" ", readOnly)}] {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(271);
        bool randomPassed = true;
        for (int t = 0; t < 2000; t++)
        {
            int n = rng.Next(1, 9);
            string[] grid = Enumerable.Range(0, n)
                .Select(_ => new string(Enumerable.Range(0, n).Select(_ => (char)('0' + rng.Next(10))).ToArray()))
                .ToArray();
            randomPassed &= solution.CavityMapInPlace(grid).SequenceEqual(solution.CavityMapReadOnly(grid));
        }
        allPassed &= randomPassed;
        Console.WriteLine($"2000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

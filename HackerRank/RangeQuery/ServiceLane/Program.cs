namespace CodingPatterns.HackerRank.RangeQuery.ServiceLane;

// The HackerRank sample, single-segment queries, the whole lane, and a
// randomized cross-check of the sparse table against the scan.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        int[] width = { 2, 3, 1, 2, 3, 2, 3, 3 };
        var cases = new (int[][] Queries, int[] Expected)[]
        {
            (new[] { new[] { 0, 3 }, new[] { 4, 6 }, new[] { 6, 7 }, new[] { 3, 5 }, new[] { 0, 7 } }, new[] { 1, 2, 3, 2, 1 }),
            (new[] { new[] { 2, 2 }, new[] { 7, 7 } }, new[] { 1, 3 }),
        };

        bool allPassed = true;
        foreach (var (queries, expected) in cases)
        {
            int[] scan = solution.ServiceLaneScan(width, queries);
            int[] sparse = solution.ServiceLaneSparseTable(width, queries);
            bool pass = scan.SequenceEqual(expected) && sparse.SequenceEqual(expected);
            allPassed &= pass;
            string shown = string.Join(" ", queries.Select(q => $"[{q[0]},{q[1]}]"));
            Console.WriteLine($"{shown} -> [{string.Join(",", sparse)}] (expected [{string.Join(",", expected)}]) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(163);
        bool randomPassed = true;
        for (int t = 0; t < 500; t++)
        {
            int n = rng.Next(1, 50);
            int[] w = Enumerable.Range(0, n).Select(_ => rng.Next(1, 4)).ToArray();
            int[][] queries = Enumerable.Range(0, 30).Select(_ =>
            {
                int i = rng.Next(n), j = rng.Next(i, n);
                return new[] { i, j };
            }).ToArray();
            randomPassed &= solution.ServiceLaneScan(w, queries).SequenceEqual(solution.ServiceLaneSparseTable(w, queries));
        }
        allPassed &= randomPassed;
        Console.WriteLine($"500 random boards x 30 queries cross-check {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

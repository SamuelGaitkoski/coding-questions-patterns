namespace CodingPatterns.HackerRank.Matrix.QueensAttackII;

// HackerRank samples, a 1x1 board, a fully boxed-in queen, stacked obstacles,
// and a randomized cross-check of both approaches.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int N, int R, int C, int[][] Obstacles, int Expected)[]
        {
            (4, 4, 4, Array.Empty<int[]>(), 9),                                          // sample 0
            (5, 4, 3, new[] { new[] { 5, 5 }, new[] { 4, 2 }, new[] { 2, 3 } }, 10),      // sample 1
            (1, 1, 1, Array.Empty<int[]>(), 0),                                          // sample 2
            (3, 2, 2, new[] { new[] { 1, 1 }, new[] { 1, 2 }, new[] { 1, 3 }, new[] { 2, 1 },
                              new[] { 2, 3 }, new[] { 3, 1 }, new[] { 3, 2 }, new[] { 3, 3 } }, 0), // boxed in
            (5, 3, 3, new[] { new[] { 3, 5 }, new[] { 3, 5 }, new[] { 3, 4 } }, 14),     // 16 open, right ray cut by 2
        };

        bool allPassed = true;
        foreach (var (n, r, c, obstacles, expected) in cases)
        {
            int walk = solution.QueensAttackWalk(n, r, c, obstacles);
            int fast = solution.QueensAttackNearestObstacle(n, r, c, obstacles);
            bool pass = walk == expected && fast == expected;
            allPassed &= pass;
            Console.WriteLine($"n={n} queen=({r},{c}) obstacles={obstacles.Length} walk={walk} nearest={fast} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(3);
        bool randomPassed = true;
        for (int t = 0; t < 500; t++)
        {
            int n = rng.Next(1, 9);
            int r = rng.Next(1, n + 1), c = rng.Next(1, n + 1);
            int[][] obstacles = Enumerable.Range(0, rng.Next(0, 10))
                .Select(_ => new[] { rng.Next(1, n + 1), rng.Next(1, n + 1) })
                .Where(o => o[0] != r || o[1] != c)
                .ToArray();
            randomPassed &= solution.QueensAttackWalk(n, r, c, obstacles) == solution.QueensAttackNearestObstacle(n, r, c, obstacles);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"500 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

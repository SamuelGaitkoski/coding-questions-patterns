namespace CodingPatterns.HackerRank.Matrix.ThreeDSurfaceArea;

// HackerRank samples, a single tall stack, a flat 2x2 slab, a hole in the
// middle, and a randomized cross-check of both approaches.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[][] A, int Expected)[]
        {
            (new[] { new[] { 1 } }, 6),
            (new[] { new[] { 1, 3, 4 }, new[] { 2, 2, 3 }, new[] { 1, 2, 4 } }, 60),
            (new[] { new[] { 3 } }, 14),                                              // 2 + 4 · 3
            (new[] { new[] { 1, 1 }, new[] { 1, 1 } }, 16),                           // 2x2x1 box
            (new[] { new[] { 1, 1, 1 }, new[] { 1, 0, 1 }, new[] { 1, 1, 1 } }, 32),  // ring with a hole
        };

        bool allPassed = true;
        foreach (var (a, expected) in cases)
        {
            int perCube = solution.SurfaceAreaPerCube(a);
            int perStack = solution.SurfaceAreaPerStack(a);
            bool pass = perCube == expected && perStack == expected;
            allPassed &= pass;

            string label = string.Join(" / ", a.Select(row => string.Join(" ", row)));
            Console.WriteLine($"[{label}] perCube={perCube} perStack={perStack} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(13);
        bool randomPassed = true;
        for (int t = 0; t < 500; t++)
        {
            int h = rng.Next(1, 6), w = rng.Next(1, 6);
            int[][] a = Enumerable.Range(0, h).Select(_ => Enumerable.Range(0, w).Select(_ => rng.Next(0, 6)).ToArray()).ToArray();
            randomPassed &= solution.SurfaceAreaPerCube(a) == solution.SurfaceAreaPerStack(a);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"500 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

namespace CodingPatterns.HackerRank.Matrix.TheBombermanGame;

// The HackerRank sample (n = 3), the n = 1 / even-n shortcuts, a large n that
// only the cycle version can answer, and a cross-check against the full
// simulation for n = 1..30 on several grids.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        string[] sample = { ".......", "...O...", "....O..", ".......", "OO.....", "OO....." };
        string[] sampleAt3 = { "OOO.OOO", "OO...OO", "OOO...O", "..OO.OO", "...OOOO", "...OOOO" };
        string[] full = Enumerable.Repeat("OOOOOOO", 6).ToArray();

        var cases = new (int N, string[] Grid, string[] Expected)[]
        {
            (3, sample, sampleAt3),
            (1, sample, sample),
            (2, sample, full),
            (1_000_000_000, sample, full),     // even: full grid, never simulated
            (1_000_000_003, sample, sampleAt3), // 10^9 + 3 ≡ 3 (mod 4)
        };

        bool allPassed = true;
        foreach (var (n, grid, expected) in cases)
        {
            string[] cycle = solution.BomberManCycle(n, grid);
            bool pass = cycle.SequenceEqual(expected);
            if (n <= 50)                                   // simulation only for small n
                pass &= solution.BomberManSimulate(n, grid).SequenceEqual(expected);
            allPassed &= pass;
            Console.WriteLine($"n={n}: {string.Join(" ", cycle)} {(pass ? "PASS" : "FAIL")}");
        }

        string[][] grids =
        {
            sample,
            new[] { "O" },
            new[] { "." },
            new[] { "O.O", "...", "O.O" },
            new[] { "..O..", ".....", "O...O", "....." },
        };
        bool crossPassed = true;
        foreach (string[] g in grids)
            for (int n = 1; n <= 30; n++)
                crossPassed &= solution.BomberManSimulate(n, g).SequenceEqual(solution.BomberManCycle(n, g));
        allPassed &= crossPassed;
        Console.WriteLine($"Simulation vs cycle, n = 1..30 on {grids.Length} grids {(crossPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

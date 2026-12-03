namespace CodingPatterns.HackerRank.DynamicProgramming.JumpingOnTheClouds;

// HackerRank samples, all-safe clouds, two clouds, and a randomized cross-check
// on boards that always have a solution.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] C, int Expected)[]
        {
            (new[] { 0, 0, 1, 0, 0, 1, 0 }, 4),
            (new[] { 0, 0, 0, 0, 1, 0 }, 3),
            (new[] { 0, 0, 0, 0, 0, 0 }, 3),     // 0 -> 2 -> 4 -> 5
            (new[] { 0, 0 }, 1),
            (new[] { 0, 1, 0 }, 1),
        };

        bool allPassed = true;
        foreach (var (c, expected) in cases)
        {
            int dp = solution.JumpingOnCloudsDp(c);
            int greedy = solution.JumpingOnCloudsGreedy(c);
            bool pass = dp == expected && greedy == expected;
            allPassed &= pass;
            Console.WriteLine($"[{string.Join(",", c)}] dp={dp} greedy={greedy} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(157);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int n = rng.Next(2, 30);
            var c = new int[n];
            for (int i = 1; i < n - 1; i++)
                c[i] = c[i - 1] == 0 && rng.Next(3) == 0 ? 1 : 0;   // never two thunderclouds in a row
            randomPassed &= solution.JumpingOnCloudsDp(c) == solution.JumpingOnCloudsGreedy(c);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

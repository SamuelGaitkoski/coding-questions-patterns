namespace CodingPatterns.HackerRank.BinarySearch.ClimbingTheLeaderboard;

// Both HackerRank samples, a player below/above everyone, plus a randomized
// cross-check of all three approaches against each other.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] Ranked, int[] Player, int[] Expected)[]
        {
            (new[] { 100, 100, 50, 40, 40, 20, 10 }, new[] { 5, 25, 50, 120 }, new[] { 6, 4, 2, 1 }),
            (new[] { 100, 90, 90, 80, 75, 60 }, new[] { 50, 65, 77, 90, 102 }, new[] { 6, 5, 4, 2, 1 }),
            (new[] { 10 }, new[] { 1, 10, 11 }, new[] { 2, 1, 1 }),
            (new[] { 5, 5, 5 }, new[] { 4, 5 }, new[] { 2, 1 }),
        };

        bool allPassed = true;
        foreach (var (ranked, player, expected) in cases)
        {
            var results = new[]
            {
                solution.ClimbingLeaderboardBruteForce(ranked, player),
                solution.ClimbingLeaderboardBinarySearch(ranked, player),
                solution.ClimbingLeaderboardTwoPointers(ranked, player),
            };
            bool pass = results.All(r => r.SequenceEqual(expected));
            allPassed &= pass;

            Console.WriteLine($"ranked=[{string.Join(",", ranked)}] player=[{string.Join(",", player)}] -> " +
                              $"[{string.Join(",", results[2])}] (expected [{string.Join(",", expected)}]) {(pass ? "PASS" : "FAIL")}");
        }

        // Randomized cross-check: all three must agree.
        var rng = new Random(42);
        bool randomPassed = true;
        for (int t = 0; t < 500; t++)
        {
            int[] ranked = Enumerable.Range(0, rng.Next(1, 20)).Select(_ => rng.Next(0, 50)).OrderByDescending(x => x).ToArray();
            int[] player = Enumerable.Range(0, rng.Next(1, 20)).Select(_ => rng.Next(0, 60)).OrderBy(x => x).ToArray();

            int[] brute = solution.ClimbingLeaderboardBruteForce(ranked, player);
            randomPassed &= brute.SequenceEqual(solution.ClimbingLeaderboardBinarySearch(ranked, player))
                         && brute.SequenceEqual(solution.ClimbingLeaderboardTwoPointers(ranked, player));
        }
        allPassed &= randomPassed;
        Console.WriteLine($"500 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

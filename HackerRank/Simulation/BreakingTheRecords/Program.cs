namespace CodingPatterns.HackerRank.Simulation.BreakingTheRecords;

// HackerRank samples, a single game, and ties with the current record.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] Scores, int[] Expected)[]
        {
            (new[] { 10, 5, 20, 20, 4, 5, 2, 25, 1 }, new[] { 2, 4 }),
            (new[] { 3, 4, 21, 36, 10, 28, 35, 5, 24, 42 }, new[] { 4, 0 }),
            (new[] { 7 }, new[] { 0, 0 }),
            (new[] { 5, 5, 5 }, new[] { 0, 0 }),        // equalling a record isn't breaking it
        };

        bool allPassed = true;
        foreach (var (scores, expected) in cases)
        {
            int[] actual = solution.BreakingRecords(scores);
            bool pass = actual.SequenceEqual(expected);
            allPassed &= pass;
            Console.WriteLine($"[{string.Join(",", scores)}] -> {actual[0]} {actual[1]} (expected {expected[0]} {expected[1]}) {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

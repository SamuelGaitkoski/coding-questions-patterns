namespace CodingPatterns.HackerRank.Simulation.TheHurdleRace;

// HackerRank samples plus the exact-height boundary.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int K, int[] Height, int Expected)[]
        {
            (4, new[] { 1, 6, 3, 5, 2 }, 2),
            (7, new[] { 2, 5, 4, 5, 2 }, 0),
            (5, new[] { 5, 5 }, 0),            // exactly k high: no potion
            (1, new[] { 100 }, 99),
        };

        bool allPassed = true;
        foreach (var (k, height, expected) in cases)
        {
            int actual = solution.HurdleRace(k, height);
            bool pass = actual == expected;
            allPassed &= pass;
            Console.WriteLine($"k={k} height=[{string.Join(",", height)}] -> {actual} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

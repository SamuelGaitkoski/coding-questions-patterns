namespace CodingPatterns.HackerRank.Simulation.ViralAdvertising;

// HackerRank sample, the first few days worked out by hand, and n = 50.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int N, int Expected)[]
        {
            (1, 2),        // 5 shared -> 2 likes
            (2, 5),        // 6 shared -> 3 likes
            (3, 9),        // 9 shared -> 4 likes
            (5, 24),       // 12 -> 6, 18 -> 9
            (50, 2_068_789_129),   // constraint limit: ~96% of int.MaxValue
        };

        bool allPassed = true;
        foreach (var (n, expected) in cases)
        {
            int actual = solution.ViralAdvertising(n);
            bool pass = actual == expected;
            allPassed &= pass;
            Console.WriteLine($"n={n} -> {actual} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

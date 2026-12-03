namespace CodingPatterns.HackerRank.Simulation.AppleAndOrange;

// HackerRank sample, landing exactly on the edges, and nothing landing.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int S, int T, int A, int B, int[] Apples, int[] Oranges, int[] Expected)[]
        {
            (7, 11, 5, 15, new[] { -2, 2, 1 }, new[] { 5, -6 }, new[] { 1, 1 }),
            (7, 10, 4, 12, new[] { 2, 3, -4 }, new[] { 3, -2, -4 }, new[] { 1, 2 }),
            (7, 11, 5, 15, new[] { 2, 6 }, new[] { -4, -8 }, new[] { 2, 2 }),   // both edges, inclusive
            (7, 11, 5, 15, new[] { -1 }, new[] { 1 }, new[] { 0, 0 }),
        };

        bool allPassed = true;
        foreach (var (s, t, a, b, apples, oranges, expected) in cases)
        {
            int[] actual = solution.CountApplesAndOranges(s, t, a, b, apples, oranges);
            bool pass = actual.SequenceEqual(expected);
            allPassed &= pass;
            Console.WriteLine($"house=[{s},{t}] apples@{a} oranges@{b} -> {actual[0]} {actual[1]} (expected {expected[0]} {expected[1]}) {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

namespace CodingPatterns.HackerRank.Simulation.CompareTheTriplets;

// HackerRank samples, all ties, and a clean sweep.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] A, int[] B, int[] Expected)[]
        {
            (new[] { 5, 6, 7 }, new[] { 3, 6, 10 }, new[] { 1, 1 }),
            (new[] { 17, 28, 30 }, new[] { 99, 16, 8 }, new[] { 2, 1 }),
            (new[] { 4, 4, 4 }, new[] { 4, 4, 4 }, new[] { 0, 0 }),
            (new[] { 9, 9, 9 }, new[] { 1, 1, 1 }, new[] { 3, 0 }),
        };

        bool allPassed = true;
        foreach (var (a, b, expected) in cases)
        {
            int[] actual = solution.CompareTriplets(a, b);
            bool pass = actual.SequenceEqual(expected);
            allPassed &= pass;
            Console.WriteLine($"a=[{string.Join(",", a)}] b=[{string.Join(",", b)}] -> {actual[0]} {actual[1]} {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

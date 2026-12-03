namespace CodingPatterns.HackerRank.Simulation.AngryProfessor;

// HackerRank samples, arriving at exactly 0, and the threshold boundary.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int K, int[] A, string Expected)[]
        {
            (3, new[] { -1, -3, 4, 2 }, "YES"),
            (2, new[] { 0, -1, 2, 1 }, "NO"),
            (1, new[] { 0 }, "NO"),                // arriving at exactly 0 is on time
            (2, new[] { -1, 1, 1 }, "YES"),        // one short of the threshold
            (2, new[] { -1, -1, 5 }, "NO"),        // exactly at the threshold
        };

        bool allPassed = true;
        foreach (var (k, a, expected) in cases)
        {
            string actual = solution.AngryProfessor(k, a);
            bool pass = actual == expected;
            allPassed &= pass;
            Console.WriteLine($"k={k} a=[{string.Join(",", a)}] -> {actual} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

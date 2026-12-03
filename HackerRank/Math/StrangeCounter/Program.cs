namespace CodingPatterns.HackerRank.Math.StrangeCounter;

// HackerRank sample, cycle boundaries, t = 10^12 (cycles only), and a
// cross-check of both methods for every t up to 5000.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (long T, long Expected)[]
        {
            (4, 6),
            (1, 3),
            (3, 1),                       // end of first cycle
            (10, 12),                     // start of third cycle
            (21, 1),                      // end of third cycle
            (1_000_000_000_000, 649_267_441_662),
        };

        bool allPassed = true;
        foreach (var (t, expected) in cases)
        {
            long fast = solution.StrangeCounterCycles(t);
            bool pass = fast == expected;
            if (t <= 1_000_000)
                pass &= solution.StrangeCounterSimulate(t) == expected;
            allPassed &= pass;
            Console.WriteLine($"t={t} -> {fast} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        bool sweepPassed = true;
        for (long t = 1; t <= 5000; t++)
            sweepPassed &= solution.StrangeCounterSimulate(t) == solution.StrangeCounterCycles(t);
        allPassed &= sweepPassed;
        Console.WriteLine($"t = 1..5000 cross-check {(sweepPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

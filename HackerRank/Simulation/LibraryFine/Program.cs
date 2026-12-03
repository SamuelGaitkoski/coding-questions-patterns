namespace CodingPatterns.HackerRank.Simulation.LibraryFine;

// HackerRank sample plus every tier, and the "early but with a later day/month"
// traps where a naive comparison charges a fine.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int D1, int M1, int Y1, int D2, int M2, int Y2, int Expected)[]
        {
            (9, 6, 2015, 6, 6, 2015, 45),        // 3 days late
            (6, 6, 2015, 6, 6, 2015, 0),         // on time
            (1, 8, 2015, 28, 6, 2015, 1000),     // 2 months late (days ignored)
            (1, 1, 2016, 31, 12, 2015, 10000),   // next year
            (31, 12, 2014, 1, 1, 2015, 0),       // early: later day/month, earlier year
            (28, 2, 2015, 15, 3, 2015, 0),       // early: later day, earlier month
        };

        bool allPassed = true;
        foreach (var (d1, m1, y1, d2, m2, y2, expected) in cases)
        {
            int actual = solution.LibraryFine(d1, m1, y1, d2, m2, y2);
            bool pass = actual == expected;
            allPassed &= pass;
            Console.WriteLine($"returned {d1:D2}/{m1:D2}/{y1}, due {d2:D2}/{m2:D2}/{y2} -> {actual} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

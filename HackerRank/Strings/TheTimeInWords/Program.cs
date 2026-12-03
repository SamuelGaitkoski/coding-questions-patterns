namespace CodingPatterns.HackerRank.Strings.TheTimeInWords;

// The three HackerRank samples, every special minute, the 12 -> 1 wrap, and a
// full sweep comparing both approaches over all 720 times.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int H, int M, string Expected)[]
        {
            (5, 47, "thirteen minutes to six"),
            (3, 0, "three o' clock"),
            (7, 15, "quarter past seven"),
            (5, 1, "one minute past five"),
            (5, 10, "ten minutes past five"),
            (5, 28, "twenty eight minutes past five"),
            (5, 30, "half past five"),
            (5, 40, "twenty minutes to six"),
            (5, 45, "quarter to six"),
            (5, 59, "one minute to six"),
            (12, 59, "one minute to one"),
            (12, 0, "twelve o' clock"),
        };

        bool allPassed = true;
        foreach (var (h, m, expected) in cases)
        {
            string table = solution.TimeInWordsTable(h, m);
            string composed = solution.TimeInWordsComposed(h, m);
            bool pass = table == expected && composed == expected;
            allPassed &= pass;
            Console.WriteLine($"{h}:{m:D2} -> \"{composed}\" {(pass ? "PASS" : "FAIL")}");
        }

        bool sweepPassed = true;
        for (int h = 1; h <= 12; h++)
            for (int m = 0; m < 60; m++)
                sweepPassed &= solution.TimeInWordsTable(h, m) == solution.TimeInWordsComposed(h, m);
        allPassed &= sweepPassed;
        Console.WriteLine($"All 720 times agree {(sweepPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

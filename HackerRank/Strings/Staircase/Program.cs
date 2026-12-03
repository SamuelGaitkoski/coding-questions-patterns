namespace CodingPatterns.HackerRank.Strings.Staircase;

// HackerRank sample (n = 6) and n = 1. Rows are printed between | markers so
// the leading spaces are visible.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int N, string[] Expected)[]
        {
            (6, new[] { "     #", "    ##", "   ###", "  ####", " #####", "######" }),
            (1, new[] { "#" }),
        };

        bool allPassed = true;
        foreach (var (n, expected) in cases)
        {
            string[] actual = solution.Staircase(n);
            bool pass = actual.SequenceEqual(expected);
            allPassed &= pass;
            Console.WriteLine($"n={n} {(pass ? "PASS" : "FAIL")}");
            foreach (string row in actual)
                Console.WriteLine($"  |{row}|");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

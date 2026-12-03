namespace CodingPatterns.HackerRank.Strings.DesignerPdfViewer;

// Both HackerRank samples, a single letter, and repeated letters.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        int[] h0 = { 1, 3, 1, 3, 1, 4, 1, 3, 2, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 };
        int[] h1 = { 1, 3, 1, 3, 1, 4, 1, 3, 2, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 7 };

        var cases = new (int[] H, string Word, int Expected)[]
        {
            (h0, "abc", 9),
            (h1, "zaba", 28),
            (h1, "z", 7),
            (h0, "aaaa", 4),
        };

        bool allPassed = true;
        foreach (var (h, word, expected) in cases)
        {
            int actual = solution.DesignerPdfViewer(h, word);
            bool pass = actual == expected;
            allPassed &= pass;
            Console.WriteLine($"\"{word}\" -> {actual} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

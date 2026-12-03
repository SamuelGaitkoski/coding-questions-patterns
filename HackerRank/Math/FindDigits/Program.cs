namespace CodingPatterns.HackerRank.Math.FindDigits;

// HackerRank samples, zeros, repeated digits, and a single digit.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int N, int Expected)[]
        {
            (12, 2),
            (1012, 3),            // 1, 1, 2 — the 0 is skipped
            (124, 3),
            (111, 3),             // repeated digits each count
            (10, 1),
            (7, 1),
        };

        bool allPassed = true;
        foreach (var (n, expected) in cases)
        {
            int actual = solution.FindDigits(n);
            bool pass = actual == expected;
            allPassed &= pass;
            Console.WriteLine($"FindDigits({n}) = {actual} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

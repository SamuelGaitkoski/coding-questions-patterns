namespace CodingPatterns.HackerRank.Math.SolveMeFirst;

// HackerRank sample plus the constraint bounds.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int A, int B, int Expected)[]
        {
            (2, 3, 5),
            (1, 1, 2),
            (1000, 1000, 2000),
        };

        bool allPassed = true;
        foreach (var (a, b, expected) in cases)
        {
            int actual = solution.SolveMeFirst(a, b);
            bool pass = actual == expected;
            allPassed &= pass;
            Console.WriteLine($"SolveMeFirst({a}, {b}) = {actual} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

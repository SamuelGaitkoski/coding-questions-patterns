namespace CodingPatterns.HackerRank.Math.AVeryBigSum;

// HackerRank sample, the maximum possible input, and a demonstration of what an
// int accumulator would have produced.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (long[] Ar, long Expected)[]
        {
            (new[] { 1000000001L, 1000000002L, 1000000003L, 1000000004L, 1000000005L }, 5000000015L),
            (Enumerable.Repeat(10_000_000_000L, 10).ToArray(), 100_000_000_000L),   // 10 values of 10^10
            (new[] { 7L }, 7L),
        };

        bool allPassed = true;
        foreach (var (ar, expected) in cases)
        {
            long actual = solution.AVeryBigSum(ar);
            bool pass = actual == expected;
            allPassed &= pass;
            Console.WriteLine($"AVeryBigSum([{string.Join(",", ar)}]) = {actual} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        // Why long matters: summing the first sample in an int wraps around silently.
        int wrapped = unchecked(1000000001 + 1000000002 + 1000000003 + 1000000004 + 1000000005);
        Console.WriteLine($"(An int accumulator would have returned {wrapped}.)");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

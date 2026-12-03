namespace CodingPatterns.HackerRank.Math.SimpleArraySum;

// HackerRank sample, a single element, and an empty array.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] Ar, int Expected)[]
        {
            (new[] { 1, 2, 3, 4, 10, 11 }, 31),
            (new[] { 1000 }, 1000),
            (Array.Empty<int>(), 0),
        };

        bool allPassed = true;
        foreach (var (ar, expected) in cases)
        {
            int actual = solution.SimpleArraySum(ar);
            bool pass = actual == expected && actual == ar.Sum();
            allPassed &= pass;
            Console.WriteLine($"SimpleArraySum([{string.Join(",", ar)}]) = {actual} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

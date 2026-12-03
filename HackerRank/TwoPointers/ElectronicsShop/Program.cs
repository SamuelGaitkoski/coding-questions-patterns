namespace CodingPatterns.HackerRank.TwoPointers.ElectronicsShop;

// HackerRank samples, an exact-budget pair, and a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] Keyboards, int[] Drives, int B, int Expected)[]
        {
            (new[] { 3, 1 }, new[] { 5, 2, 8 }, 10, 9),
            (new[] { 4 }, new[] { 5 }, 5, -1),
            (new[] { 40, 50, 60 }, new[] { 5, 8, 12 }, 60, 58),
            (new[] { 3, 7 }, new[] { 3, 4 }, 10, 10),          // exactly the budget
        };

        bool allPassed = true;
        foreach (var (keyboards, drives, b, expected) in cases)
        {
            int brute = solution.GetMoneySpentBruteForce(keyboards, drives, b);
            int fast = solution.GetMoneySpentTwoPointers(keyboards, drives, b);
            bool pass = brute == expected && fast == expected;
            allPassed &= pass;
            Console.WriteLine($"keyboards=[{string.Join(",", keyboards)}] drives=[{string.Join(",", drives)}] b={b} brute={brute} twoPointers={fast} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(89);
        bool randomPassed = true;
        for (int t = 0; t < 2000; t++)
        {
            int[] k = Enumerable.Range(0, rng.Next(1, 10)).Select(_ => rng.Next(1, 50)).ToArray();
            int[] d = Enumerable.Range(0, rng.Next(1, 10)).Select(_ => rng.Next(1, 50)).ToArray();
            int b = rng.Next(1, 100);
            randomPassed &= solution.GetMoneySpentBruteForce(k, d, b) == solution.GetMoneySpentTwoPointers(k, d, b);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"2000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

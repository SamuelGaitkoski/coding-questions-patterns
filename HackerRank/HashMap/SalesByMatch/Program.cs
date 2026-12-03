namespace CodingPatterns.HackerRank.HashMap.SalesByMatch;

// HackerRank samples, odd counts, no socks, and a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] Ar, int Expected)[]
        {
            (new[] { 10, 20, 20, 10, 10, 30, 50, 10, 20 }, 3),
            (new[] { 1, 2, 1, 2, 1, 3, 2 }, 2),
            (new[] { 1, 1, 1, 1 }, 2),
            (new[] { 1, 1, 1 }, 1),
            (Array.Empty<int>(), 0),
        };

        bool allPassed = true;
        foreach (var (ar, expected) in cases)
        {
            int sorted = solution.SockMerchantSort(ar);
            int hashed = solution.SockMerchantHashSet(ar);
            bool pass = sorted == expected && hashed == expected;
            allPassed &= pass;
            Console.WriteLine($"[{string.Join(",", ar)}] sort={sorted} hashSet={hashed} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(61);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int[] ar = Enumerable.Range(0, rng.Next(0, 30)).Select(_ => rng.Next(1, 6)).ToArray();
            randomPassed &= solution.SockMerchantSort(ar) == solution.SockMerchantHashSet(ar);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

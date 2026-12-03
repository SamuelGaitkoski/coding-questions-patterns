namespace CodingPatterns.HackerRank.Sorting.AlmostSorted;

// HackerRank samples, the "both work -> swap" tie-break, a non-adjacent swap,
// a single element, plus a randomized cross-check (which also confirms the
// optimal version leaves its input unchanged).
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] Arr, string Expected)[]
        {
            (new[] { 4, 2 }, "yes\nswap 1 2"),                       // both work: prefer swap
            (new[] { 3, 1, 2 }, "no"),
            (new[] { 1, 5, 4, 3, 2, 6 }, "yes\nreverse 2 5"),
            (new[] { 1, 5, 3, 4, 2, 6 }, "yes\nswap 2 5"),           // non-adjacent swap
            (new[] { 3, 2, 1 }, "yes\nswap 1 3"),                    // reversal also works
            (new[] { 43, 65, 1, 98, 99, 101 }, "no"),
            (new[] { 1, 2, 3 }, "yes"),
            (new[] { 7 }, "yes"),
        };

        bool allPassed = true;
        foreach (var (arr, expected) in cases)
        {
            string basic = solution.AlmostSortedCompareToSorted(arr);
            string fast = solution.AlmostSortedDescents(arr);
            bool pass = basic == expected && fast == expected;
            allPassed &= pass;
            Console.WriteLine($"[{string.Join(" ", arr)}] -> {fast.Replace("\n", " / ")} {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(19);
        bool randomPassed = true;
        for (int t = 0; t < 3000; t++)
        {
            int n = rng.Next(1, 9);
            int[] arr = Enumerable.Range(1, n).ToArray();
            // Mostly near-sorted inputs, so the swap and reverse branches get exercised.
            int i = rng.Next(n), j = rng.Next(n);
            if (rng.Next(3) == 0) (arr[i], arr[j]) = (arr[j], arr[i]);
            else if (rng.Next(2) == 0) Array.Reverse(arr, System.Math.Min(i, j), System.Math.Abs(i - j) + 1);
            else arr = arr.OrderBy(_ => rng.Next()).ToArray();

            int[] before = (int[])arr.Clone();
            randomPassed &= solution.AlmostSortedCompareToSorted(arr) == solution.AlmostSortedDescents(arr)
                         && arr.SequenceEqual(before);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"3000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

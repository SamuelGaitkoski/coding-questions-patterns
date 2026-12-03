namespace CodingPatterns.HackerRank.HashMap.EqualizeTheArray;

// HackerRank sample, already equal, all distinct, and a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] Arr, int Expected)[]
        {
            (new[] { 3, 3, 2, 1, 3 }, 2),
            (new[] { 1, 2, 2, 3 }, 2),
            (new[] { 4, 4, 4 }, 0),
            (new[] { 1, 2, 3, 4 }, 3),
            (new[] { 9 }, 0),
        };

        bool allPassed = true;
        foreach (var (arr, expected) in cases)
        {
            int sorted = solution.EqualizeArraySort(arr);
            int counted = solution.EqualizeArrayCount(arr);
            bool pass = sorted == expected && counted == expected;
            allPassed &= pass;
            Console.WriteLine($"[{string.Join(",", arr)}] sort={sorted} count={counted} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(127);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int[] arr = Enumerable.Range(0, rng.Next(1, 30)).Select(_ => rng.Next(1, 8)).ToArray();
            randomPassed &= solution.EqualizeArraySort(arr) == solution.EqualizeArrayCount(arr);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

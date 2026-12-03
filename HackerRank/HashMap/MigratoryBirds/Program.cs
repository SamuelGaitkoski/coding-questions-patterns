namespace CodingPatterns.HackerRank.HashMap.MigratoryBirds;

// HackerRank samples, ties, a single sighting, and a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] Arr, int Expected)[]
        {
            (new[] { 1, 4, 4, 4, 5, 3 }, 4),
            (new[] { 1, 2, 3, 4, 5, 4, 3, 2, 1, 3, 4 }, 3),   // 3 and 4 tie: smallest
            (new[] { 5, 5, 2, 2 }, 2),
            (new[] { 5 }, 5),
        };

        bool allPassed = true;
        foreach (var (arr, expected) in cases)
        {
            int sorted = solution.MigratoryBirdsSort(arr);
            int counted = solution.MigratoryBirdsCount(arr);
            bool pass = sorted == expected && counted == expected;
            allPassed &= pass;
            Console.WriteLine($"[{string.Join(",", arr)}] sort={sorted} count={counted} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(131);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int[] arr = Enumerable.Range(0, rng.Next(1, 20)).Select(_ => rng.Next(1, 6)).ToArray();
            randomPassed &= solution.MigratoryBirdsSort(arr) == solution.MigratoryBirdsCount(arr);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

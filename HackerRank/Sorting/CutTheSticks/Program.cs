namespace CodingPatterns.HackerRank.Sorting.CutTheSticks;

// HackerRank samples, all equal lengths, all distinct lengths, and a
// randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] Arr, int[] Expected)[]
        {
            (new[] { 5, 4, 4, 2, 2, 8 }, new[] { 6, 4, 2, 1 }),
            (new[] { 1, 2, 3, 4, 3, 3, 2, 1 }, new[] { 8, 6, 4, 1 }),
            (new[] { 7, 7, 7 }, new[] { 3 }),
            (new[] { 3, 1, 2 }, new[] { 3, 2, 1 }),
        };

        bool allPassed = true;
        foreach (var (arr, expected) in cases)
        {
            int[] sim = solution.CutTheSticksSimulate(arr);
            int[] sorted = solution.CutTheSticksSorted(arr);
            bool pass = sim.SequenceEqual(expected) && sorted.SequenceEqual(expected);
            allPassed &= pass;
            Console.WriteLine($"[{string.Join(",", arr)}] -> [{string.Join(",", sorted)}] (expected [{string.Join(",", expected)}]) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(97);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int[] arr = Enumerable.Range(0, rng.Next(1, 25)).Select(_ => rng.Next(1, 12)).ToArray();
            randomPassed &= solution.CutTheSticksSimulate(arr).SequenceEqual(solution.CutTheSticksSorted(arr));
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

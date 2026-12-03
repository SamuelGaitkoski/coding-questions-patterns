namespace CodingPatterns.HackerRank.BinarySearch.IntroToTutorialChallenges;

// HackerRank sample, first/last elements, a single element, and a sweep over
// every element of random sorted arrays.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int V, int[] Arr, int Expected)[]
        {
            (4, new[] { 1, 4, 5, 7, 9, 12 }, 1),
            (1, new[] { 1, 4, 5, 7, 9, 12 }, 0),
            (12, new[] { 1, 4, 5, 7, 9, 12 }, 5),
            (3, new[] { 3 }, 0),
            (-5, new[] { -10, -5, 0 }, 1),
        };

        bool allPassed = true;
        foreach (var (v, arr, expected) in cases)
        {
            int linear = solution.IntroTutorialLinear(v, arr);
            int binary = solution.IntroTutorialBinarySearch(v, arr);
            bool pass = linear == expected && binary == expected;
            allPassed &= pass;
            Console.WriteLine($"V={v} arr=[{string.Join(",", arr)}] linear={linear} binary={binary} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(167);
        bool randomPassed = true;
        for (int t = 0; t < 300; t++)
        {
            int[] arr = Enumerable.Range(-500, 1000).OrderBy(_ => rng.Next()).Take(rng.Next(1, 60)).OrderBy(x => x).ToArray();
            foreach (int v in arr)
                randomPassed &= solution.IntroTutorialBinarySearch(v, arr) == solution.IntroTutorialLinear(v, arr);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"Every element of 300 random arrays {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

namespace CodingPatterns.HackerRank.HashMap.BeautifulTriplets;

// HackerRank samples, repeated values, no triplets, and a randomized
// cross-check on sorted arrays with duplicates.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int D, int[] Arr, int Expected)[]
        {
            (3, new[] { 1, 2, 4, 5, 7, 8, 10 }, 3),
            (3, new[] { 1, 6, 7, 7, 8, 10, 12, 13, 14, 19 }, 2),   // duplicate 7
            (1, new[] { 2, 2, 3, 4, 5 }, 3),
            (5, new[] { 1, 2, 3 }, 0),
        };

        bool allPassed = true;
        foreach (var (d, arr, expected) in cases)
        {
            int brute = solution.BeautifulTripletsBruteForce(d, arr);
            int fast = solution.BeautifulTripletsCounts(d, arr);
            bool pass = brute == expected && fast == expected;
            allPassed &= pass;
            Console.WriteLine($"d={d} arr=[{string.Join(",", arr)}] brute={brute} counts={fast} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(79);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int d = rng.Next(1, 4);
            int[] arr = Enumerable.Range(0, rng.Next(1, 20)).Select(_ => rng.Next(0, 15)).OrderBy(x => x).ToArray();
            randomPassed &= solution.BeautifulTripletsBruteForce(d, arr) == solution.BeautifulTripletsCounts(d, arr);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

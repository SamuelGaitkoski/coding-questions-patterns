namespace CodingPatterns.HackerRank.Math.LisasWorkbook;

// HackerRank sample, k = 1, one big chapter, and a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int N, int K, int[] Arr, int Expected)[]
        {
            (5, 3, new[] { 4, 2, 6, 1, 10 }, 4),
            (2, 3, new[] { 4, 2 }, 1),               // only problem 1 on page 1
            (1, 1, new[] { 5 }, 5),                  // problem i on page i
            (1, 10, new[] { 100 }, 1),               // page p holds 10p-9..10p: only page 1 hits
        };

        bool allPassed = true;
        foreach (var (n, k, arr, expected) in cases)
        {
            int perProblem = solution.WorkbookPerProblem(n, k, arr);
            int perPage = solution.WorkbookPerPage(n, k, arr);
            bool pass = perProblem == expected && perPage == expected;
            allPassed &= pass;
            Console.WriteLine($"k={k} arr=[{string.Join(",", arr)}] perProblem={perProblem} perPage={perPage} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(109);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            int n = rng.Next(1, 10), k = rng.Next(1, 8);
            int[] arr = Enumerable.Range(0, n).Select(_ => rng.Next(1, 30)).ToArray();
            randomPassed &= solution.WorkbookPerProblem(n, k, arr) == solution.WorkbookPerPage(n, k, arr);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

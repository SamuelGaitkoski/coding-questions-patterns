namespace CodingPatterns.HackerRank.HashMap.SequenceEquation;

// HackerRank samples, the identity, and a randomized cross-check that also
// verifies p(p(y)) = x directly.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] P, int[] Expected)[]
        {
            (new[] { 2, 3, 1 }, new[] { 2, 3, 1 }),
            (new[] { 4, 3, 5, 1, 2 }, new[] { 1, 3, 5, 4, 2 }),
            (new[] { 5, 2, 1, 3, 4 }, new[] { 4, 2, 5, 1, 3 }),
            (new[] { 1, 2, 3 }, new[] { 1, 2, 3 }),
        };

        bool allPassed = true;
        foreach (var (p, expected) in cases)
        {
            int[] search = solution.PermutationEquationSearch(p);
            int[] inverse = solution.PermutationEquationInverse(p);
            bool pass = search.SequenceEqual(expected) && inverse.SequenceEqual(expected);
            allPassed &= pass;
            Console.WriteLine($"p=[{string.Join(",", p)}] -> [{string.Join(",", inverse)}] (expected [{string.Join(",", expected)}]) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(71);
        bool randomPassed = true;
        for (int t = 0; t < 500; t++)
        {
            int n = rng.Next(1, 30);
            int[] p = Enumerable.Range(1, n).OrderBy(_ => rng.Next()).ToArray();
            int[] y = solution.PermutationEquationInverse(p);
            randomPassed &= y.SequenceEqual(solution.PermutationEquationSearch(p))
                         && Enumerable.Range(1, n).All(x => p[p[y[x - 1] - 1] - 1] == x);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"500 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}

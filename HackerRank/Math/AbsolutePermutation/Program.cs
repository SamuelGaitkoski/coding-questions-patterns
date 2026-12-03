namespace CodingPatterns.HackerRank.Math.AbsolutePermutation;

// HackerRank samples, a two-block case, plus an exhaustive cross-check of both
// approaches for every n <= 40 and every k <= n.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int N, int K, int[] Expected)[]
        {
            (2, 1, new[] { 2, 1 }),
            (3, 0, new[] { 1, 2, 3 }),
            (3, 2, new[] { -1 }),
            (4, 2, new[] { 3, 4, 1, 2 }),
            (8, 2, new[] { 3, 4, 1, 2, 7, 8, 5, 6 }),
            (6, 2, new[] { -1 }),                       // 6 isn't a multiple of 2k = 4
        };

        bool allPassed = true;
        foreach (var (n, k, expected) in cases)
        {
            int[] greedy = solution.AbsolutePermutationGreedy(n, k);
            int[] formula = solution.AbsolutePermutationFormula(n, k);
            bool pass = greedy.SequenceEqual(expected) && formula.SequenceEqual(expected);
            allPassed &= pass;
            Console.WriteLine($"n={n} k={k} -> [{string.Join(" ", formula)}] (greedy [{string.Join(" ", greedy)}]) {(pass ? "PASS" : "FAIL")}");
        }

        bool sweepPassed = true;
        for (int n = 1; n <= 40; n++)
            for (int k = 0; k <= n; k++)
                sweepPassed &= solution.AbsolutePermutationGreedy(n, k).SequenceEqual(solution.AbsolutePermutationFormula(n, k));
        allPassed &= sweepPassed;
        Console.WriteLine($"Exhaustive n<=40 cross-check {(sweepPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}
